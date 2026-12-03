using IFFood.Classes;
using IFFood.Classes.BD;

namespace IFFood
{
    // =====================================================================
    // TELA DE USUÁRIO (usada pelo ADM): uma tela para CADASTRAR e EDITAR.
    //   new FrmUsuario()          -> cadastra um usuário novo
    //   new FrmUsuario(usuario)   -> edita o usuário recebido
    //
    // Diferente do cadastro da tela de login, aqui o ADM pode escolher
    // o TIPO (Cliente ou Administrador).
    // Só grava no banco quando clicar em "Salvar".
    // =====================================================================
    public partial class FrmUsuario : Form
    {
        UsuarioBD UBD = new UsuarioBD();
        Verificadores V = new Verificadores();

        // null = modo CADASTRO. Com valor = modo EDIÇÃO.
        Usuario? usuarioEditado = null;

        public FrmUsuario()
        {
            InitializeComponent();
            Tema.AplicarJanela(this);
        }

        internal FrmUsuario(Usuario u) : this()
        {
            usuarioEditado = u;
        }

        // Está editando a própria conta?
        private bool EditandoASiMesmo()
        {
            if (usuarioEditado != null && usuarioEditado.Nome_Usuario == Sessao.UsuarioLogado!.Nome_Usuario)
            {
                return true;
            }
            return false;
        }

        private void FrmUsuario_Load(object sender, EventArgs e)
        {
            dtp_Nascimento.MaxDate = DateTime.Today; // ninguém nasce no futuro :)

            if (usuarioEditado == null)
            {
                // ---- Modo CADASTRO ----
                Text = "Cadastrar Usuário";
                lbl_Senha.Text = "Senha (5 a 12):";
                lbl_DicaSenha.Visible = false;
                cmb_Tipo.SelectedIndex = 0; // Cliente
                dtp_Nascimento.Value = DateTime.Today;
            }
            else
            {
                // ---- Modo EDIÇÃO ----
                Text = "Editar Usuário";

                tb_Usuario.Text = usuarioEditado.Nome_Usuario;
                tb_Usuario.ReadOnly = true; // o login não pode mudar (é a "chave" no banco)

                lbl_Senha.Text = "Nova senha *:";
                lbl_DicaSenha.Visible = true;

                tb_Nome.Text = usuarioEditado.Nome;
                tb_Email.Text = usuarioEditado.Email;
                cmb_Genero.Text = usuarioEditado.Genero; // se não existir na lista, fica vazio

                if (usuarioEditado.EhAdm())
                {
                    cmb_Tipo.SelectedIndex = 1;
                }
                else
                {
                    cmb_Tipo.SelectedIndex = 0;
                }

                // A data está guardada como texto "dd/MM/aaaa".
                // TryParseExact tenta converter: se der certo, devolve true e
                // coloca a data em "data". Se o texto estiver em outro formato,
                // devolve false e usamos a data de hoje.
                DateTime data;
                if (DateTime.TryParseExact(usuarioEditado.Data_Nasc, "dd/MM/yyyy", null,
                                           System.Globalization.DateTimeStyles.None, out data))
                {
                    dtp_Nascimento.Value = data;
                }
                else
                {
                    dtp_Nascimento.Value = DateTime.Today;
                }

                // O ADM não pode tirar o próprio acesso de ADM
                // (senão o sistema pode ficar sem nenhum administrador).
                if (EditandoASiMesmo())
                {
                    cmb_Tipo.Enabled = false;
                }
            }
        }

        private void btn_Salvar_Click(object sender, EventArgs e)
        {
            // ---------- 1) Validações ----------
            if (!V.CamposEstaoPreenchidos(tb_Usuario, tb_Nome, tb_Email))
            {
                MessageBox.Show("Preencha usuário, nome e e-mail!", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (tb_Usuario.Text.Length < 5 || tb_Usuario.Text.Length > 20)
            {
                MessageBox.Show("O usuário precisa ter entre 5 e 20 caracteres!", "Aviso");
                return;
            }

            // A senha é obrigatória no cadastro.
            // Na edição, senha em branco = manter a senha atual.
            bool digitouSenha = tb_Senha.Text != "" || tb_Confirma.Text != "";

            if (usuarioEditado == null && !digitouSenha)
            {
                MessageBox.Show("Digite a senha!", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (digitouSenha)
            {
                if (tb_Senha.Text.Length < 5 || tb_Senha.Text.Length > 12)
                {
                    MessageBox.Show("A senha precisa ter entre 5 e 12 caracteres!", "Aviso");
                    return;
                }

                if (tb_Senha.Text != tb_Confirma.Text)
                {
                    MessageBox.Show("As senhas não coincidem!", "Aviso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // ---------- 2) Pega os valores da tela ----------
            string genero = "";
            if (cmb_Genero.SelectedIndex >= 0)
            {
                genero = cmb_Genero.Text;
            }

            int adm = cmb_Tipo.SelectedIndex; // 0 = Cliente, 1 = Administrador (mesma ordem da lista)
            string nascimento = dtp_Nascimento.Value.ToString("dd/MM/yyyy");

            try
            {
                if (usuarioEditado == null)
                {
                    // ---------- CADASTRAR ----------
                    if (UBD.ExisteUsuario(tb_Usuario.Text))
                    {
                        MessageBox.Show("Esse usuário já existe. Escolha outro!", "Aviso");
                        return;
                    }

                    Usuario novo = new Usuario(tb_Usuario.Text, tb_Senha.Text, tb_Nome.Text.Trim(),
                                               nascimento, tb_Email.Text.Trim(), adm, genero);
                    UBD.Inserir(novo);

                    MessageBox.Show("Usuário cadastrado!", "Sucesso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // ---------- EDITAR ----------
                    string senha = usuarioEditado.Senha; // mantém a antiga...
                    if (digitouSenha)
                    {
                        senha = tb_Senha.Text;           // ...a não ser que tenha digitado uma nova
                    }

                    Usuario copia = new Usuario(usuarioEditado.Nome_Usuario, senha, tb_Nome.Text.Trim(),
                                                nascimento, tb_Email.Text.Trim(), adm, genero);
                    copia.IdUsuario = usuarioEditado.IdUsuario; // o UPDATE acha a linha pelo ID
                    UBD.Atualizar(copia); // a foto não é alterada nesta tela

                    // Se o ADM editou a própria conta, atualiza a Sessao também.
                    // A foto vem da Sessao, porque a lista de usuários não carrega fotos.
                    if (EditandoASiMesmo())
                    {
                        copia.Foto = Sessao.UsuarioLogado!.Foto;
                        Sessao.Entrar(copia);
                    }

                    MessageBox.Show("Usuário atualizado!", "Sucesso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Erro no banco Oracle (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
