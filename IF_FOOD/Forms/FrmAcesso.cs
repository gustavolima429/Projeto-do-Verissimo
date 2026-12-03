using IFFood.Classes;
using IFFood.Classes.BD;

namespace IFFood
{
    // =====================================================================
    // TELA DE ACESSO = LOGIN + CADASTRO numa tela só.
    //  - Abre mostrando o grupo de LOGIN (gb_Login).
    //  - O botão "Não tenho conta" esconde o login e mostra o CADASTRO (gb_Cadastro).
    //  - O botão "Já tenho conta" faz o contrário.
    // =====================================================================
    public partial class FrmAcesso : Form
    {
        UsuarioBD UBD = new UsuarioBD();
        Verificadores V = new Verificadores();

        public FrmAcesso()
        {
            InitializeComponent();
            Tema.PapelDeParede(this);
            Tema.AplicarJanela(this, true);
            Tema.AplicarMenuCompacto(menuAcesso);
            pb_Logo.Image = Tema.LogoSemFundo;
            pb_Logo.BackColor = Color.Transparent;
        }

        private void FrmAcesso_Load(object sender, EventArgs e)
        {
            MostrarLogin(); // a tela sempre começa no login
        }

        // =================================================================
        // TROCAR ENTRE LOGIN E CADASTRO
        // =================================================================
        private void MostrarLogin()
        {
            gb_Cadastro.Visible = false;
            gb_Login.Visible = true;
            AcceptButton = btn_Entrar;     // ENTER = clicar em "Entrar"
            tb_LoginUsuario.Focus();
        }

        private void MostrarCadastro()
        {
            gb_Login.Visible = false;
            gb_Cadastro.Visible = true;
            AcceptButton = btn_ConfirmarCadastro; // ENTER = clicar em "Cadastrar"
            tb_CadUsuario.Focus();
        }

        // Os botões e os itens do menu chamam os mesmos métodos acima
        private void btn_NaoTenhoConta_Click(object sender, EventArgs e)
        {
            MostrarCadastro();
        }

        private void btn_JaTenhoConta_Click(object sender, EventArgs e)
        {
            LimparCadastro();
            MostrarLogin();
        }

        private void mi_Entrar_Click(object sender, EventArgs e)
        {
            MostrarLogin();
        }

        private void mi_CriarConta_Click(object sender, EventArgs e)
        {
            MostrarCadastro();
        }

        private void mi_Sair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void mi_Sobre_Click(object sender, EventArgs e)
        {
            MessageBox.Show("IF Food - Projeto do Técnico em Informática", "Sobre",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =================================================================
        // LOGIN
        // =================================================================
        private void cb_MostrarSenha_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_MostrarSenha.Checked)
            {
                tb_LoginSenha.PasswordChar = '\0'; // '\0' = sem máscara (mostra a senha)
            }
            else
            {
                tb_LoginSenha.PasswordChar = '●';
            }
        }

        private void btn_Entrar_Click(object sender, EventArgs e)
        {
            // 1) Campos vazios?
            if (!V.CamposEstaoPreenchidos(tb_LoginUsuario, tb_LoginSenha))
            {
                MessageBox.Show("Digite o usuário e a senha!", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // para aqui e não continua
            }

            try
            {
                // 2) Procura no banco
                Usuario? u = UBD.Login(tb_LoginUsuario.Text, tb_LoginSenha.Text);

                if (u == null)
                {
                    MessageBox.Show("Usuário ou senha incorretos!", "Aviso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3) Deu certo: guarda quem logou e abre a tela principal
                Sessao.Entrar(u);
                AbrirPrincipal();
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Erro no banco Oracle (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AbrirPrincipal()
        {
            Hide(); // esconde a tela de login

            FrmPrincipal principal = new FrmPrincipal();
            principal.ShowDialog(); // o código PARA aqui até a tela principal fechar

            // Voltou da tela principal (o usuário clicou em "Sair")
            Sessao.Sair();
            tb_LoginSenha.Text = "";
            cb_MostrarSenha.Checked = false;
            Show();
            MostrarLogin();
        }

        // =================================================================
        // CADASTRO
        // =================================================================
        private void btn_ConfirmarCadastro_Click(object sender, EventArgs e)
        {
            // 1) Campos obrigatórios
            if (!V.CamposEstaoPreenchidos(tb_CadUsuario, tb_CadSenha, tb_CadConfirma, tb_CadNome, tb_CadEmail))
            {
                MessageBox.Show("Preencha todos os campos!", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2) Tamanho do usuário
            if (tb_CadUsuario.Text.Length < 5 || tb_CadUsuario.Text.Length > 20)
            {
                MessageBox.Show("O usuário precisa ter entre 5 e 20 caracteres!", "Aviso");
                return;
            }

            // 3) Tamanho da senha
            if (tb_CadSenha.Text.Length < 5 || tb_CadSenha.Text.Length > 12)
            {
                MessageBox.Show("A senha precisa ter entre 5 e 12 caracteres!", "Aviso");
                return;
            }

            // 4) Senhas iguais
            if (tb_CadSenha.Text != tb_CadConfirma.Text)
            {
                MessageBox.Show("As senhas não coincidem!", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 5) Login já usado?
                if (UBD.ExisteUsuario(tb_CadUsuario.Text))
                {
                    MessageBox.Show("Esse usuário já existe. Escolha outro!", "Aviso");
                    return;
                }

                // 6) Gênero é opcional
                string genero = "";
                if (cmb_CadGenero.SelectedIndex >= 0)
                {
                    genero = cmb_CadGenero.Text;
                }

                // 7) Monta o objeto e grava. Cadastro público = sempre CLIENTE (Adm = 0)
                Usuario novo = new Usuario(
                    tb_CadUsuario.Text,
                    tb_CadSenha.Text,
                    tb_CadNome.Text,
                    dtp_CadNascimento.Value.ToString("dd/MM/yyyy"),
                    tb_CadEmail.Text,
                    0,
                    genero);

                UBD.Inserir(novo);

                MessageBox.Show("Cadastro feito com sucesso! Agora é só entrar.", "Sucesso",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 8) Volta para o login já com o usuário preenchido
                tb_LoginUsuario.Text = tb_CadUsuario.Text;
                LimparCadastro();
                MostrarLogin();
                tb_LoginSenha.Focus();
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Erro no banco Oracle (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparCadastro()
        {
            tb_CadUsuario.Text = "";
            tb_CadSenha.Text = "";
            tb_CadConfirma.Text = "";
            tb_CadNome.Text = "";
            tb_CadEmail.Text = "";
            cmb_CadGenero.SelectedIndex = -1;
            dtp_CadNascimento.Value = DateTime.Today;
        }
    }
}
