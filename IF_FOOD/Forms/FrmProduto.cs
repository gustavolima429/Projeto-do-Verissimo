using IFFood.Classes;
using IFFood.Classes.BD;

namespace IFFood
{
    // =====================================================================
    // TELA DE PRODUTO: uma tela só para CADASTRAR e para EDITAR.
    //   new FrmProduto()           -> cadastra um produto novo
    //   new FrmProduto(produto)    -> edita o produto recebido
    // Só grava no banco (tabela G8_PRODUTO) quando clicar em "Salvar".
    // A FOTO do produto também é guardada no banco (G8_IMAGENS + G8_IMAGEM_PRODUTO).
    // =====================================================================
    public partial class FrmProduto : Form
    {
        ProdutoBD PBD = new ProdutoBD();

        // null = modo CADASTRO. Com valor = modo EDIÇÃO.
        Produto? produtoEditado = null;

        // Foto que aparece agora na tela (nada é gravado até clicar em Salvar)
        byte[]? fotoBytes = null;
        string nomeFoto = "";
        bool fotoMudou = false;

        // Construtor para CADASTRAR
        public FrmProduto()
        {
            InitializeComponent();
            Tema.AplicarJanela(this);
        }

        // Construtor para EDITAR (": this()" chama o construtor de cima antes)
        internal FrmProduto(Produto p) : this()
        {
            produtoEditado = p;
        }

        private void FrmProduto_Load(object sender, EventArgs e)
        {
            if (produtoEditado == null)
            {
                // ---- Modo CADASTRO ----
                Text = "Cadastrar Produto";
                nud_Preco.Value = 0;
            }
            else
            {
                // ---- Modo EDIÇÃO: copia os dados do produto para a tela ----
                Text = "Editar Produto";
                tb_Nome.Text = produtoEditado.Nome;
                cmb_Categoria.Text = produtoEditado.Categoria;
                tb_Descricao.Text = produtoEditado.Descricao;
                nud_Preco.Value = (decimal)produtoEditado.Preco; // NumericUpDown usa decimal

                // Busca a foto atual do produto no banco
                try
                {
                    fotoBytes = PBD.BuscarFoto(produtoEditado.IdProduto);
                    MostrarFoto();
                }
                catch (OracleException ex)
                {
                    MessageBox.Show("Não foi possível carregar a foto (" + ex.Number + "): " + ex.Message,
                                    "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // =================================================================
        // FOTO
        // =================================================================
        private void MostrarFoto()
        {
            Image? antiga = pb_Foto.Image;
            pb_Foto.Image = fotoBytes == null ? null : ImagemUtil.BytesParaImagem(fotoBytes);
            antiga?.Dispose();
        }

        private void btn_EscolherFoto_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Escolha a foto do produto";
            ofd.Filter = "Imagens|*.png;*.jpg;*.jpeg;*.bmp;*.gif";

            if (ofd.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                fotoBytes = ImagemUtil.ArquivoParaBytes(ofd.FileName); // lê e reduz a foto
                nomeFoto = Path.GetFileName(ofd.FileName);
                fotoMudou = true;
                MostrarFoto(); // só mostra, ainda NÃO grava
            }
            catch (Exception ex) when (ex is OutOfMemoryException || ex is ArgumentException || ex is IOException)
            {
                MessageBox.Show("Esse arquivo não é uma imagem válida: " + ex.Message, "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_RemoverFoto_Click(object sender, EventArgs e)
        {
            fotoBytes = null;
            nomeFoto = "";
            fotoMudou = true;
            MostrarFoto();
        }

        private void btn_Salvar_Click(object sender, EventArgs e)
        {
            // 1) Validações
            if (string.IsNullOrWhiteSpace(tb_Nome.Text) || string.IsNullOrWhiteSpace(cmb_Categoria.Text))
            {
                MessageBox.Show("Digite o nome e a categoria do produto!", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nud_Preco.Value <= 0)
            {
                MessageBox.Show("O preço precisa ser maior que zero!", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2) Pega os valores da tela
            string nome = tb_Nome.Text.Trim();
            string categoria = cmb_Categoria.Text.Trim();
            string descricao = tb_Descricao.Text.Trim();
            double preco = (double)nud_Preco.Value;

            try
            {
                if (produtoEditado == null)
                {
                    // CADASTRAR: primeiro confere se já existe um produto com esse nome
                    if (PBD.ExisteNome(nome))
                    {
                        MessageBox.Show("Já existe um produto chamado \"" + nome + "\"!", "Aviso",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    Produto novo = new Produto(0, nome, preco, categoria, descricao);
                    novo.Foto = fotoBytes;
                    novo.NomeFoto = nomeFoto;
                    novo.FotoMudou = fotoMudou;
                    PBD.Inserir(novo);
                    MessageBox.Show("Produto cadastrado!", "Sucesso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // EDITAR: monta uma cópia com os dados novos e grava
                    Produto copia = new Produto(produtoEditado.IdProduto, nome, preco, categoria, descricao);
                    copia.Foto = fotoBytes;
                    copia.NomeFoto = nomeFoto;
                    copia.FotoMudou = fotoMudou; // só mexe na foto se ela foi trocada/removida
                    PBD.Atualizar(copia);
                    MessageBox.Show("Produto atualizado!", "Sucesso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK; // fecha avisando que salvou
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Erro no banco Oracle (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel; // fecha sem gravar nada
        }
    }
}
