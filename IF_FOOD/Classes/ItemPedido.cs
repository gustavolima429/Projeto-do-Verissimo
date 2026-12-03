namespace IFFood.Classes
{
    // =====================================================================
    // CLASSE ITEMPEDIDO
    // Um produto dentro de um pedido: qual produto, quantos e a que preço.
    // Corresponde à tabela G8_ITEM_PEDIDO.
    // =====================================================================
    internal class ItemPedido
    {
        public int IdPedido { get; set; }
        public Produto Prod { get; set; }

        public int Qtde;
        public double Preco_Unitario;   // preço no momento em que foi colocado no carrinho

        public ItemPedido()
        {
            Prod = new Produto();
        }

        public ItemPedido(int Id, Produto P, int Qtde, double PrecoUnit) : this()
        {
            IdPedido = Id;
            Prod = P;
            this.Qtde = Qtde;
            Preco_Unitario = PrecoUnit;
        }

        // Valor do item = preço x quantidade
        public double Valor()
        {
            return Preco_Unitario * Qtde;
        }
    }
}
