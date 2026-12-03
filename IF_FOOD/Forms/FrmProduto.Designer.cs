namespace IFFood
{
    partial class FrmProduto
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
            lbl_Nome = new Label();
            tb_Nome = new TextBox();
            lbl_Categoria = new Label();
            cmb_Categoria = new ComboBox();
            lbl_Preco = new Label();
            nud_Preco = new NumericUpDown();
            lbl_Descricao = new Label();
            tb_Descricao = new TextBox();
            lbl_AvisoPreco = new Label();
            btn_Salvar = new Button();
            btn_Cancelar = new Button();
            lbl_Foto = new Label();
            pb_Foto = new PictureBox();
            btn_EscolherFoto = new Button();
            btn_RemoverFoto = new Button();
            ((System.ComponentModel.ISupportInitialize)nud_Preco).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pb_Foto).BeginInit();
            SuspendLayout();
            //
            // lbl_Nome
            //
            lbl_Nome.AutoSize = true;
            lbl_Nome.Location = new Point(25, 15);
            lbl_Nome.Name = "lbl_Nome";
            lbl_Nome.Size = new Size(110, 15);
            lbl_Nome.Text = "Nome (até 30 letras):";
            //
            // tb_Nome
            //
            tb_Nome.Location = new Point(25, 33);
            tb_Nome.MaxLength = 30;
            tb_Nome.Name = "tb_Nome";
            tb_Nome.Size = new Size(320, 23);
            tb_Nome.TabIndex = 0;
            //
            // lbl_Categoria
            //
            lbl_Categoria.AutoSize = true;
            lbl_Categoria.Location = new Point(25, 65);
            lbl_Categoria.Name = "lbl_Categoria";
            lbl_Categoria.Size = new Size(61, 15);
            lbl_Categoria.Text = "Categoria:";
            //
            // cmb_Categoria
            //
            cmb_Categoria.Items.AddRange(new object[] { "Lanche", "Bebida", "Porção", "Sobremesa", "Salgado", "Outros" });
            cmb_Categoria.Location = new Point(25, 83);
            cmb_Categoria.MaxLength = 30;
            cmb_Categoria.Name = "cmb_Categoria";
            cmb_Categoria.Size = new Size(150, 23);
            cmb_Categoria.TabIndex = 1;
            //
            // lbl_Preco
            //
            lbl_Preco.AutoSize = true;
            lbl_Preco.Location = new Point(195, 65);
            lbl_Preco.Name = "lbl_Preco";
            lbl_Preco.Size = new Size(63, 15);
            lbl_Preco.Text = "Preço (R$):";
            //
            // nud_Preco
            //
            nud_Preco.DecimalPlaces = 2;
            nud_Preco.Increment = new decimal(new int[] { 50, 0, 0, 131072 });
            nud_Preco.Location = new Point(195, 83);
            nud_Preco.Maximum = new decimal(new int[] { 9999, 0, 0, 131072 });
            nud_Preco.Name = "nud_Preco";
            nud_Preco.Size = new Size(150, 23);
            nud_Preco.TabIndex = 2;
            //
            // lbl_Descricao
            //
            lbl_Descricao.AutoSize = true;
            lbl_Descricao.Location = new Point(25, 115);
            lbl_Descricao.Name = "lbl_Descricao";
            lbl_Descricao.Size = new Size(190, 15);
            lbl_Descricao.Text = "Descrição (opcional, até 50 letras):";
            //
            // tb_Descricao
            //
            tb_Descricao.Location = new Point(25, 133);
            tb_Descricao.MaxLength = 50;
            tb_Descricao.Name = "tb_Descricao";
            tb_Descricao.Size = new Size(320, 23);
            tb_Descricao.TabIndex = 3;
            //
            // lbl_AvisoPreco
            //
            lbl_AvisoPreco.AutoSize = true;
            lbl_AvisoPreco.ForeColor = Color.DimGray;
            lbl_AvisoPreco.Location = new Point(25, 163);
            lbl_AvisoPreco.Name = "lbl_AvisoPreco";
            lbl_AvisoPreco.Size = new Size(270, 15);
            lbl_AvisoPreco.Text = "* Preço máximo R$ 99,99 (limite da tabela G8_Produto)";
            //
            // btn_Salvar
            //
            btn_Salvar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_Salvar.Location = new Point(25, 190);
            btn_Salvar.Name = "btn_Salvar";
            btn_Salvar.Size = new Size(150, 32);
            btn_Salvar.TabIndex = 4;
            btn_Salvar.Text = "Salvar";
            btn_Salvar.Click += btn_Salvar_Click;
            //
            // btn_Cancelar
            //
            btn_Cancelar.Location = new Point(195, 190);
            btn_Cancelar.Name = "btn_Cancelar";
            btn_Cancelar.Size = new Size(150, 32);
            btn_Cancelar.TabIndex = 5;
            btn_Cancelar.Text = "Cancelar";
            btn_Cancelar.Click += btn_Cancelar_Click;
            //
            // lbl_Foto
            //
            lbl_Foto.AutoSize = true;
            lbl_Foto.Location = new Point(375, 15);
            lbl_Foto.Name = "lbl_Foto";
            lbl_Foto.Size = new Size(90, 15);
            lbl_Foto.Text = "Foto (opcional):";
            //
            // pb_Foto
            //
            pb_Foto.BackColor = Color.White;
            pb_Foto.BorderStyle = BorderStyle.FixedSingle;
            pb_Foto.Location = new Point(375, 33);
            pb_Foto.Name = "pb_Foto";
            pb_Foto.Size = new Size(150, 120);
            pb_Foto.SizeMode = PictureBoxSizeMode.Zoom;
            pb_Foto.TabStop = false;
            //
            // btn_EscolherFoto
            //
            btn_EscolherFoto.Location = new Point(375, 160);
            btn_EscolherFoto.Name = "btn_EscolherFoto";
            btn_EscolherFoto.Size = new Size(150, 26);
            btn_EscolherFoto.TabIndex = 6;
            btn_EscolherFoto.Text = "Escolher foto...";
            btn_EscolherFoto.Click += btn_EscolherFoto_Click;
            //
            // btn_RemoverFoto
            //
            btn_RemoverFoto.Location = new Point(375, 192);
            btn_RemoverFoto.Name = "btn_RemoverFoto";
            btn_RemoverFoto.Size = new Size(150, 26);
            btn_RemoverFoto.TabIndex = 7;
            btn_RemoverFoto.Text = "Remover foto";
            btn_RemoverFoto.Click += btn_RemoverFoto_Click;
            //
            // FrmProduto
            //
            AcceptButton = btn_Salvar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btn_Cancelar;
            ClientSize = new Size(550, 240);
            Controls.Add(btn_RemoverFoto);
            Controls.Add(btn_EscolherFoto);
            Controls.Add(pb_Foto);
            Controls.Add(lbl_Foto);
            Controls.Add(btn_Cancelar);
            Controls.Add(btn_Salvar);
            Controls.Add(lbl_AvisoPreco);
            Controls.Add(tb_Descricao);
            Controls.Add(lbl_Descricao);
            Controls.Add(nud_Preco);
            Controls.Add(lbl_Preco);
            Controls.Add(cmb_Categoria);
            Controls.Add(lbl_Categoria);
            Controls.Add(tb_Nome);
            Controls.Add(lbl_Nome);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmProduto";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Produto";
            Load += FrmProduto_Load;
            ((System.ComponentModel.ISupportInitialize)nud_Preco).EndInit();
            ((System.ComponentModel.ISupportInitialize)pb_Foto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_Nome;
        private TextBox tb_Nome;
        private Label lbl_Categoria;
        private ComboBox cmb_Categoria;
        private Label lbl_Preco;
        private NumericUpDown nud_Preco;
        private Label lbl_Descricao;
        private TextBox tb_Descricao;
        private Label lbl_AvisoPreco;
        private Button btn_Salvar;
        private Button btn_Cancelar;
        private Label lbl_Foto;
        private PictureBox pb_Foto;
        private Button btn_EscolherFoto;
        private Button btn_RemoverFoto;
    }
}
