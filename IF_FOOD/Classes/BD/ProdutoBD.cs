using IFFood.Classes.BD.Interfaces;

namespace IFFood.Classes.BD
{
    // =====================================================================
    // CLASSE PRODUTOBD
    // Tudo que mexe com a tabela G8_PRODUTO (tabela do grupo) fica aqui,
    // inclusive a FOTO do produto (G8_IMAGENS + G8_IMAGEM_PRODUTO).
    // A tabela PRODUTO (sem G8_) não é usada: ela não é nossa.
    // =====================================================================
    internal class ProdutoBD : IBD<Produto>
    {
        // -----------------------------------------------------------------
        // LISTAR todos os produtos, por categoria e depois por nome
        // -----------------------------------------------------------------
        public List<Produto> ListarTodos()
        {
            List<Produto> lista = new List<Produto>();

            using OracleConnection conn = ConexaoOracle.ObterConexao(); // já abre a conexão
            using OracleCommand cmd = new OracleCommand(
                "SELECT * FROM G8_PRODUTO ORDER BY CATEGORIA, NOME_PROD", conn);
            using OracleDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Produto p = new Produto();

                // Lendo pelo NOME da coluna fica mais fácil de entender
                p.IdProduto = Convert.ToInt32(reader["ID_PRODUTO"]);
                p.Nome = reader["NOME_PROD"].ToString() ?? "";
                p.Preco = Convert.ToDouble(reader["PRECO"]);
                p.Categoria = reader["CATEGORIA"].ToString() ?? "";
                p.Descricao = reader["DESCRICAO"].ToString() ?? ""; // NULL vira ""

                lista.Add(p);
            }

            return lista;
        }

        // -----------------------------------------------------------------
        // Verifica se já existe um produto com esse nome (para não repetir)
        // -----------------------------------------------------------------
        public bool ExisteNome(string nome)
        {
            const string sql = "SELECT COUNT(*) FROM G8_PRODUTO WHERE UPPER(NOME_PROD) = UPPER(:NOME)";

            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleCommand cmd = new OracleCommand(sql, conn);
            cmd.BindByName = true;
            cmd.Parameters.Add("NOME", OracleDbType.Varchar2).Value = nome;

            int quantidade = Convert.ToInt32(cmd.ExecuteScalar());

            if (quantidade > 0)
            {
                return true;
            }
            return false;
        }

        // -----------------------------------------------------------------
        // CADASTRAR um produto novo (e a foto, se tiver), numa TRANSAÇÃO.
        // O ID_PRODUTO da G8_PRODUTO NÃO é gerado sozinho, então calculamos:
        // maior ID que já existe + 1. (NVL troca NULL por 0 quando a tabela está vazia)
        // O id novo fica em produto.IdProduto depois de gravar.
        // -----------------------------------------------------------------
        public void Inserir(Produto produto)
        {
            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                int idNovo;
                using (OracleCommand cmdId = new OracleCommand(
                           "SELECT NVL(MAX(ID_PRODUTO), 0) + 1 FROM G8_PRODUTO", conn))
                {
                    cmdId.Transaction = transacao;
                    idNovo = Convert.ToInt32(cmdId.ExecuteScalar());
                }

                const string sql = @"INSERT INTO G8_PRODUTO (ID_PRODUTO, NOME_PROD, PRECO, CATEGORIA, DESCRICAO)
                                     VALUES (:ID_PRODUTO, :NOME, :PRECO, :CATEGORIA, :DESCRICAO)";

                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Transaction = transacao;
                    cmd.BindByName = true;

                    cmd.Parameters.Add("ID_PRODUTO", OracleDbType.Int32).Value = idNovo;
                    cmd.Parameters.Add("NOME", OracleDbType.Varchar2).Value = produto.Nome;
                    cmd.Parameters.Add("PRECO", OracleDbType.Decimal).Value = produto.Preco;
                    cmd.Parameters.Add("CATEGORIA", OracleDbType.Varchar2).Value = produto.Categoria;
                    cmd.Parameters.Add("DESCRICAO", OracleDbType.Varchar2).Value = TextoOuNulo(produto.Descricao);
                    cmd.ExecuteNonQuery();
                }

