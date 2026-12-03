namespace IFFood
{
    partial class FrmAcesso
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuAcesso = new MenuStrip();
            mi_Sistema = new ToolStripMenuItem();
            mi_Entrar = new ToolStripMenuItem();
            mi_CriarConta = new ToolStripMenuItem();
            sep_Sistema = new ToolStripSeparator();
            mi_Sair = new ToolStripMenuItem();
            mi_Ajuda = new ToolStripMenuItem();
            mi_Sobre = new ToolStripMenuItem();
            pb_Logo = new PictureBox();
            gb_Login = new GroupBox();
            btn_NaoTenhoConta = new Button();
            btn_Entrar = new Button();
            cb_MostrarSenha = new CheckBox();
            tb_LoginSenha = new TextBox();
            lbl_LoginSenha = new Label();
            tb_LoginUsuario = new TextBox();
            lbl_LoginUsuario = new Label();
            gb_Cadastro = new GroupBox();
            btn_JaTenhoConta = new Button();
            btn_ConfirmarCadastro = new Button();
            cmb_CadGenero = new ComboBox();
            lbl_CadGenero = new Label();
            dtp_CadNascimento = new DateTimePicker();
            lbl_CadNascimento = new Label();
            tb_CadEmail = new TextBox();
            lbl_CadEmail = new Label();
            tb_CadNome = new TextBox();
            lbl_CadNome = new Label();
            tb_CadConfirma = new TextBox();
            lbl_CadConfirma = new Label();
            tb_CadSenha = new TextBox();
            lbl_CadSenha = new Label();
            tb_CadUsuario = new TextBox();
            lbl_CadUsuario = new Label();
            menuAcesso.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pb_Logo).BeginInit();
            gb_Login.SuspendLayout();
            gb_Cadastro.SuspendLayout();
            SuspendLayout();
            //
            // menuAcesso
            //
            menuAcesso.Items.AddRange(new ToolStripItem[] { mi_Sistema, mi_Ajuda });
            menuAcesso.Location = new Point(0, 0);
            menuAcesso.Name = "menuAcesso";
            menuAcesso.Size = new Size(420, 24);
            menuAcesso.TabIndex = 0;
            //
            // mi_Sistema
            //
            mi_Sistema.DropDownItems.AddRange(new ToolStripItem[] { mi_Entrar, mi_CriarConta, sep_Sistema, mi_Sair });
            mi_Sistema.Name = "mi_Sistema";
            mi_Sistema.Size = new Size(60, 20);
            mi_Sistema.Text = "Sistema";
            //
            // mi_Entrar
            //
            mi_Entrar.Name = "mi_Entrar";
            mi_Entrar.Size = new Size(180, 22);
            mi_Entrar.Text = "Entrar";
            mi_Entrar.Click += mi_Entrar_Click;
            //
            // mi_CriarConta
            //
            mi_CriarConta.Name = "mi_CriarConta";
            mi_CriarConta.Size = new Size(180, 22);
            mi_CriarConta.Text = "Criar conta";
            mi_CriarConta.Click += mi_CriarConta_Click;
            //
            // sep_Sistema
            //
            sep_Sistema.Name = "sep_Sistema";
            sep_Sistema.Size = new Size(177, 6);
            //
            // mi_Sair
            //
            mi_Sair.Name = "mi_Sair";
            mi_Sair.Size = new Size(180, 22);
            mi_Sair.Text = "Sair";
            mi_Sair.Click += mi_Sair_Click;
            //
            // mi_Ajuda
            //
            mi_Ajuda.DropDownItems.AddRange(new ToolStripItem[] { mi_Sobre });
            mi_Ajuda.Name = "mi_Ajuda";
            mi_Ajuda.Size = new Size(50, 20);
            mi_Ajuda.Text = "Ajuda";
            //
            // mi_Sobre
            //
            mi_Sobre.Name = "mi_Sobre";
            mi_Sobre.Size = new Size(180, 22);
            mi_Sobre.Text = "Sobre";
            mi_Sobre.Click += mi_Sobre_Click;
            //
            // pb_Logo
            //
            pb_Logo.Image = Properties.Resources.Logo;
            pb_Logo.Location = new Point(135, 32);
            pb_Logo.Name = "pb_Logo";
            pb_Logo.Size = new Size(150, 95);
            pb_Logo.SizeMode = PictureBoxSizeMode.Zoom;
            pb_Logo.TabIndex = 1;
            pb_Logo.TabStop = false;
            //
            // gb_Login
            //
            gb_Login.Controls.Add(btn_NaoTenhoConta);
            gb_Login.Controls.Add(btn_Entrar);
            gb_Login.Controls.Add(cb_MostrarSenha);
            gb_Login.Controls.Add(tb_LoginSenha);
            gb_Login.Controls.Add(lbl_LoginSenha);
            gb_Login.Controls.Add(tb_LoginUsuario);
            gb_Login.Controls.Add(lbl_LoginUsuario);
            gb_Login.Location = new Point(30, 135);
            gb_Login.Name = "gb_Login";
            gb_Login.Size = new Size(360, 250);
            gb_Login.TabIndex = 2;
            gb_Login.TabStop = false;
            gb_Login.Text = "Entrar";
            //
            // lbl_LoginUsuario
            //
            lbl_LoginUsuario.AutoSize = true;
            lbl_LoginUsuario.Location = new Point(20, 30);
            lbl_LoginUsuario.Name = "lbl_LoginUsuario";
            lbl_LoginUsuario.Size = new Size(50, 15);
            lbl_LoginUsuario.Text = "Usuário:";
            //
            // tb_LoginUsuario
            //
            tb_LoginUsuario.Location = new Point(20, 50);
            tb_LoginUsuario.MaxLength = 20;
            tb_LoginUsuario.Name = "tb_LoginUsuario";
            tb_LoginUsuario.Size = new Size(320, 23);
            tb_LoginUsuario.TabIndex = 0;
            //
            // lbl_LoginSenha
            //
            lbl_LoginSenha.AutoSize = true;
            lbl_LoginSenha.Location = new Point(20, 85);
            lbl_LoginSenha.Name = "lbl_LoginSenha";
            lbl_LoginSenha.Size = new Size(42, 15);
            lbl_LoginSenha.Text = "Senha:";
            //
            // tb_LoginSenha
            //
            tb_LoginSenha.Location = new Point(20, 105);
            tb_LoginSenha.MaxLength = 12;
            tb_LoginSenha.Name = "tb_LoginSenha";
            tb_LoginSenha.PasswordChar = '●';
            tb_LoginSenha.Size = new Size(320, 23);
            tb_LoginSenha.TabIndex = 1;
            //
            // cb_MostrarSenha
            //
            cb_MostrarSenha.AutoSize = true;
            cb_MostrarSenha.Location = new Point(20, 135);
            cb_MostrarSenha.Name = "cb_MostrarSenha";
            cb_MostrarSenha.Size = new Size(101, 19);
            cb_MostrarSenha.TabIndex = 2;
            cb_MostrarSenha.Text = "Mostrar senha";
            cb_MostrarSenha.CheckedChanged += cb_MostrarSenha_CheckedChanged;
            //
            // btn_Entrar
            //
            btn_Entrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_Entrar.Location = new Point(20, 165);
            btn_Entrar.Name = "btn_Entrar";
            btn_Entrar.Size = new Size(320, 32);
            btn_Entrar.TabIndex = 3;
            btn_Entrar.Text = "Entrar";
            btn_Entrar.Click += btn_Entrar_Click;
            //
            // btn_NaoTenhoConta
            //
            btn_NaoTenhoConta.Location = new Point(20, 205);
            btn_NaoTenhoConta.Name = "btn_NaoTenhoConta";
            btn_NaoTenhoConta.Size = new Size(320, 28);
            btn_NaoTenhoConta.TabIndex = 4;
            btn_NaoTenhoConta.Text = "Não tenho conta - Cadastrar";
            btn_NaoTenhoConta.Click += btn_NaoTenhoConta_Click;
            //
            // gb_Cadastro
            //
            gb_Cadastro.Controls.Add(btn_JaTenhoConta);
            gb_Cadastro.Controls.Add(btn_ConfirmarCadastro);
            gb_Cadastro.Controls.Add(cmb_CadGenero);
            gb_Cadastro.Controls.Add(lbl_CadGenero);
            gb_Cadastro.Controls.Add(dtp_CadNascimento);
            gb_Cadastro.Controls.Add(lbl_CadNascimento);
            gb_Cadastro.Controls.Add(tb_CadEmail);
            gb_Cadastro.Controls.Add(lbl_CadEmail);
            gb_Cadastro.Controls.Add(tb_CadNome);
            gb_Cadastro.Controls.Add(lbl_CadNome);
            gb_Cadastro.Controls.Add(tb_CadConfirma);
            gb_Cadastro.Controls.Add(lbl_CadConfirma);
            gb_Cadastro.Controls.Add(tb_CadSenha);
            gb_Cadastro.Controls.Add(lbl_CadSenha);
            gb_Cadastro.Controls.Add(tb_CadUsuario);
            gb_Cadastro.Controls.Add(lbl_CadUsuario);
            gb_Cadastro.Location = new Point(30, 135);
            gb_Cadastro.Name = "gb_Cadastro";
            gb_Cadastro.Size = new Size(360, 365);
            gb_Cadastro.TabIndex = 3;
            gb_Cadastro.TabStop = false;
            gb_Cadastro.Text = "Criar conta";
            gb_Cadastro.Visible = false;
            //
            // lbl_CadUsuario
            //
            lbl_CadUsuario.AutoSize = true;
            lbl_CadUsuario.Location = new Point(20, 25);
            lbl_CadUsuario.Name = "lbl_CadUsuario";
            lbl_CadUsuario.Size = new Size(124, 15);
            lbl_CadUsuario.Text = "Usuário (5 a 20 letras):";
            //
            // tb_CadUsuario
            //
            tb_CadUsuario.Location = new Point(20, 43);
            tb_CadUsuario.MaxLength = 20;
            tb_CadUsuario.Name = "tb_CadUsuario";
            tb_CadUsuario.Size = new Size(320, 23);
            tb_CadUsuario.TabIndex = 0;
            //
            // lbl_CadSenha
            //
            lbl_CadSenha.AutoSize = true;
            lbl_CadSenha.Location = new Point(20, 73);
            lbl_CadSenha.Name = "lbl_CadSenha";
            lbl_CadSenha.Size = new Size(104, 15);
            lbl_CadSenha.Text = "Senha (5 a 12):";
            //
            // tb_CadSenha
            //
            tb_CadSenha.Location = new Point(20, 91);
            tb_CadSenha.MaxLength = 12;
            tb_CadSenha.Name = "tb_CadSenha";
            tb_CadSenha.PasswordChar = '●';
            tb_CadSenha.Size = new Size(150, 23);
            tb_CadSenha.TabIndex = 1;
            //
            // lbl_CadConfirma
            //
            lbl_CadConfirma.AutoSize = true;
            lbl_CadConfirma.Location = new Point(190, 73);
            lbl_CadConfirma.Name = "lbl_CadConfirma";
            lbl_CadConfirma.Size = new Size(98, 15);
            lbl_CadConfirma.Text = "Confirmar senha:";
            //
            // tb_CadConfirma
            //
            tb_CadConfirma.Location = new Point(190, 91);
            tb_CadConfirma.MaxLength = 12;
            tb_CadConfirma.Name = "tb_CadConfirma";
            tb_CadConfirma.PasswordChar = '●';
            tb_CadConfirma.Size = new Size(150, 23);
            tb_CadConfirma.TabIndex = 2;
            //
            // lbl_CadNome
            //
            lbl_CadNome.AutoSize = true;
            lbl_CadNome.Location = new Point(20, 121);
            lbl_CadNome.Name = "lbl_CadNome";
            lbl_CadNome.Size = new Size(100, 15);
            lbl_CadNome.Text = "Nome completo:";
            //
            // tb_CadNome
            //
            tb_CadNome.Location = new Point(20, 139);
            tb_CadNome.MaxLength = 50;
            tb_CadNome.Name = "tb_CadNome";
            tb_CadNome.Size = new Size(320, 23);
            tb_CadNome.TabIndex = 3;
            //
            // lbl_CadEmail
            //
            lbl_CadEmail.AutoSize = true;
            lbl_CadEmail.Location = new Point(20, 169);
            lbl_CadEmail.Name = "lbl_CadEmail";
            lbl_CadEmail.Size = new Size(44, 15);
            lbl_CadEmail.Text = "E-mail:";
            //
            // tb_CadEmail
            //
            tb_CadEmail.Location = new Point(20, 187);
            tb_CadEmail.MaxLength = 50;
            tb_CadEmail.Name = "tb_CadEmail";
            tb_CadEmail.Size = new Size(320, 23);
            tb_CadEmail.TabIndex = 4;
            //
            // lbl_CadNascimento
            //
            lbl_CadNascimento.AutoSize = true;
            lbl_CadNascimento.Location = new Point(20, 217);
            lbl_CadNascimento.Name = "lbl_CadNascimento";
            lbl_CadNascimento.Size = new Size(117, 15);
            lbl_CadNascimento.Text = "Data de nascimento:";
            //
            // dtp_CadNascimento
            //
            dtp_CadNascimento.Format = DateTimePickerFormat.Short;
            dtp_CadNascimento.Location = new Point(20, 235);
            dtp_CadNascimento.Name = "dtp_CadNascimento";
            dtp_CadNascimento.Size = new Size(150, 23);
            dtp_CadNascimento.TabIndex = 5;
            //
            // lbl_CadGenero
            //
            lbl_CadGenero.AutoSize = true;
            lbl_CadGenero.Location = new Point(190, 217);
            lbl_CadGenero.Name = "lbl_CadGenero";
            lbl_CadGenero.Size = new Size(109, 15);
            lbl_CadGenero.Text = "Gênero (opcional):";
            //
            // cmb_CadGenero
            //
            cmb_CadGenero.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_CadGenero.Items.AddRange(new object[] { "Masculino", "Feminino", "Outro", "Prefiro não dizer" });
            cmb_CadGenero.Location = new Point(190, 235);
            cmb_CadGenero.Name = "cmb_CadGenero";
            cmb_CadGenero.Size = new Size(150, 23);
            cmb_CadGenero.TabIndex = 6;
            //
            // btn_ConfirmarCadastro
            //
            btn_ConfirmarCadastro.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_ConfirmarCadastro.Location = new Point(20, 280);
            btn_ConfirmarCadastro.Name = "btn_ConfirmarCadastro";
            btn_ConfirmarCadastro.Size = new Size(320, 32);
            btn_ConfirmarCadastro.TabIndex = 7;
            btn_ConfirmarCadastro.Text = "Cadastrar";
            btn_ConfirmarCadastro.Click += btn_ConfirmarCadastro_Click;
            //
            // btn_JaTenhoConta
            //
            btn_JaTenhoConta.Location = new Point(20, 320);
            btn_JaTenhoConta.Name = "btn_JaTenhoConta";
            btn_JaTenhoConta.Size = new Size(320, 28);
            btn_JaTenhoConta.TabIndex = 8;
            btn_JaTenhoConta.Text = "Já tenho conta - Voltar ao login";
            btn_JaTenhoConta.Click += btn_JaTenhoConta_Click;
            //
            // FrmAcesso
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(420, 515);
            Controls.Add(gb_Cadastro);
            Controls.Add(gb_Login);
            Controls.Add(pb_Logo);
            Controls.Add(menuAcesso);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuAcesso;
            MaximizeBox = false;
            Name = "FrmAcesso";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IF Food - Acesso";
            Load += FrmAcesso_Load;
            menuAcesso.ResumeLayout(false);
            menuAcesso.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pb_Logo).EndInit();
            gb_Login.ResumeLayout(false);
            gb_Login.PerformLayout();
            gb_Cadastro.ResumeLayout(false);
            gb_Cadastro.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuAcesso;
        private ToolStripMenuItem mi_Sistema;
        private ToolStripMenuItem mi_Entrar;
        private ToolStripMenuItem mi_CriarConta;
        private ToolStripSeparator sep_Sistema;
        private ToolStripMenuItem mi_Sair;
        private ToolStripMenuItem mi_Ajuda;
        private ToolStripMenuItem mi_Sobre;
        private PictureBox pb_Logo;
        private GroupBox gb_Login;
        private Label lbl_LoginUsuario;
        private TextBox tb_LoginUsuario;
        private Label lbl_LoginSenha;
        private TextBox tb_LoginSenha;
        private CheckBox cb_MostrarSenha;
        private Button btn_Entrar;
        private Button btn_NaoTenhoConta;
        private GroupBox gb_Cadastro;
        private Label lbl_CadUsuario;
        private TextBox tb_CadUsuario;
        private Label lbl_CadSenha;
        private TextBox tb_CadSenha;
        private Label lbl_CadConfirma;
        private TextBox tb_CadConfirma;
        private Label lbl_CadNome;
        private TextBox tb_CadNome;
        private Label lbl_CadEmail;
        private TextBox tb_CadEmail;
        private Label lbl_CadNascimento;
        private DateTimePicker dtp_CadNascimento;
        private Label lbl_CadGenero;
        private ComboBox cmb_CadGenero;
        private Button btn_ConfirmarCadastro;
        private Button btn_JaTenhoConta;
    }
}
