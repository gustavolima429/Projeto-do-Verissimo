using IFFood.Classes;
using IFFood.Classes.BD;

namespace IFFood
{
    // =====================================================================
    // TELA DO CARRINHO ("Ver Carrinho > If Food")
    //
    // Como funciona:
    //  1. Abre o PEDIDO ATUAL e faz uma CÓPIA dele (variável "carrinho").
    //  2. "Escolher produto" abre a lista de produtos. O produto escolhido
    //     tem os dados jogados na área "Item" para editar a quantidade.
    //  3. Clicar num item da lista também joga os dados dele na área "Item".
    //  4. Tudo isso mexe SÓ na cópia. O banco só é alterado em:
    //       - "Salvar rascunho" -> grava como RASCUNHO
    //       - "Confirmar"       -> grava como CONFIRMADO
    //     Fechar sem salvar descarta as mudanças.
    // =====================================================================
    public partial class FrmCarrinho : Form
    {
        PedidoBD PBD = new PedidoBD();

        Pedido carrinho;                   // CÓPIA do pedido atual (é nela que mexemos)
        Produto? produtoEmEdicao = null;   // produto que está na área "Item"
        bool houveMudanca = false;         // mexeu em algo que ainda não foi salvo?
        bool abrirProdutos = false;        // true = já abre a lista de produtos ao entrar (Novo Pedido)

        internal FrmCarrinho(Pedido pedidoAtual, bool abrirProdutos = false)
        {
            InitializeComponent();
            Tema.AplicarJanela(this);
            Tema.Faixa(lbl_Pedido);
            Tema.Destaque(lbl_Totais);
            lbl_ItemSubtotal.ForeColor = Color.Black;
            carrinho = pedidoAtual.Copiar();
            this.abrirProdutos = abrirProdutos;
        }

        private void FrmCarrinho_Load(object sender, EventArgs e)
        {
            AtualizarTela();
            LimparEdicao();

            // "Novo Pedido": já abre a lista de produtos para começar a montar o pedido
            if (abrirProdutos)
            {
                btn_EscolherProduto_Click(this, EventArgs.Empty);
            }
        }

        // =================================================================
        // MOSTRAR NA TELA
        // =================================================================

        // Atualiza o título, a lista de itens e os totais
        private void AtualizarTela()
        {
            carrinho.RecalcularTotais();

            if (carrinho.IdPedido == 0)
            {
                lbl_Pedido.Text = "Pedido novo (ainda não salvo)";
            }
            else
            {
                lbl_Pedido.Text = "Pedido " + carrinho.Codigo + "  -  " + carrinho.Status;
            }

            lb_Itens.Items.Clear();
            foreach (ItemPedido item in carrinho.ListaItens)
            {
                // Colunas alinhadas (a ListBox usa a fonte Consolas)
                lb_Itens.Items.Add(Impressao.Coluna(item.Prod.Nome, 28)
                                   + (item.Qtde + "x").PadLeft(5)
                                   + item.Valor().ToString("C2").PadLeft(12));
            }

            lbl_Totais.Text = "Itens: " + carrinho.QtdeTotal + Environment.NewLine
                              + "Total: " + carrinho.ValorTotal.ToString("C2");
        }

        // Joga os dados de um produto na área "Item" para editar
        private void MostrarNaEdicao(Produto p, int qtde, bool jaEstaNoCarrinho)
        {
            produtoEmEdicao = p;

            lbl_ItemProduto.Text = p.Nome;
            lbl_ItemPreco.Text = "Preço unitário: " + p.Preco.ToString("C2");
            lbl_ItemCategoria.Text = "Categoria: " + p.Categoria;
            nud_ItemQtde.Value = qtde;

            if (jaEstaNoCarrinho)
            {
                btn_ColocarNoCarrinho.Text = "Atualizar quantidade";
                btn_RemoverItem.Enabled = true;
            }
            else
            {
                btn_ColocarNoCarrinho.Text = "Colocar no carrinho";
                btn_RemoverItem.Enabled = false;
            }

            gb_Item.Enabled = true;
            AtualizarSubtotal();
        }

        // Esvazia a área "Item"
        private void LimparEdicao()
        {
            produtoEmEdicao = null;
            lbl_ItemProduto.Text = "Nenhum produto selecionado";
            lbl_ItemPreco.Text = "Preço unitário: -";
            lbl_ItemCategoria.Text = "Categoria: -";
            lbl_ItemSubtotal.Text = "Subtotal: -";
            nud_ItemQtde.Value = 1;
            gb_Item.Enabled = false;
        }

        private void AtualizarSubtotal()
        {
            if (produtoEmEdicao != null)
            {
                double subtotal = produtoEmEdicao.Preco * (int)nud_ItemQtde.Value;
                lbl_ItemSubtotal.Text = "Subtotal: " + subtotal.ToString("C2");
            }
        }

        private void nud_ItemQtde_ValueChanged(object sender, EventArgs e)
        {
            AtualizarSubtotal();
        }

        // =================================================================
        // ESCOLHER / EDITAR ITENS (só mexe na cópia)
        // =================================================================

