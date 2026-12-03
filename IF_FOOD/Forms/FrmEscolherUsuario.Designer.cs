namespace IFFood
{
    partial class FrmEscolherUsuario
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
            lbl_Instrucao = new Label();
            lb_Usuarios = new ListBox();
            lbl_Total = new Label();
            btn_Escolher = new Button();
            btn_Fechar = new Button();
            SuspendLayout();
            //
            // lbl_Instrucao
            //
            lbl_Instrucao.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbl_Instrucao.Location = new Point(0, 0);
            lbl_Instrucao.Name = "lbl_Instrucao";
            lbl_Instrucao.Size = new Size(560, 44);
            lbl_Instrucao.Text = "Selecione um usuário (ou dê dois cliques nele):";
            //
            // lb_Usuarios
            //
            lb_Usuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lb_Usuarios.Font = new Font("Consolas", 10F);
            lb_Usuarios.IntegralHeight = false;
            lb_Usuarios.Location = new Point(15, 58);
            lb_Usuarios.Name = "lb_Usuarios";
            lb_Usuarios.Size = new Size(530, 294);
            lb_Usuarios.TabIndex = 0;
            lb_Usuarios.DoubleClick += lb_Usuarios_DoubleClick;
            //
            // lbl_Total
            //
            lbl_Total.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lbl_Total.AutoSize = true;
            lbl_Total.ForeColor = Color.DimGray;
            lbl_Total.Location = new Point(15, 370);
            lbl_Total.Name = "lbl_Total";
            lbl_Total.Size = new Size(70, 15);
            lbl_Total.Text = "0 usuário(s)";
            //
            // btn_Escolher
            //
            btn_Escolher.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_Escolher.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btn_Escolher.Location = new Point(245, 362);
            btn_Escolher.Name = "btn_Escolher";
            btn_Escolher.Size = new Size(170, 32);
            btn_Escolher.TabIndex = 1;
            btn_Escolher.Text = "Editar selecionado";
            btn_Escolher.Click += btn_Escolher_Click;
            //
            // btn_Fechar
            //
            btn_Fechar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_Fechar.Location = new Point(425, 362);
            btn_Fechar.Name = "btn_Fechar";
            btn_Fechar.Size = new Size(120, 32);
            btn_Fechar.TabIndex = 2;
            btn_Fechar.Text = "Fechar";
            btn_Fechar.Click += btn_Fechar_Click;
            //
            // FrmEscolherUsuario
            //
            AcceptButton = btn_Escolher;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btn_Fechar;
            ClientSize = new Size(560, 410);
            Controls.Add(btn_Fechar);
            Controls.Add(btn_Escolher);
            Controls.Add(lbl_Total);
            Controls.Add(lb_Usuarios);
            Controls.Add(lbl_Instrucao);
            MinimizeBox = false;
            MinimumSize = new Size(500, 300);
            Name = "FrmEscolherUsuario";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Escolher Usuário";
            Load += FrmEscolherUsuario_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_Instrucao;
        private ListBox lb_Usuarios;
        private Label lbl_Total;
        private Button btn_Escolher;
        private Button btn_Fechar;
    }
}
