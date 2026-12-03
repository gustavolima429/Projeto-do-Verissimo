using IFFood.Classes;
using IFFood.Classes.BD;

namespace IFFood
{
    // =====================================================================
    // TELA HISTÓRICO GERAL DE PEDIDOS (menu ADM)
    // Mostra os pedidos de TODOS os usuários, do mais recente para o mais
    // antigo, cada um com seus itens. Dá para filtrar por situação e por
    // cliente. Os controles são criados aqui no código (sem Designer).
    //
    // O total em dinheiro NÃO conta os RASCUNHOS (carrinhos ainda não
    // confirmados), só os pedidos CONFIRMADOS e FINALIZADOS.
    // =====================================================================
    public partial class FrmHistoricoGeral : Form
    {
        const string TODOS = "Todos";

        List<Pedido> pedidos = new List<Pedido>();

        ComboBox cmb_Status = new ComboBox();
        ComboBox cmb_Cliente = new ComboBox();
        ListBox lb_Linhas = new ListBox();
        Label lbl_Rodape = new Label();

        public FrmHistoricoGeral()
        {
            Text = "IF Food - Histórico Geral de Pedidos";
            Size = new Size(900, 650);
            MinimumSize = new Size(600, 350);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Tema.Fundo;

            // Faixa verde com o título
            Label lbl_Titulo = new Label();
            lbl_Titulo.Text = "Histórico Geral de Pedidos";
            lbl_Titulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lbl_Titulo.ForeColor = Color.White;
            lbl_Titulo.BackColor = Tema.Verde;
            lbl_Titulo.Dock = DockStyle.Top;
            lbl_Titulo.Height = 50;
            lbl_Titulo.TextAlign = ContentAlignment.MiddleLeft;
            lbl_Titulo.Padding = new Padding(14, 0, 0, 0);

            // Barra dos filtros
            Panel pn_Filtros = new Panel();
            pn_Filtros.Dock = DockStyle.Top;
            pn_Filtros.Height = 44;
            pn_Filtros.BackColor = Color.White;

            Label lbl_Status = new Label();
            lbl_Status.Text = "Situação:";
            lbl_Status.AutoSize = true;
            lbl_Status.ForeColor = Tema.Texto;
            lbl_Status.Location = new Point(12, 14);

            cmb_Status.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_Status.Items.AddRange(new object[] { TODOS, Pedido.CONFIRMADO, Pedido.FINALIZADO, Pedido.RASCUNHO });
            cmb_Status.SelectedIndex = 0;
            cmb_Status.Location = new Point(75, 10);
            cmb_Status.Width = 140;
            cmb_Status.SelectedIndexChanged += (s, e) => Filtrar();

            Label lbl_Cliente = new Label();
            lbl_Cliente.Text = "Cliente:";
            lbl_Cliente.AutoSize = true;
            lbl_Cliente.ForeColor = Tema.Texto;
            lbl_Cliente.Location = new Point(240, 14);

            cmb_Cliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb_Cliente.Location = new Point(295, 10);
            cmb_Cliente.Width = 200;
            cmb_Cliente.SelectedIndexChanged += (s, e) => Filtrar();

            pn_Filtros.Controls.Add(lbl_Status);
            pn_Filtros.Controls.Add(cmb_Status);
            pn_Filtros.Controls.Add(lbl_Cliente);
            pn_Filtros.Controls.Add(cmb_Cliente);

            // Total
            lbl_Rodape.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lbl_Rodape.ForeColor = Tema.Texto;
            lbl_Rodape.Dock = DockStyle.Bottom;
            lbl_Rodape.Height = 30;
            lbl_Rodape.TextAlign = ContentAlignment.MiddleLeft;
            lbl_Rodape.Padding = new Padding(8, 0, 0, 0);

            Button btn_Fechar = new Button();
            btn_Fechar.Text = "Fechar";
            btn_Fechar.Dock = DockStyle.Bottom;
            btn_Fechar.Height = 40;
            Tema.Botao(btn_Fechar);
            btn_Fechar.Click += (s, e) => Close();

            // A lista (Consolas: as colunas ficam alinhadas)
            lb_Linhas.Dock = DockStyle.Fill;
            lb_Linhas.Font = new Font("Consolas", 10);
            lb_Linhas.BorderStyle = BorderStyle.None;
            lb_Linhas.HorizontalScrollbar = true;
            lb_Linhas.IntegralHeight = false;
            lb_Linhas.SelectionMode = SelectionMode.None;

            // O Fill vai primeiro (fica por baixo); depois as bordas
            Controls.Add(lb_Linhas);
            Controls.Add(pn_Filtros);
            Controls.Add(lbl_Titulo);
            Controls.Add(lbl_Rodape);
            Controls.Add(btn_Fechar);

            CancelButton = btn_Fechar; // ESC fecha

            Load += FrmHistoricoGeral_Load;
        }