                produto.IdProduto = idNovo;

                if (produto.FotoMudou)
                {
                    SalvarFotoNaTransacao(conn, transacao, produto);
                }

                transacao.Commit();
            }
            catch
            {
                transacao.Rollback(); // deu erro: desfaz tudo (produto e foto)
                throw;
            }
        }

        // -----------------------------------------------------------------
        // ATUALIZAR um produto que já existe (e a foto, se ela mudou)
        // -----------------------------------------------------------------
        public void Atualizar(Produto produto)
        {
            const string sql = @"UPDATE G8_PRODUTO
                                    SET NOME_PROD = :NOME,
                                        PRECO = :PRECO,
                                        CATEGORIA = :CATEGORIA,
                                        DESCRICAO = :DESCRICAO
                                  WHERE ID_PRODUTO = :ID_PRODUTO";

            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                using (OracleCommand cmd = new OracleCommand(sql, conn))
                {
                    cmd.Transaction = transacao;
                    cmd.BindByName = true;

                    cmd.Parameters.Add("NOME", OracleDbType.Varchar2).Value = produto.Nome;
                    cmd.Parameters.Add("PRECO", OracleDbType.Decimal).Value = produto.Preco;
                    cmd.Parameters.Add("CATEGORIA", OracleDbType.Varchar2).Value = produto.Categoria;
                    cmd.Parameters.Add("DESCRICAO", OracleDbType.Varchar2).Value = TextoOuNulo(produto.Descricao);
                    cmd.Parameters.Add("ID_PRODUTO", OracleDbType.Int32).Value = produto.IdProduto;
                    cmd.ExecuteNonQuery();
                }

                if (produto.FotoMudou)
                {
                    SalvarFotoNaTransacao(conn, transacao, produto);
                }

                transacao.Commit();
            }
            catch
            {
                transacao.Rollback();
                throw;
            }
        }

        // =================================================================
        // FOTO DO PRODUTO (tabelas G8_IMAGENS e G8_IMAGEM_PRODUTO)
        //   G8_IMAGENS         -> a foto em si (coluna IMAGEM = BLOB)
        //   G8_IMAGEM_PRODUTO  -> liga a foto ao produto (ID_IMG + ID_PRODUTO)
        // =================================================================

        // Devolve os bytes da foto do produto, ou null se ele não tiver foto.
        public byte[]? BuscarFoto(int idProduto)
        {
            const string sql = @"SELECT I.IMAGEM
                                   FROM G8_IMAGENS I
                                   JOIN G8_IMAGEM_PRODUTO IP ON IP.ID_IMG = I.ID_IMG
                                  WHERE IP.ID_PRODUTO = :ID_PRODUTO
                                    AND I.IMAGEM IS NOT NULL
                                  ORDER BY I.ID_IMG DESC";

            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleCommand cmd = new OracleCommand(sql, conn);
            cmd.BindByName = true;
            cmd.Parameters.Add("ID_PRODUTO", OracleDbType.Int32).Value = idProduto;

            using OracleDataReader reader = cmd.ExecuteReader();

            if (reader.Read() && !reader.IsDBNull(0))
            {
                // O BLOB vem como byte[] (o driver já lê o conteúdo completo)
                return (byte[])reader.GetValue(0);
            }
            return null;
        }

        // Troca a foto do produto, dentro da transação de quem chamou:
        //   1) apaga a(s) foto(s) antiga(s) e a ligação com o produto
        //   2) se veio uma foto nova: grava na G8_IMAGENS e liga ao produto
        // produto.Foto == null  =>  o produto fica SEM foto.
        private void SalvarFotoNaTransacao(OracleConnection conn, OracleTransaction transacao, Produto produto)
        {
            // 1) Apaga a(s) foto(s) antiga(s) e a ligação com o produto
            ApagarFotosNaTransacao(conn, transacao, produto.IdProduto);

            // Sem foto nova = só removeu. Acabou.
            if (produto.Foto == null)
            {
                return;
            }

            // 3) Próximo ID_IMG (a G8_IMAGENS também guarda fotos de perfil, por isso MAX + 1 geral)
            int idImg;
            using (OracleCommand cmdId = new OracleCommand(
                       "SELECT NVL(MAX(ID_IMG), 0) + 1 FROM G8_IMAGENS", conn))
            {
                cmdId.Transaction = transacao;
                idImg = Convert.ToInt32(cmdId.ExecuteScalar());
            }

            // 4) Grava a foto (BLOB). URL guarda só o nome do arquivo (é opcional).
            using (OracleCommand cmdImg = new OracleCommand(
                       @"INSERT INTO G8_IMAGENS (ID_IMG, URL, DESCRICAO, IMAGEM)
                         VALUES (:ID_IMG, :URL, :DESCRICAO, :IMAGEM)", conn))
            {
                cmdImg.Transaction = transacao;
                cmdImg.BindByName = true;
                cmdImg.Parameters.Add("ID_IMG", OracleDbType.Int32).Value = idImg;
                cmdImg.Parameters.Add("URL", OracleDbType.Varchar2).Value = TextoOuNulo(produto.NomeFoto);

                string descricao = "Foto do produto " + produto.Nome;
                if (descricao.Length > 200) descricao = descricao.Substring(0, 200);
                cmdImg.Parameters.Add("DESCRICAO", OracleDbType.Varchar2).Value = descricao;

                cmdImg.Parameters.Add("IMAGEM", OracleDbType.Blob).Value = produto.Foto;
                cmdImg.ExecuteNonQuery();
            }

            // 5) Liga a foto ao produto
            using (OracleCommand cmdLigar = new OracleCommand(
                       @"INSERT INTO G8_IMAGEM_PRODUTO (ID_IMG, ID_PRODUTO)
                         VALUES (:ID_IMG, :ID_PRODUTO)", conn))
            {
                cmdLigar.Transaction = transacao;
                cmdLigar.BindByName = true;
                cmdLigar.Parameters.Add("ID_IMG", OracleDbType.Int32).Value = idImg;
                cmdLigar.Parameters.Add("ID_PRODUTO", OracleDbType.Int32).Value = produto.IdProduto;
                cmdLigar.ExecuteNonQuery();
            }
        }

        // Apaga TODAS as fotos de um produto (ligação + imagens), dentro da transação.
        // Primeiro a ligação (filha), depois as imagens (mãe).
        private void ApagarFotosNaTransacao(OracleConnection conn, OracleTransaction transacao, int idProduto)
        {
            List<int> antigas = new List<int>();
            using (OracleCommand cmdAntigas = new OracleCommand(
                       "SELECT ID_IMG FROM G8_IMAGEM_PRODUTO WHERE ID_PRODUTO = :ID_PRODUTO", conn))
            {
                cmdAntigas.Transaction = transacao;
                cmdAntigas.BindByName = true;
                cmdAntigas.Parameters.Add("ID_PRODUTO", OracleDbType.Int32).Value = idProduto;
                using OracleDataReader r = cmdAntigas.ExecuteReader();
                while (r.Read())
                {
                    antigas.Add(Convert.ToInt32(r["ID_IMG"]));
                }
            }

            using (OracleCommand cmdLigacao = new OracleCommand(
                       "DELETE FROM G8_IMAGEM_PRODUTO WHERE ID_PRODUTO = :ID_PRODUTO", conn))
            {
                cmdLigacao.Transaction = transacao;
                cmdLigacao.BindByName = true;
                cmdLigacao.Parameters.Add("ID_PRODUTO", OracleDbType.Int32).Value = idProduto;
                cmdLigacao.ExecuteNonQuery();
            }

            foreach (int idAntigo in antigas)
            {
                using OracleCommand cmdApagaImg = new OracleCommand(
                    "DELETE FROM G8_IMAGENS WHERE ID_IMG = :ID_IMG", conn);
                cmdApagaImg.Transaction = transacao;
                cmdApagaImg.BindByName = true;
                cmdApagaImg.Parameters.Add("ID_IMG", OracleDbType.Int32).Value = idAntigo;
                cmdApagaImg.ExecuteNonQuery();
            }
        }

        // =================================================================
        // EXCLUIR PRODUTO
        // Devolve quantos pedidos CONFIRMADOS/FINALIZADOS usam o produto:
        //   0   -> o produto foi apagado (junto com a foto e dos carrinhos RASCUNHO)
        //   > 0 -> NADA foi apagado: apagar quebraria o histórico desses pedidos
        // Tudo numa transação: ou apaga tudo, ou não apaga nada.
        // =================================================================
        public int Excluir(int idProduto)
        {
            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                // 1) Algum pedido de verdade (não rascunho) usa esse produto?
                int bloqueando;
                using (OracleCommand cmd = new OracleCommand(
                           @"SELECT COUNT(DISTINCT I.ID_PEDIDO)
                               FROM G8_ITEM_PEDIDO I
                               JOIN G8_PEDIDO P ON P.ID_PEDIDO = I.ID_PEDIDO
                              WHERE I.ID_PRODUTO = :ID_PRODUTO
                                AND P.STATUS <> 'RASCUNHO'", conn))
                {
                    cmd.Transaction = transacao;
                    cmd.BindByName = true;
                    cmd.Parameters.Add("ID_PRODUTO", OracleDbType.Int32).Value = idProduto;
                    bloqueando = Convert.ToInt32(cmd.ExecuteScalar());
                }

                if (bloqueando > 0)
                {
                    transacao.Rollback();
                    return bloqueando;
                }

                // 2) Quais carrinhos (rascunhos) têm esse produto?
                List<int> rascunhos = new List<int>();
                using (OracleCommand cmd = new OracleCommand(
                           "SELECT ID_PEDIDO FROM G8_ITEM_PEDIDO WHERE ID_PRODUTO = :ID_PRODUTO", conn))
                {
                    cmd.Transaction = transacao;
                    cmd.BindByName = true;
                    cmd.Parameters.Add("ID_PRODUTO", OracleDbType.Int32).Value = idProduto;
                    using OracleDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                    {
                        rascunhos.Add(Convert.ToInt32(r["ID_PEDIDO"]));
                    }
                }

                // 3) Tira o produto desses carrinhos e recalcula os totais deles
                using (OracleCommand cmd = new OracleCommand(
                           "DELETE FROM G8_ITEM_PEDIDO WHERE ID_PRODUTO = :ID_PRODUTO", conn))
                {
                    cmd.Transaction = transacao;
                    cmd.BindByName = true;
                    cmd.Parameters.Add("ID_PRODUTO", OracleDbType.Int32).Value = idProduto;
                    cmd.ExecuteNonQuery();
                }

                foreach (int idPedido in rascunhos)
                {
                    using OracleCommand cmd = new OracleCommand(
                        @"UPDATE G8_PEDIDO P
                             SET QTDE_TOTAL = (SELECT NVL(SUM(QTDE), 0)
                                                 FROM G8_ITEM_PEDIDO WHERE ID_PEDIDO = P.ID_PEDIDO),
                                 VALOR_TOTAL = (SELECT NVL(SUM(QTDE * PRECO_UNITARIO), 0)
                                                  FROM G8_ITEM_PEDIDO WHERE ID_PEDIDO = P.ID_PEDIDO)
                           WHERE P.ID_PEDIDO = :ID_PEDIDO", conn);
                    cmd.Transaction = transacao;
                    cmd.BindByName = true;
                    cmd.Parameters.Add("ID_PEDIDO", OracleDbType.Int32).Value = idPedido;
                    cmd.ExecuteNonQuery();
                }

                // 4) Apaga a foto do produto
                ApagarFotosNaTransacao(conn, transacao, idProduto);

                // 5) Por fim, apaga o produto
                using (OracleCommand cmd = new OracleCommand(
                           "DELETE FROM G8_PRODUTO WHERE ID_PRODUTO = :ID_PRODUTO", conn))
                {
                    cmd.Transaction = transacao;
                    cmd.BindByName = true;
                    cmd.Parameters.Add("ID_PRODUTO", OracleDbType.Int32).Value = idProduto;
                    cmd.ExecuteNonQuery();
                }

                transacao.Commit();
                return 0;
            }
            catch
            {
                transacao.Rollback();
                throw;
            }
        }

        // Descrição vazia é gravada como NULL (a coluna é opcional)
        private object TextoOuNulo(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return DBNull.Value;
            }
            return texto;
        }
    }
}
