namespace IFFood.Classes
{
    // =====================================================================
    // CLASSE PEDIDO
    // Um pedido = cabeçalho (de quem é, situação, data, totais)
    //           + lista de itens (ListaItens).
    // Corresponde às tabelas G8_PEDIDO e G8_ITEM_PEDIDO.
    // =====================================================================
    internal class Pedido
    {
        // Situações possíveis. Usar estas constantes evita erro de digitação
        // (escrever "RASCUNHU" daria erro no banco, mas Pedido.RASCUNHU nem compila).
        public const string RASCUNHO = "RASCUNHO";
        public const string CONFIRMADO = "CONFIRMADO";
        public const string FINALIZADO = "FINALIZADO";

        public int IdPedido { get; set; }              // 0 = ainda não foi gravado no banco
        public int IdUsuario { get; set; }             // quem fez o pedido (coluna ID_USUARIO)
        public string Usuario { get; set; } = "";      // login de quem fez (só para mostrar na tela)
        public string Status { get; set; } = RASCUNHO;
        public DateTime DataPedido { get; set; } = DateTime.Now;
        public int QtdeTotal { get; set; }
        public double ValorTotal { get; set; }

        public List<ItemPedido> ListaItens { get; set; }

        public Pedido()
        {
            ListaItens = new List<ItemPedido>();
        }

        // Código que aparece na tela. Ex.: ID 7 -> "PED00007"
        // Só tem "get": é calculado a partir do ID, não é guardado no banco.
        public string Codigo
        {
            get
            {
                if (IdPedido == 0)
                {
                    return "NOVO";
                }
                return "PED" + IdPedido.ToString("D5"); // D5 = 5 dígitos, com zeros na frente
            }
        }

        // Soma a quantidade e o valor de todos os itens
        public void RecalcularTotais()
        {
            QtdeTotal = 0;
            ValorTotal = 0;

            foreach (ItemPedido item in ListaItens)
            {
                QtdeTotal = QtdeTotal + item.Qtde;
                ValorTotal = ValorTotal + item.Valor();
            }
        }

        // Procura na lista o item de um produto. Devolve null se não achar.
        public ItemPedido? BuscarItem(int idProduto)
        {
            foreach (ItemPedido item in ListaItens)
            {
                if (item.Prod.IdProduto == idProduto)
                {
                    return item;
                }
            }
            return null;
        }

        // ---------------------------------------------------------------
        // Faz uma CÓPIA do pedido, com cópias dos itens também.
        // O carrinho trabalha em cima da cópia: se a pessoa fechar sem
        // salvar, o pedido original continua do jeito que estava.
        // ---------------------------------------------------------------
        public Pedido Copiar()
        {
            Pedido copia = new Pedido();
            copia.IdPedido = IdPedido;
            copia.IdUsuario = IdUsuario;
            copia.Usuario = Usuario;
            copia.Status = Status;
            copia.DataPedido = DataPedido;

            foreach (ItemPedido item in ListaItens)
            {
                // "new ItemPedido": um objeto NOVO, senão mexer na cópia mexeria no original
                copia.ListaItens.Add(new ItemPedido(item.IdPedido, item.Prod, item.Qtde, item.Preco_Unitario));
            }

            copia.RecalcularTotais();
            return copia;
        }
    }
}
