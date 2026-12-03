namespace IFFood
{
    partial class FrmEscolherProduto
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
            lb_Produtos = new ListBox();
            lbl_Total = new Label();
            btn_Escolher = new Button();
            btn_Fechar = new Button();
            pb_Previa = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pb_Previa).BeginInit();
            SuspendLayout();
            //
            // lbl_Instrucao
            //
            lbl_Instrucao.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbl_Instrucao.Location = new Point(0, 0);
            lbl_Instrucao.Name = "lbl_Instrucao";
            lbl_Instrucao.Size = new Size(560, 44);
            lbl_Instrucao.Text = "Selecione um produto (ou dê dois cliques nele):";
            //
            // lb_Produtos
            //
            lb_Produtos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lb_Produtos.Font = new Font("Consolas", 10F);
            lb_Produtos.IntegralHeight = false;
            lb_Produtos.Location = new Point(15, 58);
            lb_Produtos.Name = "lb_Produtos";
            lb_Produtos.Size = new Size(350, 294);
            lb_Produtos.TabIndex = 0;
            lb_Produtos.DoubleClick += lb_Produtos_DoubleClick;
            lb_Produtos.SelectedIndexChanged += lb_Produtos_SelectedIndexChanged;
            //
            // pb_Previa (foto do produto selecionado)
            //
            pb_Previa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pb_Previa.BackColor = Color.White;
            pb_Previa.BorderStyle = BorderStyle.FixedSingle;
            pb_Previa.Location = new Point(375, 58);
            pb_Previa.Name = "pb_Previa";
            pb_Previa.Size = new Size(170, 150);
            pb_Previa.SizeMode = PictureBoxSizeMode.Zoom;
            pb_Previa.TabStop = false;
            //
            // lbl_Total
            //
            lbl_Total.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lbl_Total.AutoSize = true;
            lbl_Total.ForeColor = Color.DimGray;
            lbl_Total.Location = new Point(15, 370);
            lbl_Total.Name = "lbl_Total";
            lbl_Total.Size = new Size(70, 15);
            lbl_Total.Text = "0 produto(s)";
            //
            // btn_Escolher
            //
            btn_Escolher.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_Escolher.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btn_Escolher.Location = new Point(245, 362);
            btn_Escolher.Name = "btn_Escolher";
            btn_Escolher.Size = new Size(170, 32);
            btn_Escolher.TabIndex = 1;
            btn_Escolher.Text = "Escolher";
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
            // FrmEscolherProduto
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
            Controls.Add(pb_Previa);
            Controls.Add(lb_Produtos);
            Controls.Add(lbl_Instrucao);
            MinimizeBox = false;
            MinimumSize = new Size(500, 300);
            Name = "FrmEscolherProduto";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Escolher Produto";
            Load += FrmEscolherProduto_Load;
            ((System.ComponentModel.ISupportInitialize)pb_Previa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_Instrucao;
        private ListBox lb_Produtos;
        private Label lbl_Total;
        private Button btn_Escolher;
        private Button btn_Fechar;
        private PictureBox pb_Previa;
    }
}
