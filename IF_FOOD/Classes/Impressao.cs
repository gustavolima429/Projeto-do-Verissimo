namespace IFFood.Classes
{
    // =====================================================================
    // CLASSE IMPRESSAO
    // Agora NÃO imprime nada em impressora: só MOSTRA as linhas de texto
    // em uma ListBox (tela FrmRelatorio).
    // Usamos a MESMA classe para produtos, usuários e pedidos.
    //
    // Como usar:
    //     List<string> linhas = new List<string>();
    //     linhas.Add("primeira linha");
    //     linhas.Add("segunda linha");
    //     Impressao imp = new Impressao("Título do relatório", linhas);
    //     imp.MostrarVisualizacao();
    // =====================================================================
    internal class Impressao
    {
        string titulo;
        List<string> linhas;

        // Texto fixo em cima da lista (títulos das colunas) e embaixo (totais)
        public string Cabecalho = "";
        public string Rodape = "";

        public Impressao(string titulo, List<string> linhas)
        {
            this.titulo = titulo;
            this.linhas = linhas;
        }

        // Ajuda a montar colunas alinhadas no relatório:
        // corta o texto se for maior que a largura e completa com espaços se for menor.
        // Ex.: Coluna("Ana", 6) -> "Ana   "      Coluna("Fernanda", 6) -> "Fernan"
        // É "static": chamamos direto pela classe, sem "new": Impressao.Coluna(...)
        public static string Coluna(string texto, int largura)
        {
            if (texto.Length > largura)
            {
                texto = texto.Substring(0, largura);
            }
            return texto.PadRight(largura);
        }

        // Abre a tela com a ListBox mostrando as linhas
        public void MostrarVisualizacao()
        {
            FrmRelatorio tela = new FrmRelatorio(titulo, Cabecalho, linhas, Rodape);
            tela.ShowDialog();
        }
    }
}
