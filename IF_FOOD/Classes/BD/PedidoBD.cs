using IFFood.Classes.BD.Interfaces;

namespace IFFood.Classes.BD
{
    // =====================================================================
    // CLASSE PEDIDOBD
    // Tudo que mexe com as tabelas G8_PEDIDO e G8_ITEM_PEDIDO fica aqui.
    // =====================================================================
    internal class PedidoBD : IBD<Pedido>
    {
        ItemPedidoBD itemBD = new ItemPedidoBD();

        // =================================================================
        // LEITURA
        // =================================================================

        // O JOIN com a G8_USUARIO traz o LOGIN de quem fez o pedido
        // (a G8_PEDIDO só guarda o ID_USUARIO). "P" e "U" são apelidos das tabelas.
        private const string SQL_PEDIDOS =
            @"SELECT P.*, U.USUARIO
                FROM G8_PEDIDO P
                JOIN G8_USUARIO U ON U.ID_USUARIO = P.ID_USUARIO ";

        // TODOS os pedidos, do MAIS RECENTE para o MAIS ANTIGO (histórico).
        // DESC = ordem decrescente (maior data primeiro).
        // Se dois pedidos tiverem a mesma data/hora, o de ID maior (mais novo) vem antes.
        public List<Pedido> ListarTodos()
        {
            return Carregar(SQL_PEDIDOS + "ORDER BY P.DATA_PEDIDO DESC, P.ID_PEDIDO DESC", 0);
        }

