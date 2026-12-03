namespace IFFood.Classes
{
    // =====================================================================
    // CLASSE USUARIO
    // Guarda os dados de UMA pessoa cadastrada no sistema.
    // Cada propriedade corresponde a uma coluna da tabela G8_USUARIO.
    // =====================================================================
    public class Usuario
    {
        public int IdUsuario { get; set; } = 0;          // coluna ID_USUARIO (gerada pelo Oracle)
        public string Nome_Usuario { get; set; } = "";   // login (coluna USUARIO)
        public string Senha { get; set; } = "";
        public string Nome { get; set; } = "";
        public string Data_Nasc { get; set; } = "";      // guardada como texto "dd/MM/aaaa"
        public string Email { get; set; } = "";
        public int Adm { get; set; } = 0;                // 0 = cliente, 1 = administrador
        public string Genero { get; set; } = "";
        public byte[]? Foto { get; set; } = null;        // bytes da foto (BLOB em G8_Imagens.IMAGEM, ligada por G8_Imagem_Usuario)

        // Construtor vazio: usado quando vamos preencher os dados aos poucos
        // (por exemplo, quando lemos do banco de dados).
        public Usuario()
        {
        }

        // Construtor completo: usado no cadastro.
        public Usuario(string Nome_Usuario, string Senha, string Nome, string Data_Nasc,
                       string Email, int Adm, string Genero)
        {
            this.Nome_Usuario = Nome_Usuario;
            this.Senha = Senha;
            this.Nome = Nome;
            this.Data_Nasc = Data_Nasc;
            this.Email = Email;
            this.Adm = Adm;
            this.Genero = Genero;
        }

        // Retorna true se o usuário for administrador.
        public bool EhAdm()
        {
            if (Adm == 1)
            {
                return true;
            }
            return false;
        }

        // Texto usado nas listas e na impressão.
        public override string ToString()
        {
            string tipo = "Cliente";
            if (EhAdm())
            {
                tipo = "ADM";
            }
            return Nome_Usuario + " - " + Nome + " (" + tipo + ")";
        }
    }
}
