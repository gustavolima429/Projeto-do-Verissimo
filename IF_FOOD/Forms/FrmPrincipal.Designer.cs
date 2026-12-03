namespace IFFood
{
    partial class FrmPrincipal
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
            menuPrincipal = new MenuStrip();
            mi_Perfil = new ToolStripMenuItem();
            mi_VerPerfil = new ToolStripMenuItem();
            mi_EditarPerfil = new ToolStripMenuItem();
            sep_Perfil = new ToolStripSeparator();
            mi_Sair = new ToolStripMenuItem();
            mi_Carrinho = new ToolStripMenuItem();
            mi_NovoPedido = new ToolStripMenuItem();
            mi_IfFood = new ToolStripMenuItem();
            mi_Outros = new ToolStripMenuItem();
            sep_Carrinho = new ToolStripSeparator();
            mi_FinalizarPedido = new ToolStripMenuItem();
            mi_Adm = new ToolStripMenuItem();
            mi_GerUsuario = new ToolStripMenuItem();
            mi_UsuCadastrar = new ToolStripMenuItem();
            mi_UsuEditar = new ToolStripMenuItem();
            mi_UsuExcluir = new ToolStripMenuItem();
            mi_UsuImprimir = new ToolStripMenuItem();
            mi_GerProduto = new ToolStripMenuItem();
            mi_ProdCadastrar = new ToolStripMenuItem();
            mi_ProdEditar = new ToolStripMenuItem();
            mi_ProdExcluir = new ToolStripMenuItem();
            mi_ProdImprimir = new ToolStripMenuItem();
            sep_Adm = new ToolStripSeparator();
            mi_ImprimirHistorico = new ToolStripMenuItem();
            pn_Perfil = new Panel();
            btn_FecharPerfil = new Button();
            lbl_PerfilTipo = new Label();
            lbl_PerfilGenero = new Label();
            lbl_PerfilNascimento = new Label();
            lbl_PerfilEmail = new Label();
            lbl_PerfilUsuario = new Label();
            lbl_PerfilNome = new Label();
            pb_PerfilFoto = new PictureBox();
            lbl_BemVindo = new Label();
            menuPrincipal.SuspendLayout();
            pn_Perfil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pb_PerfilFoto).BeginInit();
            SuspendLayout();
            //
            // menuPrincipal
            //
            menuPrincipal.Items.AddRange(new ToolStripItem[] { mi_Perfil, mi_Carrinho, mi_Adm });
            menuPrincipal.Location = new Point(0, 0);
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Size = new Size(800, 24);
            menuPrincipal.TabIndex = 0;
            //
            // mi_Perfil
            //
            mi_Perfil.DropDownItems.AddRange(new ToolStripItem[] { mi_VerPerfil, mi_EditarPerfil, sep_Perfil, mi_Sair });
            mi_Perfil.Name = "mi_Perfil";
            mi_Perfil.Size = new Size(46, 20);
            mi_Perfil.Text = "Perfil";
            //
            // mi_VerPerfil
            //
            mi_VerPerfil.Name = "mi_VerPerfil";
            mi_VerPerfil.Size = new Size(180, 22);
            mi_VerPerfil.Text = "Ver Perfil";
            mi_VerPerfil.Click += mi_VerPerfil_Click;
            //
            // mi_EditarPerfil
            //
            mi_EditarPerfil.Name = "mi_EditarPerfil";
            mi_EditarPerfil.Size = new Size(180, 22);
            mi_EditarPerfil.Text = "Editar Perfil";
            mi_EditarPerfil.Click += mi_EditarPerfil_Click;
            //
            // sep_Perfil
            //
            sep_Perfil.Name = "sep_Perfil";
            sep_Perfil.Size = new Size(177, 6);
            //
            // mi_Sair
            //
            mi_Sair.Name = "mi_Sair";
            mi_Sair.Size = new Size(180, 22);
            mi_Sair.Text = "Sair (trocar de conta)";
            mi_Sair.Click += mi_Sair_Click;
            //
            // mi_Carrinho
            //
            mi_Carrinho.DropDownItems.AddRange(new ToolStripItem[] { mi_NovoPedido, mi_IfFood, mi_Outros, sep_Carrinho, mi_FinalizarPedido });
            mi_Carrinho.Name = "mi_Carrinho";
            mi_Carrinho.Size = new Size(86, 20);
            mi_Carrinho.Text = "Ver Carrinho";
            //
            // mi_NovoPedido
            //
            mi_NovoPedido.Name = "mi_NovoPedido";
            mi_NovoPedido.Size = new Size(180, 22);
            mi_NovoPedido.Text = "Novo Pedido";
            mi_NovoPedido.Click += mi_NovoPedido_Click;
            //
            // mi_IfFood
            //
            mi_IfFood.Name = "mi_IfFood";
            mi_IfFood.Size = new Size(180, 22);
            mi_IfFood.Text = "If Food";
            mi_IfFood.Click += mi_IfFood_Click;
            //
            // mi_Outros
            //
            mi_Outros.Name = "mi_Outros";
            mi_Outros.Size = new Size(180, 22);
            mi_Outros.Text = "Outros";
            mi_Outros.Click += mi_Outros_Click;
            //
            // sep_Carrinho
            //
            sep_Carrinho.Name = "sep_Carrinho";
            sep_Carrinho.Size = new Size(177, 6);
            //
            // mi_FinalizarPedido
            //
            mi_FinalizarPedido.Name = "mi_FinalizarPedido";
            mi_FinalizarPedido.Size = new Size(180, 22);
            mi_FinalizarPedido.Text = "Finalizar Pedido";
            mi_FinalizarPedido.Click += mi_FinalizarPedido_Click;
            //
            // mi_Adm
            //
            mi_Adm.DropDownItems.AddRange(new ToolStripItem[] { mi_GerUsuario, mi_GerProduto, sep_Adm, mi_ImprimirHistorico });
            mi_Adm.Name = "mi_Adm";
            mi_Adm.Size = new Size(45, 20);
            mi_Adm.Text = "ADM";
            //
            // mi_GerUsuario
            //
            mi_GerUsuario.DropDownItems.AddRange(new ToolStripItem[] { mi_UsuCadastrar, mi_UsuEditar, mi_UsuExcluir, mi_UsuImprimir });
            mi_GerUsuario.Name = "mi_GerUsuario";
            mi_GerUsuario.Size = new Size(250, 22);
            mi_GerUsuario.Text = "Ger. Usuário";
            //
            // mi_UsuCadastrar
            //
            mi_UsuCadastrar.Name = "mi_UsuCadastrar";
            mi_UsuCadastrar.Size = new Size(130, 22);
            mi_UsuCadastrar.Text = "Cadastrar";
            mi_UsuCadastrar.Click += mi_UsuCadastrar_Click;
            //
            // mi_UsuEditar
            //
            mi_UsuEditar.Name = "mi_UsuEditar";
            mi_UsuEditar.Size = new Size(130, 22);
            mi_UsuEditar.Text = "Editar";
            mi_UsuEditar.Click += mi_UsuEditar_Click;
            //
            // mi_UsuExcluir
            //
            mi_UsuExcluir.Name = "mi_UsuExcluir";
            mi_UsuExcluir.Size = new Size(130, 22);
            mi_UsuExcluir.Text = "Excluir";
            mi_UsuExcluir.Click += mi_UsuExcluir_Click;
            //
            // mi_UsuImprimir
            //
            mi_UsuImprimir.Name = "mi_UsuImprimir";
            mi_UsuImprimir.Size = new Size(130, 22);
            mi_UsuImprimir.Text = "Imprimir";
            mi_UsuImprimir.Click += mi_UsuImprimir_Click;
            //
            // mi_GerProduto
            //
            mi_GerProduto.DropDownItems.AddRange(new ToolStripItem[] { mi_ProdCadastrar, mi_ProdEditar, mi_ProdExcluir, mi_ProdImprimir });
            mi_GerProduto.Name = "mi_GerProduto";
            mi_GerProduto.Size = new Size(250, 22);
            mi_GerProduto.Text = "Ger. Produto";
            //
            // mi_ProdCadastrar
            //
            mi_ProdCadastrar.Name = "mi_ProdCadastrar";
            mi_ProdCadastrar.Size = new Size(130, 22);
            mi_ProdCadastrar.Text = "Cadastrar";
            mi_ProdCadastrar.Click += mi_ProdCadastrar_Click;
            //
            // mi_ProdEditar
            //
            mi_ProdEditar.Name = "mi_ProdEditar";
            mi_ProdEditar.Size = new Size(130, 22);
            mi_ProdEditar.Text = "Editar";
            mi_ProdEditar.Click += mi_ProdEditar_Click;
            //
            // mi_ProdExcluir
            //
            mi_ProdExcluir.Name = "mi_ProdExcluir";
            mi_ProdExcluir.Size = new Size(130, 22);
            mi_ProdExcluir.Text = "Excluir";
            mi_ProdExcluir.Click += mi_ProdExcluir_Click;
            //
            // mi_ProdImprimir
            //
            mi_ProdImprimir.Name = "mi_ProdImprimir";
            mi_ProdImprimir.Size = new Size(130, 22);
            mi_ProdImprimir.Text = "Imprimir";
            mi_ProdImprimir.Click += mi_ProdImprimir_Click;
            //
            // sep_Adm
            //
            sep_Adm.Name = "sep_Adm";
            sep_Adm.Size = new Size(247, 6);
            //
            // mi_ImprimirHistorico
            //
            mi_ImprimirHistorico.Name = "mi_ImprimirHistorico";
            mi_ImprimirHistorico.Size = new Size(250, 22);
            mi_ImprimirHistorico.Text = "Histórico Geral de Pedidos";
            mi_ImprimirHistorico.Click += mi_ImprimirHistorico_Click;
            //
            // pn_Perfil
            //
            pn_Perfil.BackColor = Color.WhiteSmoke;
            pn_Perfil.BorderStyle = BorderStyle.FixedSingle;
            pn_Perfil.Controls.Add(btn_FecharPerfil);
            pn_Perfil.Controls.Add(lbl_PerfilTipo);
            pn_Perfil.Controls.Add(lbl_PerfilGenero);
            pn_Perfil.Controls.Add(lbl_PerfilNascimento);
            pn_Perfil.Controls.Add(lbl_PerfilEmail);
            pn_Perfil.Controls.Add(lbl_PerfilUsuario);
            pn_Perfil.Controls.Add(lbl_PerfilNome);
            pn_Perfil.Controls.Add(pb_PerfilFoto);
            pn_Perfil.Dock = DockStyle.Left;
            pn_Perfil.Location = new Point(0, 24);
            pn_Perfil.Name = "pn_Perfil";
            pn_Perfil.Size = new Size(240, 476);
            pn_Perfil.TabIndex = 1;
            pn_Perfil.Visible = false;
            //
            // pb_PerfilFoto
            //
            pb_PerfilFoto.BorderStyle = BorderStyle.FixedSingle;
            pb_PerfilFoto.Location = new Point(55, 15);
            pb_PerfilFoto.Name = "pb_PerfilFoto";
            pb_PerfilFoto.Size = new Size(130, 130);
            pb_PerfilFoto.SizeMode = PictureBoxSizeMode.Zoom;
            pb_PerfilFoto.TabStop = false;
            //
            // lbl_PerfilNome
            //
            lbl_PerfilNome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lbl_PerfilNome.Location = new Point(10, 155);
            lbl_PerfilNome.Name = "lbl_PerfilNome";
            lbl_PerfilNome.Size = new Size(218, 25);
            lbl_PerfilNome.Text = "Nome";
            lbl_PerfilNome.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lbl_PerfilUsuario
            //
            lbl_PerfilUsuario.Location = new Point(10, 195);
            lbl_PerfilUsuario.Name = "lbl_PerfilUsuario";
            lbl_PerfilUsuario.Size = new Size(218, 20);
            lbl_PerfilUsuario.Text = "Usuário:";
            //
            // lbl_PerfilEmail
            //
            lbl_PerfilEmail.Location = new Point(10, 220);
            lbl_PerfilEmail.Name = "lbl_PerfilEmail";
            lbl_PerfilEmail.Size = new Size(218, 20);
            lbl_PerfilEmail.Text = "E-mail:";
            //
            // lbl_PerfilNascimento
            //
            lbl_PerfilNascimento.Location = new Point(10, 245);
            lbl_PerfilNascimento.Name = "lbl_PerfilNascimento";
            lbl_PerfilNascimento.Size = new Size(218, 20);
            lbl_PerfilNascimento.Text = "Nascimento:";
            //
            // lbl_PerfilGenero
            //
            lbl_PerfilGenero.Location = new Point(10, 270);
            lbl_PerfilGenero.Name = "lbl_PerfilGenero";
            lbl_PerfilGenero.Size = new Size(218, 20);
            lbl_PerfilGenero.Text = "Gênero:";
            //
            // lbl_PerfilTipo
            //
            lbl_PerfilTipo.Location = new Point(10, 295);
            lbl_PerfilTipo.Name = "lbl_PerfilTipo";
            lbl_PerfilTipo.Size = new Size(218, 20);
            lbl_PerfilTipo.Text = "Tipo:";
            //
            // btn_FecharPerfil
            //
            btn_FecharPerfil.Location = new Point(10, 330);
            btn_FecharPerfil.Name = "btn_FecharPerfil";
            btn_FecharPerfil.Size = new Size(218, 30);
            btn_FecharPerfil.TabIndex = 0;
            btn_FecharPerfil.Text = "Fechar perfil";
            btn_FecharPerfil.Click += btn_FecharPerfil_Click;
            //
            // lbl_BemVindo
            //
            lbl_BemVindo.Dock = DockStyle.Fill;
            lbl_BemVindo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lbl_BemVindo.Location = new Point(240, 24);
            lbl_BemVindo.Name = "lbl_BemVindo";
            lbl_BemVindo.Size = new Size(560, 476);
            lbl_BemVindo.Text = "Bem-vindo(a)!";
            lbl_BemVindo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // FrmPrincipal
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 500);
            Controls.Add(lbl_BemVindo);
            Controls.Add(pn_Perfil);
            Controls.Add(menuPrincipal);
            MainMenuStrip = menuPrincipal;
            MinimumSize = new Size(700, 450);
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IF Food";
            Load += FrmPrincipal_Load;
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            pn_Perfil.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pb_PerfilFoto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuPrincipal;
        private ToolStripMenuItem mi_Perfil;
        private ToolStripMenuItem mi_VerPerfil;
        private ToolStripMenuItem mi_EditarPerfil;
        private ToolStripSeparator sep_Perfil;
        private ToolStripMenuItem mi_Sair;
        private ToolStripMenuItem mi_Carrinho;
        private ToolStripMenuItem mi_NovoPedido;
        private ToolStripMenuItem mi_IfFood;
        private ToolStripMenuItem mi_Outros;
        private ToolStripSeparator sep_Carrinho;
        private ToolStripMenuItem mi_FinalizarPedido;
        private ToolStripMenuItem mi_Adm;
        private ToolStripMenuItem mi_GerUsuario;
        private ToolStripMenuItem mi_UsuCadastrar;
        private ToolStripMenuItem mi_UsuEditar;
        private ToolStripMenuItem mi_UsuExcluir;
        private ToolStripMenuItem mi_UsuImprimir;
        private ToolStripMenuItem mi_GerProduto;
        private ToolStripMenuItem mi_ProdCadastrar;
        private ToolStripMenuItem mi_ProdEditar;
        private ToolStripMenuItem mi_ProdExcluir;
        private ToolStripMenuItem mi_ProdImprimir;
        private ToolStripSeparator sep_Adm;
        private ToolStripMenuItem mi_ImprimirHistorico;
        private Panel pn_Perfil;
        private PictureBox pb_PerfilFoto;
        private Label lbl_PerfilNome;
        private Label lbl_PerfilUsuario;
        private Label lbl_PerfilEmail;
        private Label lbl_PerfilNascimento;
        private Label lbl_PerfilGenero;
        private Label lbl_PerfilTipo;
        private Button btn_FecharPerfil;
        private Label lbl_BemVindo;
    }
}
