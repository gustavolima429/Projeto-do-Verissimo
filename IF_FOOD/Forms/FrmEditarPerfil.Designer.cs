namespace IFFood
{
    partial class FrmEditarPerfil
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
            pb_Foto = new PictureBox();
            btn_EscolherFoto = new Button();
            btn_RemoverFoto = new Button();
            lbl_Usuario = new Label();
            lbl_Nome = new Label();
            tb_Nome = new TextBox();
            btn_Salvar = new Button();
            btn_Cancelar = new Button();
            ofd_Foto = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)pb_Foto).BeginInit();
            SuspendLayout();
            //
            // pb_Foto
            //
            pb_Foto.BorderStyle = BorderStyle.FixedSingle;
            pb_Foto.Location = new Point(115, 15);
            pb_Foto.Name = "pb_Foto";
            pb_Foto.Size = new Size(130, 130);
            pb_Foto.SizeMode = PictureBoxSizeMode.Zoom;
            pb_Foto.TabStop = false;
            //
            // btn_EscolherFoto
            //
            btn_EscolherFoto.Location = new Point(30, 155);
            btn_EscolherFoto.Name = "btn_EscolherFoto";
            btn_EscolherFoto.Size = new Size(145, 28);
            btn_EscolherFoto.TabIndex = 0;
            btn_EscolherFoto.Text = "Escolher foto...";
            btn_EscolherFoto.Click += btn_EscolherFoto_Click;
            //
            // btn_RemoverFoto
            //
            btn_RemoverFoto.Location = new Point(185, 155);
            btn_RemoverFoto.Name = "btn_RemoverFoto";
            btn_RemoverFoto.Size = new Size(145, 28);
            btn_RemoverFoto.TabIndex = 1;
            btn_RemoverFoto.Text = "Remover foto";
            btn_RemoverFoto.Click += btn_RemoverFoto_Click;
            //
            // lbl_Usuario
            //
            lbl_Usuario.ForeColor = Color.DimGray;
            lbl_Usuario.Location = new Point(30, 195);
            lbl_Usuario.Name = "lbl_Usuario";
            lbl_Usuario.Size = new Size(300, 20);
            lbl_Usuario.Text = "Usuário:";
            //
            // lbl_Nome
            //
            lbl_Nome.AutoSize = true;
            lbl_Nome.Location = new Point(30, 220);
            lbl_Nome.Name = "lbl_Nome";
            lbl_Nome.Size = new Size(43, 15);
            lbl_Nome.Text = "Nome:";
            //
            // tb_Nome
            //
            tb_Nome.Location = new Point(30, 238);
            tb_Nome.MaxLength = 50;
            tb_Nome.Name = "tb_Nome";
            tb_Nome.Size = new Size(300, 23);
            tb_Nome.TabIndex = 2;
            //
            // btn_Salvar
            //
            btn_Salvar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_Salvar.Location = new Point(30, 280);
            btn_Salvar.Name = "btn_Salvar";
            btn_Salvar.Size = new Size(145, 32);
            btn_Salvar.TabIndex = 3;
            btn_Salvar.Text = "Salvar";
            btn_Salvar.Click += btn_Salvar_Click;
            //
            // btn_Cancelar
            //
            btn_Cancelar.Location = new Point(185, 280);
            btn_Cancelar.Name = "btn_Cancelar";
            btn_Cancelar.Size = new Size(145, 32);
            btn_Cancelar.TabIndex = 4;
            btn_Cancelar.Text = "Cancelar";
            btn_Cancelar.Click += btn_Cancelar_Click;
            //
            // FrmEditarPerfil
            //
            AcceptButton = btn_Salvar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btn_Cancelar;
            ClientSize = new Size(360, 330);
            Controls.Add(btn_Cancelar);
            Controls.Add(btn_Salvar);
            Controls.Add(tb_Nome);
            Controls.Add(lbl_Nome);
            Controls.Add(lbl_Usuario);
            Controls.Add(btn_RemoverFoto);
            Controls.Add(btn_EscolherFoto);
            Controls.Add(pb_Foto);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmEditarPerfil";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Editar Perfil";
            Load += FrmEditarPerfil_Load;
            ((System.ComponentModel.ISupportInitialize)pb_Foto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pb_Foto;
        private Button btn_EscolherFoto;
        private Button btn_RemoverFoto;
        private Label lbl_Usuario;
        private Label lbl_Nome;
        private TextBox tb_Nome;
        private Button btn_Salvar;
        private Button btn_Cancelar;
        private OpenFileDialog ofd_Foto;
    }
}
