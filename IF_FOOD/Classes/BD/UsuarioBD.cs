namespace IFFood.Classes.BD
{
    // =====================================================================
    // CLASSE USUARIOBD
    // Tudo que mexe com usuários no Oracle fica aqui.
    //   G8_USUARIO         -> dados do usuário
    //   G8_IMAGENS         -> as imagens (ID_IMG, URL, DESCRICAO, IMAGEM = a foto em BLOB)
    //   G8_IMAGEM_USUARIO  -> liga a imagem ao usuário (ID_IMG + ID_USUARIO)
    // As telas (Forms) NUNCA escrevem SQL: elas só chamam estes métodos.
    // =====================================================================
    internal class UsuarioBD
    {
        // -----------------------------------------------------------------
        // Lê a linha atual do "reader" e transforma em um objeto Usuario.
        // (A foto NÃO vem daqui: ela está em outras tabelas, veja BuscarFoto)
        // -----------------------------------------------------------------
        private Usuario LerUsuario(OracleDataReader reader)
        {
            Usuario u = new Usuario();

            u.IdUsuario = Convert.ToInt32(reader["ID_USUARIO"]);
            u.Nome_Usuario = reader["USUARIO"].ToString() ?? "";
            u.Senha = reader["SENHA"].ToString() ?? "";
            u.Nome = reader["NOME"].ToString() ?? "";
            u.Data_Nasc = reader["DATA_NASC"].ToString() ?? "";
            u.Email = reader["EMAIL"].ToString() ?? "";
            u.Adm = Convert.ToInt32(reader["ADM"]);
            u.Genero = reader["GENERO"].ToString() ?? ""; // NULL no banco vira ""

            return u;
        }

        // -----------------------------------------------------------------
        // CADASTRAR um usuário novo.
        // O ID_USUARIO é gerado pelo Oracle (identity), por isso não vai aqui.
        // -----------------------------------------------------------------
        public void Inserir(Usuario U)
        {
            const string sql = @"INSERT INTO G8_USUARIO
                                 (USUARIO, SENHA, NOME, DATA_NASC, EMAIL, ADM, GENERO)
                                 VALUES
                                 (:USUARIO, :SENHA, :NOME, :DATA_NASC, :EMAIL, :ADM, :GENERO)";

            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleCommand cmd = new OracleCommand(sql, conn);

            cmd.BindByName = true; // liga os parâmetros pelo NOME (:USUARIO...) e não pela ordem

            cmd.Parameters.Add("USUARIO", OracleDbType.Varchar2).Value = U.Nome_Usuario;
            cmd.Parameters.Add("SENHA", OracleDbType.Varchar2).Value = U.Senha;
            cmd.Parameters.Add("NOME", OracleDbType.Varchar2).Value = U.Nome;
            cmd.Parameters.Add("DATA_NASC", OracleDbType.Varchar2).Value = U.Data_Nasc;
            cmd.Parameters.Add("EMAIL", OracleDbType.Varchar2).Value = U.Email;
            cmd.Parameters.Add("ADM", OracleDbType.Int32).Value = U.Adm;
            cmd.Parameters.Add("GENERO", OracleDbType.Varchar2).Value = TextoOuNulo(U.Genero);

            cmd.ExecuteNonQuery();
        }

        // -----------------------------------------------------------------
        // LOGIN: procura um usuário com esse login E essa senha.
        // Se achar, devolve o Usuario (já com a foto). Se não, devolve null.
        // -----------------------------------------------------------------
        public Usuario? Login(string login, string senha)
        {
            const string sql = @"SELECT * FROM G8_USUARIO
                                 WHERE USUARIO = :USUARIO AND SENHA = :SENHA";

            Usuario? u = null;

            // Aqui usamos "using { }" com chaves: a conexão fecha no "}"
            using (OracleConnection conn = ConexaoOracle.ObterConexao())
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                cmd.BindByName = true;
                cmd.Parameters.Add("USUARIO", OracleDbType.Varchar2).Value = login;
                cmd.Parameters.Add("SENHA", OracleDbType.Varchar2).Value = senha;

                using (OracleDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read()) // achou uma linha?
                    {
                        u = LerUsuario(reader);
                    }
                }
            }

            // Achou o usuário? Então busca a foto dele nas outras tabelas
            if (u != null)
            {
                u.Foto = BuscarFoto(u.IdUsuario);
            }

            return u; // null = login ou senha errados
        }

        // -----------------------------------------------------------------
        // Verifica se já existe alguém com esse login (para não repetir).
        // -----------------------------------------------------------------
        public bool ExisteUsuario(string login)
        {
            const string sql = "SELECT COUNT(*) FROM G8_USUARIO WHERE USUARIO = :USUARIO";

            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleCommand cmd = new OracleCommand(sql, conn);
            cmd.BindByName = true;

            cmd.Parameters.Add("USUARIO", OracleDbType.Varchar2).Value = login;

            // ExecuteScalar devolve só UM valor (aqui, a quantidade de linhas)
            int quantidade = Convert.ToInt32(cmd.ExecuteScalar());

            if (quantidade > 0)
            {
                return true;
            }
            return false;
        }

        // -----------------------------------------------------------------
        // LISTAR todos os usuários (menu ADM > Ger. Usuário)
        // -----------------------------------------------------------------
        public List<Usuario> ListarTodos()
        {
            List<Usuario> lista = new List<Usuario>();

            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleCommand cmd = new OracleCommand("SELECT * FROM G8_USUARIO ORDER BY NOME", conn);
            using OracleDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(LerUsuario(reader));
            }

            return lista;
        }

        // -----------------------------------------------------------------
        // ATUALIZAR os dados de um usuário (Editar Perfil e Ger. Usuário).
        // A linha é encontrada pelo ID_USUARIO. O login não muda.
        // A foto é salva separado, pelo método SalvarFoto.
        // -----------------------------------------------------------------
        public void Atualizar(Usuario U)
        {
            const string sql = @"UPDATE G8_USUARIO
                                    SET SENHA = :SENHA,
                                        NOME = :NOME,
                                        DATA_NASC = :DATA_NASC,
                                        EMAIL = :EMAIL,
                                        ADM = :ADM,
                                        GENERO = :GENERO
                                  WHERE ID_USUARIO = :ID_USUARIO";

            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleCommand cmd = new OracleCommand(sql, conn);
            cmd.BindByName = true;

            cmd.Parameters.Add("SENHA", OracleDbType.Varchar2).Value = U.Senha;
            cmd.Parameters.Add("NOME", OracleDbType.Varchar2).Value = U.Nome;
            cmd.Parameters.Add("DATA_NASC", OracleDbType.Varchar2).Value = U.Data_Nasc;
            cmd.Parameters.Add("EMAIL", OracleDbType.Varchar2).Value = U.Email;
            cmd.Parameters.Add("ADM", OracleDbType.Int32).Value = U.Adm;
            cmd.Parameters.Add("GENERO", OracleDbType.Varchar2).Value = TextoOuNulo(U.Genero);
            cmd.Parameters.Add("ID_USUARIO", OracleDbType.Int32).Value = U.IdUsuario;

            cmd.ExecuteNonQuery();
        }

        // =================================================================
        // FOTO (tabelas G8_IMAGENS e G8_IMAGEM_USUARIO)
        // =================================================================

        // Devolve os BYTES da foto do usuário (guardada no banco, coluna IMAGEM),
        // ou null se ele não tiver foto.
        // O JOIN junta a ligação (G8_IMAGEM_USUARIO) com a imagem (G8_IMAGENS).
        public byte[]? BuscarFoto(int idUsuario)
        {
            const string sql = @"SELECT I.IMAGEM
                                   FROM G8_IMAGENS I
                                   JOIN G8_IMAGEM_USUARIO IU ON IU.ID_IMG = I.ID_IMG
                                  WHERE IU.ID_USUARIO = :ID_USUARIO
                                    AND I.IMAGEM IS NOT NULL
                                  ORDER BY I.ID_IMG DESC";

            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleCommand cmd = new OracleCommand(sql, conn);
            cmd.BindByName = true;
            cmd.Parameters.Add("ID_USUARIO", OracleDbType.Int32).Value = idUsuario;

            using OracleDataReader reader = cmd.ExecuteReader();

            // Pega só a 1ª linha (a imagem mais nova)
            if (reader.Read() && !reader.IsDBNull(0))
            {
                return (byte[])reader.GetValue(0);
            }
            return null;
        }

        // -----------------------------------------------------------------
        // Grava a foto do usuário NO BANCO, tudo numa TRANSAÇÃO:
        //   1) apaga a(s) foto(s) antiga(s) do usuário e a ligação
        //   2) se veio uma foto nova: cadastra na G8_IMAGENS (coluna IMAGEM = BLOB)
        //      e liga ao usuário na G8_IMAGEM_USUARIO
        // bytes == null  =>  usuário ficou sem foto.
        //
        // O ID_IMG não é gerado sozinho pela tabela, então usamos o
        // maior ID que já existe + 1.
        // -----------------------------------------------------------------
        public void SalvarFoto(Usuario u, byte[]? bytes, string nomeArquivo)
        {
            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                // 1) Apaga a(s) foto(s) antiga(s) do usuário e a ligação
                ApagarFotosNaTransacao(conn, transacao, u.IdUsuario);

                if (bytes != null)
                {
                    // 3) Descobre o próximo ID_IMG (NVL troca NULL por 0 quando a tabela está vazia)
                    int idImg;
                    using (OracleCommand cmdId = new OracleCommand(
                               "SELECT NVL(MAX(ID_IMG), 0) + 1 FROM G8_IMAGENS", conn))
                    {
                        cmdId.Transaction = transacao;
                        idImg = Convert.ToInt32(cmdId.ExecuteScalar());
                    }

                    // 4) Cadastra a imagem (a URL guarda só o nome do arquivo; a foto está no BLOB)
                    using (OracleCommand cmdImg = new OracleCommand(
                               @"INSERT INTO G8_IMAGENS (ID_IMG, URL, DESCRICAO, IMAGEM)
                                 VALUES (:ID_IMG, :URL, :DESCRICAO, :IMAGEM)", conn))
                    {
                        cmdImg.Transaction = transacao;
                        cmdImg.BindByName = true;
                        cmdImg.Parameters.Add("ID_IMG", OracleDbType.Int32).Value = idImg;
                        cmdImg.Parameters.Add("URL", OracleDbType.Varchar2).Value =
                            string.IsNullOrWhiteSpace(nomeArquivo) ? DBNull.Value : nomeArquivo;

                        string descricao = "Foto de perfil de " + u.Nome_Usuario;
                        if (descricao.Length > 200) descricao = descricao.Substring(0, 200);
                        cmdImg.Parameters.Add("DESCRICAO", OracleDbType.Varchar2).Value = descricao;

                        cmdImg.Parameters.Add("IMAGEM", OracleDbType.Blob).Value = bytes;
                        cmdImg.ExecuteNonQuery();
                    }

                    // 5) Liga a imagem ao usuário
                    using (OracleCommand cmdLigar = new OracleCommand(
                               @"INSERT INTO G8_IMAGEM_USUARIO (ID_IMG, ID_USUARIO)
                                 VALUES (:ID_IMG, :ID_USUARIO)", conn))
                    {
                        cmdLigar.Transaction = transacao;
                        cmdLigar.BindByName = true;
                        cmdLigar.Parameters.Add("ID_IMG", OracleDbType.Int32).Value = idImg;
                        cmdLigar.Parameters.Add("ID_USUARIO", OracleDbType.Int32).Value = u.IdUsuario;
                        cmdLigar.ExecuteNonQuery();
                    }
                }

                transacao.Commit();
            }
            catch
            {
                transacao.Rollback(); // deu erro: desfaz tudo
                throw;
            }
        }

        // Apaga TODAS as fotos de um usuário (ligação + imagens), dentro da transação.
        // Primeiro a ligação (filha), depois as imagens (mãe).
        private void ApagarFotosNaTransacao(OracleConnection conn, OracleTransaction transacao, int idUsuario)
        {
            List<int> antigas = new List<int>();
            using (OracleCommand cmdAntigas = new OracleCommand(
                       "SELECT ID_IMG FROM G8_IMAGEM_USUARIO WHERE ID_USUARIO = :ID_USUARIO", conn))
            {
                cmdAntigas.Transaction = transacao;
                cmdAntigas.BindByName = true;
                cmdAntigas.Parameters.Add("ID_USUARIO", OracleDbType.Int32).Value = idUsuario;
                using OracleDataReader r = cmdAntigas.ExecuteReader();
                while (r.Read())
                {
                    antigas.Add(Convert.ToInt32(r["ID_IMG"]));
                }
            }

            using (OracleCommand cmdApagar = new OracleCommand(
                       "DELETE FROM G8_IMAGEM_USUARIO WHERE ID_USUARIO = :ID_USUARIO", conn))
            {
                cmdApagar.Transaction = transacao;
                cmdApagar.BindByName = true;
                cmdApagar.Parameters.Add("ID_USUARIO", OracleDbType.Int32).Value = idUsuario;
                cmdApagar.ExecuteNonQuery();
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
        // EXCLUIR USUÁRIO
        // =================================================================

        // Quantos pedidos (de qualquer situação) esse usuário tem.
        // Serve para avisar o ADM antes de excluir.
        public int ContarPedidos(int idUsuario)
        {
            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleCommand cmd = new OracleCommand(
                "SELECT COUNT(*) FROM G8_PEDIDO WHERE ID_USUARIO = :ID_USUARIO", conn);
            cmd.BindByName = true;
            cmd.Parameters.Add("ID_USUARIO", OracleDbType.Int32).Value = idUsuario;
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // Apaga o usuário e TUDO que é dele (pedidos, itens, carrinho e foto),
        // numa transação: ou apaga tudo, ou não apaga nada.
        public void Excluir(int idUsuario)
        {
            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                // 1) Itens dos pedidos dele, depois os pedidos
                Executar(conn, transacao,
                         @"DELETE FROM G8_ITEM_PEDIDO
                            WHERE ID_PEDIDO IN (SELECT ID_PEDIDO FROM G8_PEDIDO
                                                 WHERE ID_USUARIO = :ID_USUARIO)", idUsuario);
                Executar(conn, transacao, "DELETE FROM G8_PEDIDO WHERE ID_USUARIO = :ID_USUARIO", idUsuario);

                // 2) G8_CARRINHO (tabela antiga do grupo): só se ela existir neste banco
                using (OracleCommand cmdTab = new OracleCommand(
                           "SELECT COUNT(*) FROM USER_TABLES WHERE TABLE_NAME = 'G8_CARRINHO'", conn))
                {
                    cmdTab.Transaction = transacao;
                    if (Convert.ToInt32(cmdTab.ExecuteScalar()) > 0)
                    {
                        Executar(conn, transacao, "DELETE FROM G8_CARRINHO WHERE ID_USUARIO = :ID_USUARIO", idUsuario);
                    }
                }

                // 3) A foto
                ApagarFotosNaTransacao(conn, transacao, idUsuario);

                // 4) Por fim, o usuário
                Executar(conn, transacao, "DELETE FROM G8_USUARIO WHERE ID_USUARIO = :ID_USUARIO", idUsuario);

                transacao.Commit();
            }
            catch
            {
                transacao.Rollback();
                throw;
            }
        }

        // Roda um comando que tem só o parâmetro :ID_USUARIO
        private void Executar(OracleConnection conn, OracleTransaction transacao, string sql, int idUsuario)
        {
            using OracleCommand cmd = new OracleCommand(sql, conn);
            cmd.Transaction = transacao;
            cmd.BindByName = true;
            cmd.Parameters.Add("ID_USUARIO", OracleDbType.Int32).Value = idUsuario;
            cmd.ExecuteNonQuery();
        }

        // -----------------------------------------------------------------
        // Se o texto estiver vazio (ou for "Prefiro não dizer"),
        // grava NULL no banco. Senão, grava o próprio texto.
        // -----------------------------------------------------------------
        private object TextoOuNulo(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto) || texto == "Prefiro não dizer")
            {
                return DBNull.Value;
            }
            return texto;
        }
    }
}
