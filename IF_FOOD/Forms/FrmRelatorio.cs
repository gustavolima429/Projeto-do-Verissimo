using IFFood.Classes;

namespace IFFood
{
    // =====================================================================
    // TELA DE RELATÓRIO
    // Mostra os dados numa ListBox (uma linha da lista por registro).
    // Em cima fica o cabeçalho das colunas e embaixo o total.
    // Não tem impressão: é apenas para VER os dados.
    // Os controles são criados aqui no código (não precisa de Designer).
    // =====================================================================
    public partial class FrmRelatorio : Form
    {
        internal FrmRelatorio(string titulo, string cabecalho, List<string> linhas, string rodape)
        {
            Text = "IF Food - " + titulo;
            Size = new Size(900, 600);
            MinimumSize = new Size(500, 300);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Tema.Fundo;

            // Faixa verde com o título
            Label lbl_Titulo = new Label();
            lbl_Titulo.Text = titulo;
            lbl_Titulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lbl_Titulo.ForeColor = Color.White;
            lbl_Titulo.BackColor = Tema.Verde;
            lbl_Titulo.Dock = DockStyle.Top;
            lbl_Titulo.Height = 50;
            lbl_Titulo.TextAlign = ContentAlignment.MiddleLeft;
            lbl_Titulo.Padding = new Padding(14, 0, 0, 0);

            // Títulos das colunas (fica parado enquanto a lista rola)
            Label lbl_Cabecalho = new Label();
            lbl_Cabecalho.Text = cabecalho;
            lbl_Cabecalho.Font = new Font("Consolas", 10, FontStyle.Bold);
            lbl_Cabecalho.ForeColor = Color.Black;
            lbl_Cabecalho.BackColor = Color.White;
            lbl_Cabecalho.Dock = DockStyle.Top;
            lbl_Cabecalho.Height = 28;
            lbl_Cabecalho.TextAlign = ContentAlignment.MiddleLeft;
            lbl_Cabecalho.Padding = new Padding(8, 0, 0, 0);
            lbl_Cabecalho.Visible = cabecalho != "";

            // Total
            Label lbl_Rodape = new Label();
            lbl_Rodape.Text = rodape;
            lbl_Rodape.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lbl_Rodape.ForeColor = Tema.Texto;
            lbl_Rodape.Dock = DockStyle.Bottom;
            lbl_Rodape.Height = 30;
            lbl_Rodape.TextAlign = ContentAlignment.MiddleLeft;
            lbl_Rodape.Padding = new Padding(8, 0, 0, 0);
            lbl_Rodape.Visible = rodape != "";

            Button btn_Fechar = new Button();
            btn_Fechar.Text = "Fechar";
            btn_Fechar.Dock = DockStyle.Bottom;
            btn_Fechar.Height = 40;
            Tema.Botao(btn_Fechar);
            btn_Fechar.Click += (s, e) => Close();

            // A ListBox com os dados
            ListBox lb_Linhas = new ListBox();
            lb_Linhas.Dock = DockStyle.Fill;
            // Consolas: todas as letras têm a mesma largura, então as colunas ficam alinhadas
            lb_Linhas.Font = new Font("Consolas", 10);
            lb_Linhas.BorderStyle = BorderStyle.None;
            lb_Linhas.HorizontalScrollbar = true;
            lb_Linhas.IntegralHeight = false;

            foreach (string linha in linhas)
            {
                lb_Linhas.Items.Add(linha);
            }

            // O Fill vai primeiro (fica por baixo); depois as bordas
            Controls.Add(lb_Linhas);
            Controls.Add(lbl_Cabecalho);
            Controls.Add(lbl_Titulo);
            Controls.Add(lbl_Rodape);
            Controls.Add(btn_Fechar);

            CancelButton = btn_Fechar; // ESC fecha
        }
    }
}
