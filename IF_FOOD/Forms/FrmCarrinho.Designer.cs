namespace IFFood
{
    partial class FrmCarrinho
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
            lbl_Pedido = new Label();
            lb_Itens = new ListBox();
            btn_EscolherProduto = new Button();
            gb_Item = new GroupBox();
            btn_RemoverItem = new Button();
            btn_ColocarNoCarrinho = new Button();
            lbl_ItemSubtotal = new Label();
            nud_ItemQtde = new NumericUpDown();
            lbl_ItemQtde = new Label();
            lbl_ItemCategoria = new Label();
            lbl_ItemPreco = new Label();
            lbl_ItemProduto = new Label();
            lbl_Totais = new Label();
            lbl_Aviso = new Label();
            btn_SalvarRascunho = new Button();
            btn_Confirmar = new Button();
            btn_Fechar = new Button();
            gb_Item.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nud_ItemQtde).BeginInit();
            SuspendLayout();
            //
            // lbl_Pedido
            //
            lbl_Pedido.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbl_Pedido.Location = new Point(0, 0);
            lbl_Pedido.Name = "lbl_Pedido";
            lbl_Pedido.Size = new Size(720, 44);
            lbl_Pedido.Text = "Pedido";
            //
            // lb_Itens
            //
            lb_Itens.Font = new Font("Consolas", 9.75F);
            lb_Itens.IntegralHeight = false;
            lb_Itens.Location = new Point(15, 60);
            lb_Itens.Name = "lb_Itens";
            lb_Itens.Size = new Size(420, 300);
            lb_Itens.TabIndex = 0;
            lb_Itens.SelectedIndexChanged += lb_Itens_SelectedIndexChanged;
            //
            // btn_EscolherProduto
            //
            btn_EscolherProduto.Location = new Point(15, 368);
            btn_EscolherProduto.Name = "btn_EscolherProduto";
            btn_EscolherProduto.Size = new Size(420, 30);
            btn_EscolherProduto.TabIndex = 1;
            btn_EscolherProduto.Text = "+ Escolher produto do cardápio";
            btn_EscolherProduto.Click += btn_EscolherProduto_Click;
            //
            // gb_Item
            //
            gb_Item.Controls.Add(btn_RemoverItem);
            gb_Item.Controls.Add(btn_ColocarNoCarrinho);
            gb_Item.Controls.Add(lbl_ItemSubtotal);
            gb_Item.Controls.Add(nud_ItemQtde);
            gb_Item.Controls.Add(lbl_ItemQtde);
            gb_Item.Controls.Add(lbl_ItemCategoria);
            gb_Item.Controls.Add(lbl_ItemPreco);
            gb_Item.Controls.Add(lbl_ItemProduto);
            gb_Item.Location = new Point(450, 55);
            gb_Item.Name = "gb_Item";
            gb_Item.Size = new Size(255, 285);
            gb_Item.TabIndex = 2;
            gb_Item.TabStop = false;
            gb_Item.Text = "Item";
            //
            // lbl_ItemProduto
            //
            lbl_ItemProduto.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lbl_ItemProduto.Location = new Point(12, 22);
            lbl_ItemProduto.Name = "lbl_ItemProduto";
            lbl_ItemProduto.Size = new Size(230, 40);
            lbl_ItemProduto.Text = "Nenhum produto selecionado";
            //
            // lbl_ItemPreco
            //
            lbl_ItemPreco.Location = new Point(12, 68);
            lbl_ItemPreco.Name = "lbl_ItemPreco";
            lbl_ItemPreco.Size = new Size(230, 18);
            lbl_ItemPreco.Text = "Preço unitário: -";
            //
            // lbl_ItemCategoria
            //
            lbl_ItemCategoria.Location = new Point(12, 90);
            lbl_ItemCategoria.Name = "lbl_ItemCategoria";
            lbl_ItemCategoria.Size = new Size(230, 18);
            lbl_ItemCategoria.Text = "Categoria: -";
            //
            // lbl_ItemQtde
            //
            lbl_ItemQtde.AutoSize = true;
            lbl_ItemQtde.Location = new Point(12, 118);
            lbl_ItemQtde.Name = "lbl_ItemQtde";
            lbl_ItemQtde.Size = new Size(72, 15);
            lbl_ItemQtde.Text = "Quantidade:";
            //
            // nud_ItemQtde
            //
            nud_ItemQtde.Location = new Point(12, 136);
            nud_ItemQtde.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            nud_ItemQtde.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nud_ItemQtde.Name = "nud_ItemQtde";
            nud_ItemQtde.Size = new Size(100, 23);
            nud_ItemQtde.TabIndex = 0;
            nud_ItemQtde.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nud_ItemQtde.ValueChanged += nud_ItemQtde_ValueChanged;
            //
            // lbl_ItemSubtotal
            //
            lbl_ItemSubtotal.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lbl_ItemSubtotal.Location = new Point(12, 168);
            lbl_ItemSubtotal.Name = "lbl_ItemSubtotal";
            lbl_ItemSubtotal.Size = new Size(230, 20);
            lbl_ItemSubtotal.Text = "Subtotal: -";
            //
            // btn_ColocarNoCarrinho
            //
            btn_ColocarNoCarrinho.Location = new Point(12, 198);
            btn_ColocarNoCarrinho.Name = "btn_ColocarNoCarrinho";
            btn_ColocarNoCarrinho.Size = new Size(230, 32);
            btn_ColocarNoCarrinho.TabIndex = 1;
            btn_ColocarNoCarrinho.Text = "Colocar no carrinho";
            btn_ColocarNoCarrinho.Click += btn_ColocarNoCarrinho_Click;
            //
            // btn_RemoverItem
            //
            btn_RemoverItem.Location = new Point(12, 238);
            btn_RemoverItem.Name = "btn_RemoverItem";
            btn_RemoverItem.Size = new Size(230, 28);
            btn_RemoverItem.TabIndex = 2;
            btn_RemoverItem.Text = "Remover do carrinho";
            btn_RemoverItem.Click += btn_RemoverItem_Click;
            //
            // lbl_Totais
            //
            lbl_Totais.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbl_Totais.Location = new Point(450, 350);
            lbl_Totais.Name = "lbl_Totais";
            lbl_Totais.Size = new Size(255, 52);
            lbl_Totais.Text = "Itens: 0\r\nTotal: R$ 0,00";
            //
            // lbl_Aviso
            //
            lbl_Aviso.AutoSize = true;
            lbl_Aviso.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lbl_Aviso.ForeColor = Color.DimGray;
            lbl_Aviso.Location = new Point(15, 408);
            lbl_Aviso.Name = "lbl_Aviso";
            lbl_Aviso.Size = new Size(420, 15);
            lbl_Aviso.Text = "As mudanças só são gravadas ao clicar em \"Salvar rascunho\" ou \"Confirmar\".";
            //
            // btn_SalvarRascunho
            //
            btn_SalvarRascunho.Location = new Point(15, 432);
            btn_SalvarRascunho.Name = "btn_SalvarRascunho";
            btn_SalvarRascunho.Size = new Size(170, 36);
            btn_SalvarRascunho.TabIndex = 3;
            btn_SalvarRascunho.Text = "Salvar rascunho";
            btn_SalvarRascunho.Click += btn_SalvarRascunho_Click;
            //
            // btn_Confirmar
            //
            btn_Confirmar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_Confirmar.Location = new Point(195, 432);
            btn_Confirmar.Name = "btn_Confirmar";
            btn_Confirmar.Size = new Size(170, 36);
            btn_Confirmar.TabIndex = 4;
            btn_Confirmar.Text = "Confirmar pedido";
            btn_Confirmar.Click += btn_Confirmar_Click;
            //
            // btn_Fechar
            //
            btn_Fechar.Location = new Point(585, 432);
            btn_Fechar.Name = "btn_Fechar";
            btn_Fechar.Size = new Size(120, 36);
            btn_Fechar.TabIndex = 5;
            btn_Fechar.Text = "Fechar";
            btn_Fechar.Click += btn_Fechar_Click;
            //
            // FrmCarrinho
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(720, 482);
            Controls.Add(btn_Fechar);
            Controls.Add(btn_Confirmar);
            Controls.Add(btn_SalvarRascunho);
            Controls.Add(lbl_Aviso);
            Controls.Add(lbl_Totais);
            Controls.Add(gb_Item);
            Controls.Add(btn_EscolherProduto);
            Controls.Add(lb_Itens);
            Controls.Add(lbl_Pedido);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCarrinho";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Carrinho - If Food";
            FormClosing += FrmCarrinho_FormClosing;
            Load += FrmCarrinho_Load;
            gb_Item.ResumeLayout(false);
            gb_Item.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nud_ItemQtde).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_Pedido;
        private ListBox lb_Itens;
        private Button btn_EscolherProduto;
        private GroupBox gb_Item;
        private Label lbl_ItemProduto;
        private Label lbl_ItemPreco;
        private Label lbl_ItemCategoria;
        private Label lbl_ItemQtde;
        private NumericUpDown nud_ItemQtde;
        private Label lbl_ItemSubtotal;
        private Button btn_ColocarNoCarrinho;
        private Button btn_RemoverItem;
        private Label lbl_Totais;
        private Label lbl_Aviso;
        private Button btn_SalvarRascunho;
        private Button btn_Confirmar;
        private Button btn_Fechar;
    }
}
