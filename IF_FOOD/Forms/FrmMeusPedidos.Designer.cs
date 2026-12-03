namespace IFFood
{
    partial class FrmMeusPedidos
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
            lbl_Titulo = new Label();
            lb_Pedidos = new ListBox();
            gb_Detalhes = new GroupBox();
            lbl_DetalheTotal = new Label();
            lb_ItensPedido = new ListBox();
            btn_AbrirNoCarrinho = new Button();
            btn_Finalizar = new Button();
            btn_Fechar = new Button();
            gb_Detalhes.SuspendLayout();
            SuspendLayout();
            //
            // lbl_Titulo
            //
            lbl_Titulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbl_Titulo.Location = new Point(0, 0);
            lbl_Titulo.Name = "lbl_Titulo";
            lbl_Titulo.Size = new Size(760, 44);
            lbl_Titulo.Text = "Pedidos";
            //
            // lb_Pedidos
            //
            lb_Pedidos.Font = new Font("Consolas", 9.75F);
            lb_Pedidos.IntegralHeight = false;
            lb_Pedidos.Location = new Point(15, 58);
            lb_Pedidos.Name = "lb_Pedidos";
            lb_Pedidos.Size = new Size(360, 340);
            lb_Pedidos.TabIndex = 0;
            lb_Pedidos.SelectedIndexChanged += lb_Pedidos_SelectedIndexChanged;
            //
            // gb_Detalhes
            //
            gb_Detalhes.Controls.Add(lbl_DetalheTotal);
            gb_Detalhes.Controls.Add(lb_ItensPedido);
            gb_Detalhes.Location = new Point(390, 53);
            gb_Detalhes.Name = "gb_Detalhes";
            gb_Detalhes.Size = new Size(355, 345);
            gb_Detalhes.TabIndex = 1;
            gb_Detalhes.TabStop = false;
            gb_Detalhes.Text = "Itens do pedido";
            //
            // lb_ItensPedido
            //
            lb_ItensPedido.Font = new Font("Consolas", 9F);
            lb_ItensPedido.IntegralHeight = false;
            lb_ItensPedido.Location = new Point(10, 22);
            lb_ItensPedido.Name = "lb_ItensPedido";
            lb_ItensPedido.SelectionMode = SelectionMode.None;
            lb_ItensPedido.Size = new Size(335, 280);
            lb_ItensPedido.TabIndex = 0;
            //
            // lbl_DetalheTotal
            //
            lbl_DetalheTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbl_DetalheTotal.Location = new Point(10, 310);
            lbl_DetalheTotal.Name = "lbl_DetalheTotal";
            lbl_DetalheTotal.Size = new Size(335, 22);
            //
            // btn_AbrirNoCarrinho
            //
            btn_AbrirNoCarrinho.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btn_AbrirNoCarrinho.Location = new Point(15, 410);
            btn_AbrirNoCarrinho.Name = "btn_AbrirNoCarrinho";
            btn_AbrirNoCarrinho.Size = new Size(200, 36);
            btn_AbrirNoCarrinho.TabIndex = 2;
            btn_AbrirNoCarrinho.Text = "Abrir rascunho no carrinho";
            btn_AbrirNoCarrinho.Click += btn_AbrirNoCarrinho_Click;
            //
            // btn_Finalizar
            //
            btn_Finalizar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btn_Finalizar.Location = new Point(15, 410);
            btn_Finalizar.Name = "btn_Finalizar";
            btn_Finalizar.Size = new Size(200, 36);
            btn_Finalizar.TabIndex = 3;
            btn_Finalizar.Text = "Finalizar pedido (entregue)";
            btn_Finalizar.Click += btn_Finalizar_Click;
            //
            // btn_Fechar
            //
            btn_Fechar.Location = new Point(625, 410);
            btn_Fechar.Name = "btn_Fechar";
            btn_Fechar.Size = new Size(120, 36);
            btn_Fechar.TabIndex = 4;
            btn_Fechar.Text = "Fechar";
            btn_Fechar.Click += btn_Fechar_Click;
            //
            // FrmMeusPedidos
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btn_Fechar;
            ClientSize = new Size(760, 460);
            Controls.Add(btn_Fechar);
            Controls.Add(btn_Finalizar);
            Controls.Add(btn_AbrirNoCarrinho);
            Controls.Add(gb_Detalhes);
            Controls.Add(lb_Pedidos);
            Controls.Add(lbl_Titulo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMeusPedidos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Meus Pedidos";
            Load += FrmMeusPedidos_Load;
            gb_Detalhes.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lbl_Titulo;
        private ListBox lb_Pedidos;
        private GroupBox gb_Detalhes;
        private ListBox lb_ItensPedido;
        private Label lbl_DetalheTotal;
        private Button btn_AbrirNoCarrinho;
        private Button btn_Finalizar;
        private Button btn_Fechar;
    }
}
