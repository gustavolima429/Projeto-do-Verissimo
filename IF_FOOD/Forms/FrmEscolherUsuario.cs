using IFFood.Classes;
using IFFood.Classes.BD;

namespace IFFood
{
    // =====================================================================
    // TELA PARA ESCOLHER UM USUÁRIO DA LISTA
    // Funciona igual à FrmEscolherProduto do Passo 6:
    // fecha com DialogResult.OK e o usuário fica em UsuarioEscolhido.
    // =====================================================================
    public partial class FrmEscolherUsuario : Form
    {
        UsuarioBD UBD = new UsuarioBD();
        List<Usuario> usuarios = new List<Usuario>();

        internal Usuario? UsuarioEscolhido = null;

        // textoBotao: "Editar selecionado" (padrão) ou "Excluir selecionado"
        public FrmEscolherUsuario(string textoBotao = "Editar selecionado")
        {
            InitializeComponent();
            Tema.AplicarJanela(this);
            Tema.Faixa(lbl_Instrucao);
            btn_Escolher.Text = textoBotao;
        }

        private void FrmEscolherUsuario_Load(object sender, EventArgs e)
        {
            try
            {
                usuarios = UBD.ListarTodos();

                lb_Usuarios.Items.Clear();
                foreach (Usuario u in usuarios)
                {
                    lb_Usuarios.Items.Add(u.ToString()); // ex.: "joaosilva - João Silva (ADM)"
                }

                lbl_Total.Text = usuarios.Count + " usuário(s)";
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Erro ao carregar os usuários (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Escolher()
        {
            if (lb_Usuarios.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione um usuário da lista!", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UsuarioEscolhido = usuarios[lb_Usuarios.SelectedIndex];
            DialogResult = DialogResult.OK;
        }

        private void btn_Escolher_Click(object sender, EventArgs e)
        {
            Escolher();
        }

        private void lb_Usuarios_DoubleClick(object sender, EventArgs e)
        {
            Escolher();
        }

        private void btn_Fechar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
