namespace IFFood
{
    partial class FrmUsuario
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
            lbl_Usuario = new Label();
            tb_Usuario = new TextBox();
            lbl_Senha = new Label();
            tb_Senha = new TextBox();
            lbl_Confirma = new Label();
            tb_Confirma = new TextBox();
            lbl_Nome = new Label();
            tb_Nome = new TextBox();
            lbl_Email = new Label();
            tb_Email = new TextBox();
            lbl_Nascimento = new Label();
            dtp_Nascimento = new DateTimePicker();
            lbl_Genero = new Label();
            cmb_Genero = new ComboBox();
            lbl_Tipo = new Label();
            cmb_Tipo = new ComboBox();
            lbl_DicaSenha = new Label();
            btn_Salvar = new Button();
            btn_Cancelar = new Button();
            SuspendLayout();
            //
            // lbl_Usuario
            //
            lbl_Usuario.AutoSize = true;
            lbl_Usuario.Location = new Point(20, 15);
            lbl_Usuario.Name = "lbl_Usuario";
            lbl_Usuario.Size = new Size(124, 15);
            lbl_Usuario.Text = "Usuário (5 a 20 letras):";
            //
            // tb_Usuario
            //
            tb_Usuario.Location = new Point(20, 33);
            tb_Usuario.MaxLength = 20;
            tb_Usuario.Name = "tb_Usuario";
            tb_Usuario.Size = new Size(340, 23);
            tb_Usuario.TabIndex = 0;
            //
            // lbl_Senha
            //
            lbl_Senha.AutoSize = true;
            lbl_Senha.Location = new Point(20, 63);
            lbl_Senha.Name = "lbl_Senha";
            lbl_Senha.Size = new Size(90, 15);
            lbl_Senha.Text = "Senha (5 a 12):";
            //
            // tb_Senha
            //
            tb_Senha.Location = new Point(20, 81);
            tb_Senha.MaxLength = 12;
            tb_Senha.Name = "tb_Senha";
            tb_Senha.PasswordChar = '●';
            tb_Senha.Size = new Size(165, 23);
            tb_Senha.TabIndex = 1;
            //
            // lbl_Confirma
            //
            lbl_Confirma.AutoSize = true;
            lbl_Confirma.Location = new Point(195, 63);
            lbl_Confirma.Name = "lbl_Confirma";
            lbl_Confirma.Size = new Size(98, 15);
            lbl_Confirma.Text = "Confirmar senha:";
            //
            // tb_Confirma
            //
            tb_Confirma.Location = new Point(195, 81);
            tb_Confirma.MaxLength = 12;
            tb_Confirma.Name = "tb_Confirma";
            tb_Confirma.PasswordChar = '●';
            tb_Confirma.Size = new Size(165, 23);
            tb_Confirma.TabIndex = 2;
            //
            // lbl_Nome
            //
            lbl_Nome.AutoSize = true;
            lbl_Nome.Location = new Point(20, 111);
            lbl_Nome.Name = "lbl_Nome";
            lbl_Nome.Size = new Size(100, 15);
            lbl_Nome.Text = "Nome completo:";
            //
            // tb_Nome
            //
            tb_Nome.Location = new Point(20, 129);
            tb_Nome.MaxLength = 50;
            tb_Nome.Name = "tb_Nome";
            tb_Nome.Size = new Size(340, 23);
            tb_Nome.TabIndex = 3;
            //
            // lbl_Email
            //
            lbl_Email.AutoSize = true;
            lbl_Email.Location = new Point(20, 159);
            lbl_Email.Name = "lbl_Email";
            lbl_Email.Size = new Size(44, 15);
            lbl_Email.Text = "E-mail:";
            //
            // tb_Email
            //
            tb_Email.Location = new Point(20, 177);
            tb_Email.MaxLength = 50;
            tb_Email.Name = "tb_Email";
            tb_Email.Size = new Size(340, 23);
            tb_Email.TabIndex = 4;
            //
            // lbl_Nascimento
            //
            lbl_Nascimento.AutoSize = true;
            lbl_Nascimento.Location = new Point(20, 207);
            lbl_Nascimento.Name = "lbl_Nascimento";
            lbl_Nascimento.Size = new Size(117, 15);
            lbl_Nascimento.Text = "Data de nascimento:";
            //
            // dtp_Nascimento
            //
            dtp_Nascimento.Format = DateTimePickerFormat.Short;
            dtp_Nascimento.Location = new Point(20, 225);
            dtp_Nascimento.Name = "dtp_Nascimento";
            dtp_Nascimento.Size = new Size(165, 23);
            dtp_Nascimento.TabIndex = 5;
            //
            // lbl_Genero
            //
            lbl_Genero.AutoSize = true;
            lbl_Genero.Location = new Point(195, 207);
            lbl_Genero.Name = "lbl_Genero";
            lbl_Genero.Size = new Size(109, 15);
            lbl_Genero.Text = "Gênero (opcional):";
            //
            // cmb_Genero
            //
            cmb_Genero.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_Genero.Items.AddRange(new object[] { "Masculino", "Feminino", "Outro", "Prefiro não dizer" });
            cmb_Genero.Location = new Point(195, 225);
            cmb_Genero.Name = "cmb_Genero";
            cmb_Genero.Size = new Size(165, 23);
            cmb_Genero.TabIndex = 6;
            //
            // lbl_Tipo
            //
            lbl_Tipo.AutoSize = true;
            lbl_Tipo.Location = new Point(20, 255);
            lbl_Tipo.Name = "lbl_Tipo";
            lbl_Tipo.Size = new Size(34, 15);
            lbl_Tipo.Text = "Tipo:";
            //
            // cmb_Tipo
            //
            cmb_Tipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_Tipo.Items.AddRange(new object[] { "Cliente", "Administrador" });
            cmb_Tipo.Location = new Point(20, 273);
            cmb_Tipo.Name = "cmb_Tipo";
            cmb_Tipo.Size = new Size(165, 23);
            cmb_Tipo.TabIndex = 7;
            //
            // lbl_DicaSenha
            //
            lbl_DicaSenha.AutoSize = true;
            lbl_DicaSenha.ForeColor = Color.DimGray;
            lbl_DicaSenha.Location = new Point(20, 305);
            lbl_DicaSenha.Name = "lbl_DicaSenha";
            lbl_DicaSenha.Size = new Size(260, 15);
            lbl_DicaSenha.Text = "* Deixe a senha em branco para manter a atual.";
            lbl_DicaSenha.Visible = false;
            //
            // btn_Salvar
            //
            btn_Salvar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_Salvar.Location = new Point(20, 328);
            btn_Salvar.Name = "btn_Salvar";
            btn_Salvar.Size = new Size(165, 32);
            btn_Salvar.TabIndex = 8;
            btn_Salvar.Text = "Salvar";
            btn_Salvar.Click += btn_Salvar_Click;
            //
            // btn_Cancelar
            //
            btn_Cancelar.Location = new Point(195, 328);
            btn_Cancelar.Name = "btn_Cancelar";
            btn_Cancelar.Size = new Size(165, 32);
            btn_Cancelar.TabIndex = 9;
            btn_Cancelar.Text = "Cancelar";
            btn_Cancelar.Click += btn_Cancelar_Click;
            //
            // FrmUsuario
            //
            AcceptButton = btn_Salvar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btn_Cancelar;
            ClientSize = new Size(380, 378);
            Controls.Add(btn_Cancelar);
            Controls.Add(btn_Salvar);
            Controls.Add(lbl_DicaSenha);
            Controls.Add(cmb_Tipo);
            Controls.Add(lbl_Tipo);
            Controls.Add(cmb_Genero);
            Controls.Add(lbl_Genero);
            Controls.Add(dtp_Nascimento);
            Controls.Add(lbl_Nascimento);
            Controls.Add(tb_Email);
            Controls.Add(lbl_Email);
            Controls.Add(tb_Nome);
            Controls.Add(lbl_Nome);
            Controls.Add(tb_Confirma);
            Controls.Add(lbl_Confirma);
            Controls.Add(tb_Senha);
            Controls.Add(lbl_Senha);
            Controls.Add(tb_Usuario);
            Controls.Add(lbl_Usuario);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmUsuario";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Usuário";
            Load += FrmUsuario_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_Usuario;
        private TextBox tb_Usuario;
        private Label lbl_Senha;
        private TextBox tb_Senha;
        private Label lbl_Confirma;
        private TextBox tb_Confirma;
        private Label lbl_Nome;
        private TextBox tb_Nome;
        private Label lbl_Email;
        private TextBox tb_Email;
        private Label lbl_Nascimento;
        private DateTimePicker dtp_Nascimento;
        private Label lbl_Genero;
        private ComboBox cmb_Genero;
        private Label lbl_Tipo;
        private ComboBox cmb_Tipo;
        private Label lbl_DicaSenha;
        private Button btn_Salvar;
        private Button btn_Cancelar;
    }
}