        private void FrmHistoricoGeral_Load(object? sender, EventArgs e)
        {
            try
            {
                PedidoBD PBD = new PedidoBD();
                pedidos = PBD.ListarTodos(); // já vem do mais recente ao mais antigo
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Erro ao carregar os pedidos (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Lista de clientes que têm pedido (sem repetir, em ordem alfabética)
            List<string> clientes = new List<string>();
            foreach (Pedido p in pedidos)
            {
                if (!clientes.Contains(p.Usuario))
                {
                    clientes.Add(p.Usuario);
                }
            }
            clientes.Sort();

            cmb_Cliente.Items.Add(TODOS);
            foreach (string c in clientes)
            {
                cmb_Cliente.Items.Add(c);
            }
            cmb_Cliente.SelectedIndex = 0; // dispara o Filtrar()
        }

        // Monta a lista na tela conforme os filtros escolhidos
        private void Filtrar()
        {
            string status = cmb_Status.Text;
            string cliente = cmb_Cliente.Text;

            lb_Linhas.BeginUpdate();
            lb_Linhas.Items.Clear();

            int qtdePedidos = 0;
            double totalVendido = 0;

            foreach (Pedido p in pedidos)
            {
                if (status != TODOS && p.Status != status)
                {
                    continue;
                }
                if (cliente != TODOS && cliente != "" && p.Usuario != cliente)
                {
                    continue;
                }

                qtdePedidos++;
                if (p.Status != Pedido.RASCUNHO)
                {
                    totalVendido = totalVendido + p.ValorTotal;
                }

                // Linha do pedido: código | data | cliente | situação | total
                lb_Linhas.Items.Add("".PadRight(76, '='));
                lb_Linhas.Items.Add(Impressao.Coluna(p.Codigo, 10)
                                    + Impressao.Coluna(p.DataPedido.ToString("dd/MM/yyyy HH:mm"), 18)
                                    + Impressao.Coluna("Cliente: " + p.Usuario, 26)
                                    + Impressao.Coluna(p.Status, 11)
                                    + p.ValorTotal.ToString("C2").PadLeft(11));

                // Itens do pedido (com recuo de 4 espaços)
                foreach (ItemPedido item in p.ListaItens)
                {
                    lb_Linhas.Items.Add("    "
                                        + Impressao.Coluna(item.Prod.Nome, 31)
                                        + Impressao.Coluna(item.Prod.Categoria, 8)
                                        + (item.Qtde + "x").PadLeft(5)
                                        + item.Preco_Unitario.ToString("C2").PadLeft(12)
                                        + item.Valor().ToString("C2").PadLeft(13));
                }
            }

            lb_Linhas.EndUpdate();

            if (qtdePedidos == 0)
            {
                lbl_Rodape.Text = "Nenhum pedido encontrado com esses filtros.";
            }
            else
            {
                lbl_Rodape.Text = "Pedidos exibidos: " + qtdePedidos
                                  + "   |   Valor (sem rascunhos): " + totalVendido.ToString("C2");
            }
        }
    }
}
