namespace IFFood
{
    internal static class Program
    {
        // Ponto de entrada do programa.
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Confere (e cria, se faltar) as tabelas de pedido no banco.
            IFFood.Classes.BD.BancoSetup.GarantirTabelas();

            // O programa SEMPRE começa pela tela de Login/Cadastro.
            Application.Run(new FrmAcesso());
        }
    }
}
