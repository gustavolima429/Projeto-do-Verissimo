using IFFood.Classes;
using IFFood.Classes.BD;

namespace IFFood
{
    // =====================================================================
    // TELA PRINCIPAL
    // Tudo é acessado pelo MenuStrip lá em cima:
    //   Perfil       -> Ver Perfil / Editar Perfil / Sair
    //   Ver Carrinho -> If Food / Outros / Finalizar Pedido
    //   ADM          -> Ger. Usuário / Ger. Produto / Histórico Geral de Pedidos
    // O menu ADM só aparece para quem tem Adm = 1.
    // =====================================================================
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            Usuario u = Sessao.UsuarioLogado!; // "!" = garantimos que alguém está logado

            AtualizarTitulo();

            // Só ADM enxerga o menu ADM
            mi_Adm.Visible = u.EhAdm();

            pn_Perfil.Visible = false; // painel do perfil começa escondido

            AplicarEstilo();
        }

        // Visual verde (paleta IFSP Birigui)
        private void AplicarEstilo()
        {
            Tema.AplicarMenu(menuPrincipal);

            // Emojis nos menus principais
            mi_Perfil.Text = "👤 Perfil";
            mi_Carrinho.Text = "🛒 Ver Carrinho";
            mi_Adm.Text = "⚙ ADM";
            mi_NovoPedido.Text = "➕ Novo Pedido";
            mi_IfFood.Text = "🍔 If Food (carrinho atual)";
            mi_Outros.Text = "📋 Outros (meus pedidos)";
            mi_FinalizarPedido.Text = "✅ Finalizar Pedido";

            Tema.PapelDeParede(this);

            lbl_BemVindo.BackColor = Color.Transparent;
            lbl_BemVindo.ForeColor = Color.Black;
            lbl_BemVindo.Font = new Font("Segoe UI", 24F, FontStyle.Bold);

            pn_Perfil.BackColor = Color.White;
            lbl_PerfilNome.ForeColor = Color.Black;
            Tema.Botao(btn_FecharPerfil);
        }

        // Coloca o nome do usuário no título da janela e na mensagem de boas-vindas.
        // É chamado no Load e também depois de editar o perfil (o nome pode mudar).
        private void AtualizarTitulo()
        {
            Usuario u = Sessao.UsuarioLogado!;

            Text = "IF Food - " + u.Nome;
            lbl_BemVindo.Text = "Bem-vindo(a), " + u.Nome + "!";
        }

        // =================================================================
        // MENU PERFIL
        // =================================================================
        private void mi_VerPerfil_Click(object sender, EventArgs e)
        {
            AtualizarPainelPerfil();
            pn_Perfil.Visible = true;
        }

        private void btn_FecharPerfil_Click(object sender, EventArgs e)
        {
            pn_Perfil.Visible = false;
        }

        // Copia os dados do usuário logado para os Labels e a PictureBox do painel
        public void AtualizarPainelPerfil()
        {
            Usuario u = Sessao.UsuarioLogado!;

            lbl_PerfilNome.Text = u.Nome;
            lbl_PerfilUsuario.Text = "Usuário: " + u.Nome_Usuario;
            lbl_PerfilEmail.Text = "E-mail: " + u.Email;
            lbl_PerfilNascimento.Text = "Nascimento: " + u.Data_Nasc;

            if (u.Genero == "")
            {
                lbl_PerfilGenero.Text = "Gênero: não informado";
            }
            else
            {
                lbl_PerfilGenero.Text = "Gênero: " + u.Genero;
            }

            if (u.EhAdm())
            {
                lbl_PerfilTipo.Text = "Tipo: Administrador";
            }
            else
            {
                lbl_PerfilTipo.Text = "Tipo: Cliente";
            }

            CarregarFoto(pb_PerfilFoto, u.Foto);
        }

        // Mostra a foto que veio do banco (bytes). Se não tiver foto,
        // mostra a imagem padrão do Resources.
        public static void CarregarFoto(PictureBox pb, byte[]? bytes)
        {
            Image? antiga = pb.Image;
            pb.ImageLocation = null;

            if (bytes != null)
            {
                pb.Image = ImagemUtil.BytesParaImagem(bytes);
            }
            else
            {
                pb.Image = Properties.Resources._8207765; // foto padrão
            }

            // Libera a foto anterior (menos a padrão, que é do Resources)
            if (antiga != null && !ReferenceEquals(antiga, pb.Image) && !ReferenceEquals(antiga, Properties.Resources._8207765))
            {
                antiga.Dispose();
            }
        }

        private void mi_EditarPerfil_Click(object sender, EventArgs e)
        {
            FrmEditarPerfil editar = new FrmEditarPerfil();

            // ShowDialog devolve OK só quando a pessoa clicou em "Salvar"
            if (editar.ShowDialog() == DialogResult.OK)
            {
                AtualizarTitulo();        // o nome pode ter mudado
                AtualizarPainelPerfil();  // a foto e o nome no painel
                pn_Perfil.Visible = true; // já mostra o perfil atualizado
            }
        }

        private void mi_Sair_Click(object sender, EventArgs e)
        {
            // Fechar esta tela faz o código voltar para o FrmAcesso (ShowDialog)
            Close();
        }

        // =================================================================
        // MENU VER CARRINHO
        // =================================================================
        // "Novo Pedido": começa um pedido do zero (carrinho vazio) e já abre o
        // carrinho para escolher os produtos. Se existir um rascunho antigo, ele
        // continua salvo e pode ser reaberto em "Outros".
        private void mi_NovoPedido_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario u = Sessao.UsuarioLogado!;

                Pedido novo = new Pedido();
                novo.IdUsuario = u.IdUsuario;
                novo.Usuario = u.Nome_Usuario;

                Sessao.PedidoAtual = novo;

                FrmCarrinho carrinho = new FrmCarrinho(novo, true); // true = já abre a lista de produtos
                carrinho.ShowDialog();
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Erro ao criar o pedido (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mi_IfFood_Click(object sender, EventArgs e)
        {
            try
            {
                // 1) Ainda não tem pedido atual? Busca o último rascunho no banco.
                //    Se não tiver nenhum, começa um pedido novo (vazio).
                if (Sessao.PedidoAtual == null)
                {
                    Usuario u = Sessao.UsuarioLogado!;

                    PedidoBD PBD = new PedidoBD();
                    Pedido? rascunho = PBD.BuscarRascunhoMaisRecente(u.IdUsuario);

                    if (rascunho == null)
                    {
                        rascunho = new Pedido();
                        rascunho.IdUsuario = u.IdUsuario;
                        rascunho.Usuario = u.Nome_Usuario;
                    }

                    Sessao.PedidoAtual = rascunho;
                }

                // 2) Abre o carrinho com o pedido atual
                //    (a tela faz uma CÓPIA e só grava se a pessoa salvar ou confirmar)
                FrmCarrinho carrinho = new FrmCarrinho(Sessao.PedidoAtual);
                carrinho.ShowDialog();
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Erro ao carregar o carrinho (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // "Outros": todos os meus pedidos (dá para reabrir um rascunho)
        private void mi_Outros_Click(object sender, EventArgs e)
        {
            FrmMeusPedidos meus = new FrmMeusPedidos(false);
            meus.ShowDialog();
        }

        // "Finalizar Pedido": só os confirmados, para marcar como entregue
        private void mi_FinalizarPedido_Click(object sender, EventArgs e)
        {
            FrmMeusPedidos finalizar = new FrmMeusPedidos(true);
            finalizar.ShowDialog();
        }

        // =================================================================
        // MENU ADM
        // =================================================================
        // ---------------- Ger. Usuário ----------------
        private void mi_UsuCadastrar_Click(object sender, EventArgs e)
        {
            FrmUsuario cadastro = new FrmUsuario(); // sem usuário = modo cadastro
            cadastro.ShowDialog();
        }

        private void mi_UsuEditar_Click(object sender, EventArgs e)
        {
            // 1) Escolhe QUAL usuário vai editar
            FrmEscolherUsuario escolher = new FrmEscolherUsuario();

            if (escolher.ShowDialog() == DialogResult.OK)
            {
                // 2) Abre a tela já preenchida (modo edição)
                FrmUsuario editar = new FrmUsuario(escolher.UsuarioEscolhido!);

                if (editar.ShowDialog() == DialogResult.OK)
                {
                    // Se o ADM editou a própria conta, o nome pode ter mudado
                    AtualizarTitulo();
                    if (pn_Perfil.Visible)
                    {
                        AtualizarPainelPerfil();
                    }
                }
            }
        }

        // Excluir usuário: escolhe na lista, confirma e apaga (a tela volta para a lista
        // depois de cada exclusão, para dar para apagar vários; "Fechar" encerra).
        private void mi_UsuExcluir_Click(object sender, EventArgs e)
        {
            UsuarioBD UBD = new UsuarioBD();

            while (true)
            {
                FrmEscolherUsuario escolher = new FrmEscolherUsuario("Excluir selecionado");
                if (escolher.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                Usuario alvo = escolher.UsuarioEscolhido!;

                try
                {
                    // Trava 1: o ADM não pode excluir a si mesmo
                    if (alvo.IdUsuario == Sessao.UsuarioLogado!.IdUsuario)
                    {
                        MessageBox.Show("Você não pode excluir a conta que está usando agora!", "Aviso",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        continue;
                    }

                    // Trava 2: sempre tem que sobrar pelo menos um ADM
                    if (alvo.EhAdm())
                    {
                        int qtdeAdm = 0;
                        foreach (Usuario u in UBD.ListarTodos())
                        {
                            if (u.EhAdm())
                            {
                                qtdeAdm++;
                            }
                        }

                        if (qtdeAdm <= 1)
                        {
                            MessageBox.Show("Esse é o único ADM do sistema. Não dá para excluir!", "Aviso",
                                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            continue;
                        }
                    }

                    int qtdePedidos = UBD.ContarPedidos(alvo.IdUsuario);

                    string aviso = "Excluir o usuário \"" + alvo.Nome_Usuario + "\" (" + alvo.Nome + ")?"
                                   + Environment.NewLine + Environment.NewLine
                                   + "Também serão apagados a foto e os " + qtdePedidos + " pedido(s) dele."
                                   + Environment.NewLine + "Isso NÃO pode ser desfeito.";

                    if (MessageBox.Show(aviso, "Confirmar exclusão", MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    {
                        continue;
                    }

                    UBD.Excluir(alvo.IdUsuario);
                    MessageBox.Show("Usuário excluído!", "Sucesso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (OracleException ex)
                {
                    MessageBox.Show("Erro ao excluir o usuário (" + ex.Number + "): " + ex.Message,
                                    "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void mi_UsuImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                UsuarioBD UBD = new UsuarioBD();
                List<Usuario> usuarios = UBD.ListarTodos();

                List<string> linhas = new List<string>();
                int qtdeAdm = 0;

                // Cabeçalho (a senha NUNCA vai para o relatório)
                string cabecalho = Impressao.Coluna("USUÁRIO", 16) + Impressao.Coluna("NOME", 26)
                                   + Impressao.Coluna("E-MAIL", 28) + "TIPO";

                foreach (Usuario u in usuarios)
                {
                    string tipo = "Cliente";
                    if (u.EhAdm())
                    {
                        tipo = "ADM";
                        qtdeAdm++;
                    }

                    // Deixa 1 espaço entre as colunas (largura - 1)
                    linhas.Add(Impressao.Coluna(u.Nome_Usuario, 15) + " "
                               + Impressao.Coluna(u.Nome, 25) + " "
                               + Impressao.Coluna(u.Email, 27) + " "
                               + tipo);
                }

                Impressao imp = new Impressao("Usuários", linhas);
                imp.Cabecalho = cabecalho;
                imp.Rodape = "Total: " + usuarios.Count + " usuário(s)  |  ADM: " + qtdeAdm
                             + "  |  Clientes: " + (usuarios.Count - qtdeAdm);
                imp.MostrarVisualizacao();
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Erro ao carregar os usuários (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Ger. Produto ----------------
        private void mi_ProdCadastrar_Click(object sender, EventArgs e)
        {
            FrmProduto cadastro = new FrmProduto(); // sem produto = modo cadastro
            cadastro.ShowDialog();
        }

        private void mi_ProdEditar_Click(object sender, EventArgs e)
        {
            // 1) Primeiro a pessoa escolhe QUAL produto vai editar
            FrmEscolherProduto escolher = new FrmEscolherProduto("Editar selecionado");

            if (escolher.ShowDialog() == DialogResult.OK)
            {
                // 2) Abre a tela de produto já preenchida (modo edição)
                FrmProduto editar = new FrmProduto(escolher.ProdutoEscolhido!);
                editar.ShowDialog();
            }
        }

        // Excluir produto: escolhe na lista, confirma e apaga (volta para a lista depois).
        private void mi_ProdExcluir_Click(object sender, EventArgs e)
        {
            ProdutoBD PBD = new ProdutoBD();

            while (true)
            {
                FrmEscolherProduto escolher = new FrmEscolherProduto("Excluir selecionado");
                if (escolher.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                Produto alvo = escolher.ProdutoEscolhido!;

                string aviso = "Excluir o produto \"" + alvo.Nome + "\"?"
                               + Environment.NewLine + Environment.NewLine
                               + "A foto será apagada e ele sai dos carrinhos ainda não confirmados."
                               + Environment.NewLine + "Isso NÃO pode ser desfeito.";

                if (MessageBox.Show(aviso, "Confirmar exclusão", MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    continue;
                }

                try
                {
                    int pedidos = PBD.Excluir(alvo.IdProduto);

                    if (pedidos > 0)
                    {
                        // Nada foi apagado: o produto faz parte do histórico de pedidos
                        MessageBox.Show("Não dá para excluir \"" + alvo.Nome + "\": ele está em " + pedidos
                                        + " pedido(s) confirmado(s)/finalizado(s), e apagar estragaria o histórico.",
                                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        // O carrinho guardado na sessão pode ter o produto apagado: recarrega do banco
                        Sessao.PedidoAtual = null;

                        MessageBox.Show("Produto excluído!", "Sucesso",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (OracleException ex)
                {
                    MessageBox.Show("Erro ao excluir o produto (" + ex.Number + "): " + ex.Message,
                                    "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void mi_ProdImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                ProdutoBD PBD = new ProdutoBD();
                List<Produto> produtos = PBD.ListarTodos();

                List<string> linhas = new List<string>();

                // Cabeçalho das colunas. Impressao.Coluna corta o texto grande e
                // completa com espaços, para cada coluna ter sempre a mesma largura.
                string cabecalho = Impressao.Coluna("ID", 5) + Impressao.Coluna("NOME", 31)
                                   + Impressao.Coluna("CATEGORIA", 16) + "PREÇO".PadLeft(10);

                foreach (Produto p in produtos)
                {
                    // Deixa 1 espaço entre as colunas (largura - 1)
                    linhas.Add(Impressao.Coluna(p.IdProduto.ToString(), 4) + " "
                               + Impressao.Coluna(p.Nome, 30) + " "
                               + Impressao.Coluna(p.Categoria, 15) + " "
                               + p.Preco.ToString("C2").PadLeft(10));

                    // A descrição (opcional) vai numa linha embaixo, com recuo
                    if (p.Descricao != "")
                    {
                        linhas.Add("     " + p.Descricao);
                    }
                }

                Impressao imp = new Impressao("Produtos", linhas);
                imp.Cabecalho = cabecalho;
                imp.Rodape = "Total: " + produtos.Count + " produto(s)";
                imp.MostrarVisualizacao();
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Erro ao carregar os produtos (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Histórico Geral de Pedidos ----------------
        // Abre a tela com os pedidos de TODOS os usuários (filtro por situação e cliente).
        private void mi_ImprimirHistorico_Click(object sender, EventArgs e)
        {
            FrmHistoricoGeral historico = new FrmHistoricoGeral();
            historico.ShowDialog();
        }
    }
}
