namespace IFFood.Classes
{
    // =====================================================================
    // CLASSE PRODUTO
    // Cada propriedade corresponde a uma coluna da tabela G8_PRODUTO:
    //   ID_PRODUTO, NOME_PROD, PRECO, CATEGORIA, DESCRICAO
    // =====================================================================
    internal class Produto
    {
        public int IdProduto { get; set; }
        public string Nome { get; set; } = "";       // coluna NOME_PROD (até 30 letras)
        public double Preco { get; set; }            // coluna PRECO (NUMBER(4,2): no máximo 99,99 - veja o G8.sql)
        public string Categoria { get; set; } = "";  // ex.: Lanche, Bebida, Sobremesa
        public string Descricao { get; set; } = "";  // opcional (até 50 letras)

        // ---- Foto do produto (fica DENTRO do banco: G8_IMAGENS.IMAGEM, tipo BLOB) ----
        // A foto NÃO vem no ListarTodos (seria pesado). Use ProdutoBD.BuscarFoto(id).
        public byte[]? Foto { get; set; } = null;     // bytes da foto escolhida na tela
        public string NomeFoto { get; set; } = "";    // nome do arquivo (vai para a coluna URL)
        public bool FotoMudou { get; set; } = false;  // true = ao salvar, grava/troca/remove a foto

        public Produto()
        {
        }

        public Produto(int Id, string Nome, double Preco, string Categoria, string Descricao)
        {
            IdProduto = Id;
            this.Nome = Nome;
            this.Preco = Preco;
            this.Categoria = Categoria;
            this.Descricao = Descricao;
        }

        // Texto que aparece quando o produto é mostrado numa ListBox.
        // "C2" = formato de dinheiro com 2 casas (ex.: R$ 7,50)
        public override string ToString()
        {
            return Nome + "  |  " + Categoria + "  |  " + Preco.ToString("C2");
        }
    }
}