        // Escolher um produto do cardápio
        private void btn_EscolherProduto_Click(object sender, EventArgs e)
        {
            FrmEscolherProduto escolher = new FrmEscolherProduto("Adicionar ao carrinho");

            if (escolher.ShowDialog() == DialogResult.OK)
            {
                Produto p = escolher.ProdutoEscolhido!;

                // Se o produto já está no carrinho, mostra a quantidade que já tem
                ItemPedido? existente = carrinho.BuscarItem(p.IdProduto);
                if (existente != null)
                {
                    MostrarNaEdicao(p, existente.Qtde, true);
                }
                else
                {
                    MostrarNaEdicao(p, 1, false);
                }
            }
        }

        // Clicou num item da lista do carrinho
        private void lb_Itens_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Quando a lista é limpa (Items.Clear) o índice vira -1: não faz nada
            if (lb_Itens.SelectedIndex < 0)
            {
                return;
            }

            ItemPedido item = carrinho.ListaItens[lb_Itens.SelectedIndex];
            MostrarNaEdicao(item.Prod, item.Qtde, true);
        }

        private void btn_ColocarNoCarrinho_Click(object sender, EventArgs e)
        {
            if (produtoEmEdicao == null)
            {
                return;
            }

            int qtde = (int)nud_ItemQtde.Value;

            ItemPedido? existente = carrinho.BuscarItem(produtoEmEdicao.IdProduto);

            if (existente != null)
            {
                // Já estava no carrinho: só troca a quantidade
                existente.Qtde = qtde;
            }
            else
            {
                // Produto novo no carrinho (o preço é o de agora)
                carrinho.ListaItens.Add(new ItemPedido(carrinho.IdPedido, produtoEmEdicao,
                                                       qtde, produtoEmEdicao.Preco));
            }

            houveMudanca = true;
            AtualizarTela();
            LimparEdicao();
        }

        private void btn_RemoverItem_Click(object sender, EventArgs e)
        {
            if (produtoEmEdicao == null)
            {
                return;
            }

            ItemPedido? existente = carrinho.BuscarItem(produtoEmEdicao.IdProduto);
            if (existente != null)
            {
                carrinho.ListaItens.Remove(existente);
                houveMudanca = true;
            }

            AtualizarTela();
            LimparEdicao();
        }

        // =================================================================
        // GRAVAR NO BANCO (só aqui o banco é alterado)
        // =================================================================
        private void btn_SalvarRascunho_Click(object sender, EventArgs e)
        {
            Gravar(Pedido.RASCUNHO);
        }

        private void btn_Confirmar_Click(object sender, EventArgs e)
        {
            if (carrinho.ListaItens.Count > 0)
            {
                DialogResult resposta = MessageBox.Show(
                    "Confirmar o pedido de " + carrinho.ValorTotal.ToString("C2") + "?" + Environment.NewLine
                    + "Depois de confirmado, os itens não podem mais ser alterados.",
                    "Confirmar pedido", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resposta != DialogResult.Yes)
                {
                    return;
                }
            }

            Gravar(Pedido.CONFIRMADO);
        }

        private void Gravar(string novoStatus)
        {
            if (carrinho.ListaItens.Count == 0)
            {
                MessageBox.Show("O carrinho está vazio! Escolha pelo menos um produto.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string statusAntes = carrinho.Status;

            try
            {
                carrinho.IdUsuario = Sessao.UsuarioLogado!.IdUsuario;
                carrinho.Usuario = Sessao.UsuarioLogado.Nome_Usuario;
                carrinho.Status = novoStatus;

                PBD.Salvar(carrinho);

                if (novoStatus == Pedido.RASCUNHO)
                {
                    // O rascunho salvo passa a ser o pedido atual
                    Sessao.PedidoAtual = carrinho;
                    MessageBox.Show("Rascunho " + carrinho.Codigo + " salvo!", "Sucesso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Confirmou: o carrinho fica vazio para o próximo pedido
                    Sessao.PedidoAtual = null;
                    MessageBox.Show("Pedido " + carrinho.Codigo + " confirmado! Obrigado :)", "Sucesso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                houveMudanca = false;
                DialogResult = DialogResult.OK;
            }
            catch (OracleException ex)
            {
                carrinho.Status = statusAntes; // não gravou: volta como estava
                MessageBox.Show("Erro no banco Oracle (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Qualquer outro erro inesperado
                carrinho.Status = statusAntes;
                MessageBox.Show(ex.Message, "Não foi possível gravar",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // =================================================================
        // FECHAR SEM SALVAR
        // =================================================================
        private void btn_Fechar_Click(object sender, EventArgs e)
        {
            Close(); // o FormClosing abaixo pergunta se tiver mudanças
        }

        // Roda quando a tela vai fechar (pelo botão "Fechar" ou pelo X da janela)
        private void FrmCarrinho_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (houveMudanca)
            {
                DialogResult resposta = MessageBox.Show(
                    "Você tem mudanças que não foram salvas. Descartar?",
                    "Carrinho", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resposta == DialogResult.No)
                {
                    e.Cancel = true; // cancela o fechamento
                }
            }
        }
    }
}
