namespace IFFood.Classes.BD
{
    // =====================================================================
    // CLASSE BANCOSETUP
    // Confere, ao abrir o programa, se as tabelas do grupo existem.
    // Se alguma NÃO existir, cria (só tabelas com prefixo G8_).
    // Também prepara as FOTOS DOS PRODUTOS (G8_IMAGENS.IMAGEM + G8_IMAGEM_PRODUTO).
    // Nunca mexe em tabela que não começa com G8_ (PRODUTO, PEDIDO, ITEM_PEDIDO...).
    // Isso resolve o erro "tabela ou view não existe" (ORA-00942).
    // =====================================================================
    internal static class BancoSetup
    {
        public static void GarantirTabelas()
        {
            OracleConnection conn;
            try
            {
                conn = ConexaoOracle.ObterConexao(); // se falhar, ela mesma avisa
            }
            catch
            {
                return;
            }

            using (conn)
            {
                try
                {
                    // G8_PRODUTO (só se não existir; o cardápio precisa dela)
                    if (!TabelaExiste(conn, "G8_PRODUTO"))
                    {
                        Executar(conn, @"CREATE TABLE G8_PRODUTO (
                                            ID_PRODUTO NUMBER(10) NOT NULL PRIMARY KEY,
                                            NOME_PROD  VARCHAR2(30) NOT NULL,
                                            PRECO      NUMBER(4,2) NOT NULL,
                                            CATEGORIA  VARCHAR2(20) NOT NULL,
                                            DESCRICAO  VARCHAR2(50))");
                    }

                    // G8_PRODUTO já existia com preço menor que (4,2)? Aumenta para NUMBER(4,2).
                    // (Aumentar a precisão é permitido mesmo com produtos cadastrados.)
                    if (TabelaExiste(conn, "G8_PRODUTO"))
                    {
                        int precisao = PrecisaoColuna(conn, "G8_PRODUTO", "PRECO");
                        if (precisao > 0 && precisao < 4)
                        {
                            Executar(conn, "ALTER TABLE G8_PRODUTO MODIFY (PRECO NUMBER(4,2))");
                        }
                    }

                    // G8_PEDIDO
                    if (!TabelaExiste(conn, "G8_PEDIDO"))
                    {
                        Executar(conn, @"CREATE TABLE G8_PEDIDO (
                                            ID_PEDIDO   NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                                            ID_USUARIO  NUMBER(10) NOT NULL,
                                            STATUS      VARCHAR2(12) DEFAULT 'RASCUNHO' NOT NULL
                                                        CHECK (STATUS IN ('RASCUNHO','CONFIRMADO','FINALIZADO')),
                                            DATA_PEDIDO DATE DEFAULT SYSDATE NOT NULL,
                                            QTDE_TOTAL  NUMBER(6) DEFAULT 0 NOT NULL,
                                            VALOR_TOTAL NUMBER(10,2) DEFAULT 0 NOT NULL)");
                    }

                    // G8_ITEM_PEDIDO
                    if (!TabelaExiste(conn, "G8_ITEM_PEDIDO"))
                    {
                        Executar(conn, @"CREATE TABLE G8_ITEM_PEDIDO (
                                            ID_PEDIDO      NUMBER(10) NOT NULL
                                                           REFERENCES G8_PEDIDO (ID_PEDIDO) ON DELETE CASCADE,
                                            ID_PRODUTO     NUMBER(10) NOT NULL,
                                            QTDE           NUMBER(4) NOT NULL CHECK (QTDE > 0),
                                            PRECO_UNITARIO NUMBER(8,2) NOT NULL,
                                            PRIMARY KEY (ID_PEDIDO, ID_PRODUTO))");
                    }

                    // ---- FOTOS DOS PRODUTOS (só tabelas G8_) ----
                    // A foto fica dentro do banco: coluna IMAGEM (BLOB) da G8_IMAGENS.
                    if (TabelaExiste(conn, "G8_IMAGENS"))
                    {
                        // Coluna IMAGEM (BLOB): cria só se ainda não existir
                        if (!ColunaExiste(conn, "G8_IMAGENS", "IMAGEM"))
                        {
                            Executar(conn, "ALTER TABLE G8_IMAGENS ADD (IMAGEM BLOB)");
                        }

                        // A URL passa a ser opcional (a foto do produto não tem caminho)
                        if (!ColunaAceitaNulo(conn, "G8_IMAGENS", "URL"))
                        {
                            Executar(conn, "ALTER TABLE G8_IMAGENS MODIFY (URL NULL)");
                        }
                    }

                    // G8_IMAGEM_PRODUTO: liga a foto ao produto (aponta para G8_PRODUTO, que é a nossa)
                    if (TabelaExiste(conn, "G8_IMAGENS"))
                    {
                        // Versão antiga do script apontava para PRODUTO (que não é nossa).
                        // Se ela ainda está vazia, é uma tabela G8_ nossa: apaga e refaz certo.
                        if (TabelaExiste(conn, "G8_IMAGEM_PRODUTO")
                            && LigacaoApontaParaProdutoAntigo(conn)
                            && TabelaVazia(conn, "G8_IMAGEM_PRODUTO"))
                        {
                            Executar(conn, "DROP TABLE G8_IMAGEM_PRODUTO");
                        }

                        if (!TabelaExiste(conn, "G8_IMAGEM_PRODUTO"))
                        {
                            Executar(conn, @"CREATE TABLE G8_IMAGEM_PRODUTO (
                                                ID_IMG     INTEGER NOT NULL,
                                                ID_PRODUTO INTEGER NOT NULL,
                                                PRIMARY KEY (ID_IMG, ID_PRODUTO),
                                                FOREIGN KEY (ID_PRODUTO) REFERENCES G8_PRODUTO (ID_PRODUTO),
                                                FOREIGN KEY (ID_IMG) REFERENCES G8_IMAGENS (ID_IMG))");
                        }
                    }
                }
                catch (OracleException ex)
                {
                    MessageBox.Show("Não foi possível criar as tabelas do banco (" + ex.Number + "): " + ex.Message
                                    + Environment.NewLine + Environment.NewLine
                                    + "Peça para quem administra o banco rodar o trecho de G8_PEDIDO / G8_ITEM_PEDIDO do G8.sql.",
                                    "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Consulta o catálogo do Oracle (USER_TABLES) para saber se a tabela existe
        private static bool TabelaExiste(OracleConnection conn, string nome)
        {
            using OracleCommand cmd = new OracleCommand(
                "SELECT COUNT(*) FROM USER_TABLES WHERE TABLE_NAME = :NOME", conn);
            cmd.BindByName = true;
            cmd.Parameters.Add("NOME", OracleDbType.Varchar2).Value = nome;

            int quantidade = Convert.ToInt32(cmd.ExecuteScalar());

            if (quantidade > 0)
            {
                return true;
            }
            return false;
        }

        // A G8_IMAGEM_PRODUTO está ligada à tabela PRODUTO (errada) em vez da G8_PRODUTO?
        private static bool LigacaoApontaParaProdutoAntigo(OracleConnection conn)
        {
            using OracleCommand cmd = new OracleCommand(
                @"SELECT COUNT(*)
                    FROM USER_CONSTRAINTS C
                    JOIN USER_CONSTRAINTS R ON R.CONSTRAINT_NAME = C.R_CONSTRAINT_NAME
                   WHERE C.TABLE_NAME = 'G8_IMAGEM_PRODUTO'
                     AND C.CONSTRAINT_TYPE = 'R'
                     AND R.TABLE_NAME = 'PRODUTO'", conn);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        private static bool TabelaVazia(OracleConnection conn, string tabela)
        {
            // O nome vem do nosso próprio código (nunca do usuário), então pode ir no texto do SQL
            using OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM " + tabela, conn);
            return Convert.ToInt32(cmd.ExecuteScalar()) == 0;
        }

        // Precisão (total de dígitos) de uma coluna NUMBER. Devolve 0 se não achar.
        private static int PrecisaoColuna(OracleConnection conn, string tabela, string coluna)
        {
            using OracleCommand cmd = new OracleCommand(
                "SELECT DATA_PRECISION FROM USER_TAB_COLUMNS WHERE TABLE_NAME = :TAB AND COLUMN_NAME = :COL", conn);
            cmd.BindByName = true;
            cmd.Parameters.Add("TAB", OracleDbType.Varchar2).Value = tabela;
            cmd.Parameters.Add("COL", OracleDbType.Varchar2).Value = coluna;
            object? r = cmd.ExecuteScalar();
            if (r == null || r == DBNull.Value)
            {
                return 0;
            }
            return Convert.ToInt32(r);
        }

        // A coluna existe nessa tabela?
        private static bool ColunaExiste(OracleConnection conn, string tabela, string coluna)
        {
            using OracleCommand cmd = new OracleCommand(
                "SELECT COUNT(*) FROM USER_TAB_COLUMNS WHERE TABLE_NAME = :TAB AND COLUMN_NAME = :COL", conn);
            cmd.BindByName = true;
            cmd.Parameters.Add("TAB", OracleDbType.Varchar2).Value = tabela;
            cmd.Parameters.Add("COL", OracleDbType.Varchar2).Value = coluna;
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        // A coluna aceita NULL? (NULLABLE = 'Y')
        private static bool ColunaAceitaNulo(OracleConnection conn, string tabela, string coluna)
        {
            using OracleCommand cmd = new OracleCommand(
                "SELECT NULLABLE FROM USER_TAB_COLUMNS WHERE TABLE_NAME = :TAB AND COLUMN_NAME = :COL", conn);
            cmd.BindByName = true;
            cmd.Parameters.Add("TAB", OracleDbType.Varchar2).Value = tabela;
            cmd.Parameters.Add("COL", OracleDbType.Varchar2).Value = coluna;
            object? r = cmd.ExecuteScalar();
            return r == null || r.ToString() == "Y";
        }

        private static void Executar(OracleConnection conn, string sql)
        {
            using OracleCommand cmd = new OracleCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
    }
}
