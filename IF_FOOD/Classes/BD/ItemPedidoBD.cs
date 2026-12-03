using IFFood.Classes.BD.Interfaces;

namespace IFFood.Classes.BD
{
    // =====================================================================
    // CLASSE ITEMPEDIDOBD
    // LÊ os itens da tabela G8_ITEM_PEDIDO.
    // (Quem GRAVA os itens é o PedidoBD.Salvar, junto com o pedido.)
    // =====================================================================
    internal class ItemPedidoBD : IBD<ItemPedido>
    {
        // O JOIN junta cada item com o seu produto (G8_PRODUTO) numa consulta só.
        // "I" e "P" são apelidos das tabelas, para escrever menos.
        private const string SQL_ITENS =
            @"SELECT I.ID_PEDIDO, I.QTDE, I.PRECO_UNITARIO,
                     P.ID_PRODUTO, P.NOME_PROD, P.PRECO, P.CATEGORIA, P.DESCRICAO
                FROM G8_ITEM_PEDIDO I
                JOIN G8_PRODUTO P ON P.ID_PRODUTO = I.ID_PRODUTO";

        // Itens de UM pedido
        public List<ItemPedido> ListarPorPedido(int idPedido)
        {
            List<ItemPedido> lista = new List<ItemPedido>();

            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleCommand cmd = new OracleCommand(SQL_ITENS + " WHERE I.ID_PEDIDO = :ID_PEDIDO ORDER BY P.NOME_PROD", conn);
            cmd.BindByName = true;
            cmd.Parameters.Add("ID_PEDIDO", OracleDbType.Int32).Value = idPedido;

            using OracleDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(LerItem(reader));
            }

            return lista;
        }

        // Exigido pela interface IBD<T>: itens de TODOS os pedidos
        public List<ItemPedido> ListarTodos()
        {
            List<ItemPedido> lista = new List<ItemPedido>();

            using OracleConnection conn = ConexaoOracle.ObterConexao();
            using OracleCommand cmd = new OracleCommand(SQL_ITENS + " ORDER BY I.ID_PEDIDO, P.NOME_PROD", conn);
            using OracleDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(LerItem(reader));
            }

            return lista;
        }

        // Exigido pela interface IBD<T>. Os itens são gravados pelo PedidoBD.Salvar.
        public void Atualizar(ItemPedido item)
        {
            throw new NotSupportedException("Os itens são gravados pelo PedidoBD.Salvar.");
        }

        // Transforma a linha atual do reader em um ItemPedido (com o produto dentro)
        private ItemPedido LerItem(OracleDataReader reader)
        {
            Produto p = new Produto();
            p.IdProduto = Convert.ToInt32(reader["ID_PRODUTO"]);
            p.Nome = reader["NOME_PROD"].ToString() ?? "";
            p.Preco = Convert.ToDouble(reader["PRECO"]);           // preço ATUAL do produto
            p.Categoria = reader["CATEGORIA"].ToString() ?? "";
            p.Descricao = reader["DESCRICAO"].ToString() ?? "";

            ItemPedido item = new ItemPedido();
            item.IdPedido = Convert.ToInt32(reader["ID_PEDIDO"]);
            item.Prod = p;
            item.Qtde = Convert.ToInt32(reader["QTDE"]);
            item.Preco_Unitario = Convert.ToDouble(reader["PRECO_UNITARIO"]); // preço de quando entrou no carrinho

            return item;
        }
    }
}
