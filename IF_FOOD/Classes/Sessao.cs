namespace IFFood.Classes
{
    // =====================================================================
    // CLASSE SESSAO
    // É "static": existe só UMA no programa inteiro e não precisa de "new".
    // Serve para qualquer tela saber QUEM está logado e qual é o
    // pedido atual (o carrinho).
    //
    // Exemplo de uso em qualquer Form:
    //     lbl_Nome.Text = Sessao.UsuarioLogado.Nome;
    // =====================================================================
    internal static class Sessao
    {
        // Usuário que fez login. Fica vazio (null) quando ninguém está logado.
        public static Usuario? UsuarioLogado = null;

        // Pedido que está no carrinho agora (Passo 8).
        // null = ainda não foi carregado (a tela principal busca no banco).
        public static Pedido? PedidoAtual = null;

        // Chamado no login
        public static void Entrar(Usuario u)
        {
            UsuarioLogado = u;
        }

        // Chamado no "Sair"
        public static void Sair()
        {
            UsuarioLogado = null;
            PedidoAtual = null;
        }
    }
}
