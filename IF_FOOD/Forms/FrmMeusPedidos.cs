using IFFood.Classes;
using IFFood.Classes.BD;

namespace IFFood
{
    // =====================================================================
    // TELA "MEUS PEDIDOS" - usada por DOIS itens do menu Ver Carrinho:
    //
    //   new FrmMeusPedidos(false) -> "Outros": TODOS os meus pedidos.
    //       Um RASCUNHO pode ser aberto no carrinho para continuar.
    //
    //   new FrmMeusPedidos(true)  -> "Finalizar Pedido": só os CONFIRMADOS.
    //       O pedido escolhido passa a ser FINALIZADO (entregue).
    //
    // Clicar num pedido da lista mostra os itens dele do lado direito.
    // =====================================================================
    public partial class FrmMeusPedidos : Form
    {
        PedidoBD PBD = new PedidoBD();

        bool somenteConfirmados;                          // true = modo "Finalizar Pedido"
        List<Pedido> pedidosNaTela = new List<Pedido>();  // mesma ordem da ListBox

        public FrmMeusPedidos(bool somenteConfirmados)
        {
            InitializeComponent();
            Tema.AplicarJanela(this);
            Tema.Faixa(lbl_Titulo);
            Tema.Destaque(lbl_DetalheTotal);
            this.somenteConfirmados = somenteConfirmados;
        }

        private void FrmMeusPedidos_Load(object sender, EventArgs e)
        {
            if (somenteConfirmados)
            {
                Text = "Finalizar Pedido";
                btn_AbrirNoCarrinho.Visible = false; // pedido confirmado não volta para o carrinho
            }
            else
            {
                Text = "Meus Pedidos";
                btn_Finalizar.Visible = false;        // no "Outros" só abre rascunhos
            }

            CarregarPedidos();
        }

        // =================================================================
        // LISTA DE PEDIDOS
        // =================================================================
        private void CarregarPedidos()
        {
            try
            {
                int idUsuario = Sessao.UsuarioLogado!.IdUsuario;
                List<Pedido> todos = PBD.ListarPorUsuario(idUsuario); // já vem do mais recente ao mais antigo

                pedidosNaTela.Clear();
                lb_Pedidos.Items.Clear();

                foreach (Pedido p in todos)
                {
                    // No modo "Finalizar", pula quem não está CONFIRMADO
                    if (somenteConfirmados && p.Status != Pedido.CONFIRMADO)
                    {
                        continue;
                    }

                    pedidosNaTela.Add(p);
                    lb_Pedidos.Items.Add(Impressao.Coluna(p.Codigo, 9)
                                         + Impressao.Coluna(p.DataPedido.ToString("dd/MM/yy HH:mm"), 15)
                                         + Impressao.Coluna(p.Status, 11)
                                         + p.ValorTotal.ToString("C2").PadLeft(11));
                }

                if (pedidosNaTela.Count == 0)
                {
                    if (somenteConfirmados)
                    {
                        lbl_Titulo.Text = "Você não tem pedidos confirmados para finalizar.";
                    }
                    else
                    {
                        lbl_Titulo.Text = "Você ainda não tem pedidos salvos.";
                    }
                }
                else
                {
                    lbl_Titulo.Text = pedidosNaTela.Count + " pedido(s) - clique em um para ver os itens";
                }

                LimparDetalhes();
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Erro ao carregar os pedidos (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Devolve o pedido selecionado na lista, ou null se nenhum estiver selecionado
        private Pedido? PedidoSelecionado()
        {
            if (lb_Pedidos.SelectedIndex < 0)
            {
                return null;
            }
            return pedidosNaTela[lb_Pedidos.SelectedIndex];
        }

        // =================================================================
        // DETALHES (itens do pedido selecionado)
        // =================================================================
        private void lb_Pedidos_SelectedIndexChanged(object sender, EventArgs e)
        {
            Pedido? p = PedidoSelecionado();
            if (p == null)
            {
                LimparDetalhes();
                return;
            }

            gb_Detalhes.Text = "Itens do pedido " + p.Codigo;

            lb_ItensPedido.Items.Clear();
            foreach (ItemPedido item in p.ListaItens)
            {
                lb_ItensPedido.Items.Add(Impressao.Coluna(item.Prod.Nome, 22)
                                         + (item.Qtde + "x").PadLeft(5)
                                         + item.Preco_Unitario.ToString("C2").PadLeft(11)
                                         + item.Valor().ToString("C2").PadLeft(12));
            }

            lbl_DetalheTotal.Text = "Itens: " + p.QtdeTotal + "   |   Total: " + p.ValorTotal.ToString("C2");

            // Cada botão só funciona na situação certa
            btn_AbrirNoCarrinho.Enabled = p.Status == Pedido.RASCUNHO;
            btn_Finalizar.Enabled = p.Status == Pedido.CONFIRMADO;
        }

        private void LimparDetalhes()
        {
            gb_Detalhes.Text = "Itens do pedido";
            lb_ItensPedido.Items.Clear();
            lbl_DetalheTotal.Text = "";
            btn_AbrirNoCarrinho.Enabled = false;
            btn_Finalizar.Enabled = false;
        }

        // =================================================================
        // BOTÕES
        // =================================================================

        // "Outros": reabre um rascunho no carrinho
        private void btn_AbrirNoCarrinho_Click(object sender, EventArgs e)
        {
            Pedido? p = PedidoSelecionado();
            if (p == null || p.Status != Pedido.RASCUNHO)
            {
                return;
            }

            // Este rascunho passa a ser o pedido atual do carrinho
            Sessao.PedidoAtual = p;

            FrmCarrinho carrinho = new FrmCarrinho(p);
            carrinho.ShowDialog();

            CarregarPedidos(); // o pedido pode ter mudado (salvo ou confirmado)
        }

        // "Finalizar Pedido": marca um pedido CONFIRMADO como FINALIZADO
        private void btn_Finalizar_Click(object sender, EventArgs e)
        {
            Pedido? p = PedidoSelecionado();
            if (p == null || p.Status != Pedido.CONFIRMADO)
            {
                return;
            }

            DialogResult resposta = MessageBox.Show(
                "Marcar o pedido " + p.Codigo + " como entregue (FINALIZADO)?",
                "Finalizar pedido", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resposta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                if (PBD.Finalizar(p.IdPedido))
                {
                    MessageBox.Show("Pedido " + p.Codigo + " finalizado!", "Sucesso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Esse pedido não está mais confirmado.", "Aviso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                CarregarPedidos();
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Erro no banco Oracle (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Fechar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
