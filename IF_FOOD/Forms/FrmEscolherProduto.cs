using IFFood.Classes;
using IFFood.Classes.BD;

namespace IFFood
{
    // =====================================================================
    // TELA PARA ESCOLHER UM PRODUTO DA LISTA
    // Mostra todos os produtos numa ListBox. Quando a pessoa escolhe um,
    // a tela fecha com DialogResult.OK e o produto fica em ProdutoEscolhido.
    //
    // O texto do botão muda conforme quem chamou a tela:
    //   new FrmEscolherProduto("Editar selecionado")      -> ADM (agora)
    //   new FrmEscolherProduto("Adicionar ao carrinho")   -> Carrinho (Passo 8)
    // =====================================================================
    public partial class FrmEscolherProduto : Form
    {
        ProdutoBD PBD = new ProdutoBD();
        List<Produto> produtos = new List<Produto>();

        // Quem chamou esta tela lê esta propriedade depois que ela fecha
        internal Produto? ProdutoEscolhido = null;

        public FrmEscolherProduto(string textoBotao)
        {
            InitializeComponent();
            Tema.AplicarJanela(this);
            Tema.Faixa(lbl_Instrucao);
            btn_Escolher.Text = textoBotao;
        }

        private void FrmEscolherProduto_Load(object sender, EventArgs e)
        {
            CarregarLista();
        }

        private void CarregarLista()
        {
            try
            {
                produtos = PBD.ListarTodos();

                lb_Produtos.Items.Clear();
                foreach (Produto p in produtos)
                {
                    lb_Produtos.Items.Add(p.ToString()); // usa o ToString() da classe Produto
                }

                lbl_Total.Text = produtos.Count + " produto(s)";
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Erro ao carregar os produtos (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Mostra a foto (guardada no banco) do produto selecionado
        private void lb_Produtos_SelectedIndexChanged(object? sender, EventArgs e)
        {
            Image? antiga = pb_Previa.Image;
            pb_Previa.Image = null;
            antiga?.Dispose();

            if (lb_Produtos.SelectedIndex < 0)
            {
                return;
            }

            try
            {
                byte[]? bytes = PBD.BuscarFoto(produtos[lb_Produtos.SelectedIndex].IdProduto);
                if (bytes != null)
                {
                    pb_Previa.Image = ImagemUtil.BytesParaImagem(bytes);
                }
            }
            catch (OracleException)
            {
                // sem foto/erro ao buscar: a prévia fica vazia e a lista continua funcionando
            }
        }

        private void Escolher()
        {
            // SelectedIndex = -1 quando nada está selecionado
            if (lb_Produtos.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione um produto da lista!", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // A posição na ListBox é a mesma posição na List<Produto>
            ProdutoEscolhido = produtos[lb_Produtos.SelectedIndex];
            DialogResult = DialogResult.OK;
        }

        private void btn_Escolher_Click(object sender, EventArgs e)
        {
            Escolher();
        }

        // Clique duplo na lista faz a mesma coisa que o botão
        private void lb_Produtos_DoubleClick(object sender, EventArgs e)
        {
            Escolher();
        }

        private void btn_Fechar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