        // Pedidos de UM usuário, do mais recente para o mais antigo ("Outros")
        public List<Pedido> ListarPorUsuario(int idUsuario)
        {
            return Carregar(SQL_PEDIDOS + @"WHERE P.ID_USUARIO = :ID_USUARIO
                                            ORDER BY P.DATA_PEDIDO DESC, P.ID_PEDIDO DESC", idUsuario);
        }

        // O rascunho mais recente do usuário (é o que abre no carrinho).
        // Devolve null se ele não tiver nenhum rascunho.
        public Pedido? BuscarRascunhoMaisRecente(int idUsuario)
        {
            List<Pedido> lista = Carregar(SQL_PEDIDOS + @"WHERE P.ID_USUARIO = :ID_USUARIO
                                                            AND P.STATUS = 'RASCUNHO'
                                                          ORDER BY P.DATA_PEDIDO DESC", idUsuario);

            if (lista.Count > 0)
            {
                return lista[0]; // o primeiro é o mais recente (ORDER BY ... DESC)
            }
            return null;
        }

        // Roda o SELECT e monta a lista de pedidos, já com os itens.
        // idUsuario = 0 quando o SELECT não tem o parâmetro :ID_USUARIO.
        private List<Pedido> Carregar(string sql, int idUsuario)
        {
            List<Pedido> lista = new List<Pedido>();

            // 1) Lê os cabeçalhos dos pedidos
            using (OracleConnection conn = ConexaoOracle.ObterConexao())
            using (OracleCommand cmd = new OracleCommand(sql, conn))
            {
                cmd.BindByName = true;
                if (idUsuario != 0)
                {
                    cmd.Parameters.Add("ID_USUARIO", OracleDbType.Int32).Value = idUsuario;
                }

                using (OracleDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Pedido p = new Pedido();
                        p.IdPedido = Convert.ToInt32(reader["ID_PEDIDO"]);
                        p.IdUsuario = Convert.ToInt32(reader["ID_USUARIO"]);
                        p.Usuario = reader["USUARIO"].ToString() ?? "";
                        p.Status = reader["STATUS"].ToString() ?? "";
                        p.DataPedido = Convert.ToDateTime(reader["DATA_PEDIDO"]);
                        p.QtdeTotal = Convert.ToInt32(reader["QTDE_TOTAL"]);
                        p.ValorTotal = Convert.ToDouble(reader["VALOR_TOTAL"]);
                        lista.Add(p);
                    }
                }
            }

            // 2) Depois (com a primeira conexão já fechada) carrega os itens de cada um
            foreach (Pedido p in lista)
            {
                p.ListaItens = itemBD.ListarPorPedido(p.IdPedido);
            }

            return lista;
        }

        // =================================================================
        // GRAVAÇÃO
        // =================================================================

        // -----------------------------------------------------------------
        // FINALIZAR: muda um pedido CONFIRMADO para FINALIZADO (entregue).
        // A data NÃO muda: ela continua sendo a data em que o pedido foi feito,
        // assim o histórico fica na ordem certa.
        // Devolve false se o pedido não estava CONFIRMADO.
        // -----------------------------------------------------------------
        public bool Finalizar(int idPedido)
        {
            const string sql = @"UPDATE G8_PEDIDO
                                    SET STATUS = 'FINALIZADO'
                                  WHERE ID_PEDIDO = :ID_PEDIDO
                                    AND STATUS = 'CONFIRMADO'";

            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleCommand cmd = new OracleCommand(sql, conn);
            cmd.BindByName = true;
            cmd.Parameters.Add("ID_PEDIDO", OracleDbType.Int32).Value = idPedido;

            int linhas = cmd.ExecuteNonQuery(); // quantas linhas mudaram

            if (linhas > 0)
            {
                return true;
            }
            return false;
        }

        // Exigido pela interface IBD<T>: faz a mesma coisa que Salvar
        public void Atualizar(Pedido pedido)
        {
            Salvar(pedido);
        }

        // -----------------------------------------------------------------
        // SALVAR o pedido inteiro (cabeçalho + itens) numa TRANSAÇÃO:
        // ou grava TUDO, ou não grava NADA (se der erro no meio, desfaz).
        // (A G8_PRODUTO não tem coluna de estoque, então não mexemos nela.)
        // -----------------------------------------------------------------
        public void Salvar(Pedido pedido)
        {
            pedido.RecalcularTotais();

            int idAntes = pedido.IdPedido; // para voltar atrás se der erro

            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleTransaction transacao = conn.BeginTransaction();

            try
            {
                // ---------- 1) Cabeçalho ----------
                if (pedido.IdPedido == 0)
                {
                    // Pedido NOVO: INSERT e pega o ID que o Oracle gerou
                    const string sqlInsert = @"INSERT INTO G8_PEDIDO
                                               (ID_USUARIO, STATUS, DATA_PEDIDO, QTDE_TOTAL, VALOR_TOTAL)
                                               VALUES (:ID_USUARIO, :STATUS, SYSDATE, :QTDE, :VALOR)
                                               RETURNING ID_PEDIDO INTO :ID_PEDIDO";

                    using OracleCommand cmd = new OracleCommand(sqlInsert, conn);
                    cmd.Transaction = transacao;
                    cmd.BindByName = true;
                    cmd.Parameters.Add("ID_USUARIO", OracleDbType.Int32).Value = pedido.IdUsuario;
                    cmd.Parameters.Add("STATUS", OracleDbType.Varchar2).Value = pedido.Status;
                    cmd.Parameters.Add("QTDE", OracleDbType.Int32).Value = pedido.QtdeTotal;
                    cmd.Parameters.Add("VALOR", OracleDbType.Decimal).Value = pedido.ValorTotal;

                    // Parâmetro de SAÍDA: o Oracle devolve o ID gerado aqui
                    OracleParameter paramId = cmd.Parameters.Add("ID_PEDIDO", OracleDbType.Int32);
                    paramId.Direction = System.Data.ParameterDirection.Output;

                    cmd.ExecuteNonQuery();

                    pedido.IdPedido = Convert.ToInt32(Convert.ToString(paramId.Value));
                }
                else
                {
                    // Pedido que JÁ EXISTE: UPDATE
                    const string sqlUpdate = @"UPDATE G8_PEDIDO
                                                  SET STATUS = :STATUS,
                                                      DATA_PEDIDO = SYSDATE,
                                                      QTDE_TOTAL = :QTDE,
                                                      VALOR_TOTAL = :VALOR
                                                WHERE ID_PEDIDO = :ID_PEDIDO";

                    using OracleCommand cmd = new OracleCommand(sqlUpdate, conn);
                    cmd.Transaction = transacao;
                    cmd.BindByName = true;
                    cmd.Parameters.Add("STATUS", OracleDbType.Varchar2).Value = pedido.Status;
                    cmd.Parameters.Add("QTDE", OracleDbType.Int32).Value = pedido.QtdeTotal;
                    cmd.Parameters.Add("VALOR", OracleDbType.Decimal).Value = pedido.ValorTotal;
                    cmd.Parameters.Add("ID_PEDIDO", OracleDbType.Int32).Value = pedido.IdPedido;
                    cmd.ExecuteNonQuery();
                }

                // ---------- 2) Apaga os itens antigos ----------
                using (OracleCommand cmdApagar = new OracleCommand(
                           "DELETE FROM G8_ITEM_PEDIDO WHERE ID_PEDIDO = :ID_PEDIDO", conn))
                {
                    cmdApagar.Transaction = transacao;
                    cmdApagar.BindByName = true;
                    cmdApagar.Parameters.Add("ID_PEDIDO", OracleDbType.Int32).Value = pedido.IdPedido;
                    cmdApagar.ExecuteNonQuery();
                }

                // ---------- 3) Insere os itens atuais ----------
                foreach (ItemPedido item in pedido.ListaItens)
                {
                    using OracleCommand cmdItem = new OracleCommand(
                        @"INSERT INTO G8_ITEM_PEDIDO (ID_PEDIDO, ID_PRODUTO, QTDE, PRECO_UNITARIO)
                          VALUES (:ID_PEDIDO, :ID_PRODUTO, :QTDE, :PRECO)", conn);
                    cmdItem.Transaction = transacao;
                    cmdItem.BindByName = true;
                    cmdItem.Parameters.Add("ID_PEDIDO", OracleDbType.Int32).Value = pedido.IdPedido;
                    cmdItem.Parameters.Add("ID_PRODUTO", OracleDbType.Int32).Value = item.Prod.IdProduto;
                    cmdItem.Parameters.Add("QTDE", OracleDbType.Int32).Value = item.Qtde;
                    cmdItem.Parameters.Add("PRECO", OracleDbType.Decimal).Value = item.Preco_Unitario;
                    cmdItem.ExecuteNonQuery();
                }

                // ---------- 4) Deu tudo certo: confirma de verdade ----------
                transacao.Commit();
            }
            catch
            {
                // Deu erro em qualquer parte: desfaz TUDO
                transacao.Rollback();
                pedido.IdPedido = idAntes; // se era novo, continua sendo novo (ID 0)
                throw; // repassa o erro para a tela mostrar a mensagem
            }
        }
    }
}
