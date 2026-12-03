using IFFood.Classes;
using IFFood.Classes.BD;

namespace IFFood
{
    // =====================================================================
    // TELA EDITAR PERFIL
    // Permite trocar a FOTO (com OpenFileDialog) e o NOME.
    // A foto é guardada DENTRO do banco (BLOB), não depende mais do arquivo no PC.
    //
    // IMPORTANTE: enquanto a pessoa mexe na tela, NADA é gravado.
    // As mudanças ficam só em variáveis desta tela. O banco só é
    // alterado quando ela clica em "Salvar". Se clicar em "Cancelar",
    // tudo é descartado. (No carrinho, no Passo 8, vamos usar essa mesma ideia.)
    // =====================================================================
    public partial class FrmEditarPerfil : Form
    {
        UsuarioBD UBD = new UsuarioBD();

        byte[]? fotoBytes = null;  // foto que aparece agora na tela
        string nomeFoto = "";      // nome do arquivo escolhido (vai para a coluna URL)
        bool fotoMudou = false;    // a pessoa escolheu ou removeu a foto?

        public FrmEditarPerfil()
        {
            InitializeComponent();
            Tema.AplicarJanela(this);
        }

        private void FrmEditarPerfil_Load(object sender, EventArgs e)
        {
            Usuario u = Sessao.UsuarioLogado!;

            // Preenche a tela com os dados atuais
            lbl_Usuario.Text = "Usuário: " + u.Nome_Usuario + " (não pode ser alterado)";
            tb_Nome.Text = u.Nome;

            fotoBytes = u.Foto;
            FrmPrincipal.CarregarFoto(pb_Foto, fotoBytes); // reaproveita o método da tela principal
        }

        // =================================================================
        // FOTO
        // =================================================================
        private void btn_EscolherFoto_Click(object sender, EventArgs e)
        {
            // Configura a janela de "Abrir arquivo" do Windows
            ofd_Foto.Title = "Escolha a sua foto de perfil";
            ofd_Foto.Filter = "Imagens|*.png;*.jpg;*.jpeg;*.bmp;*.gif";
            ofd_Foto.FileName = "";

            // ShowDialog devolve OK só se a pessoa escolheu um arquivo
            if (ofd_Foto.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    fotoBytes = ImagemUtil.ArquivoParaBytes(ofd_Foto.FileName); // lê e reduz a foto
                    nomeFoto = Path.GetFileName(ofd_Foto.FileName);
                    fotoMudou = true;
                    FrmPrincipal.CarregarFoto(pb_Foto, fotoBytes); // só mostra, ainda NÃO salva
                }
                catch (Exception ex) when (ex is OutOfMemoryException || ex is ArgumentException || ex is IOException)
                {
                    MessageBox.Show("Esse arquivo não é uma imagem válida: " + ex.Message, "Aviso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btn_RemoverFoto_Click(object sender, EventArgs e)
        {
            fotoBytes = null;
            nomeFoto = "";
            fotoMudou = true;
            FrmPrincipal.CarregarFoto(pb_Foto, null); // mostra a foto padrão
        }

        // =================================================================
        // SALVAR / CANCELAR
        // =================================================================
        private void btn_Salvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_Nome.Text))
            {
                MessageBox.Show("O nome não pode ficar vazio!", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Usuario atual = Sessao.UsuarioLogado!;

            try
            {
                // 1) Qual foto o usuário terá depois de salvar?
                //    Se não mexeu, continua a mesma; se mexeu, é a que está na tela.
                byte[]? fotoFinal = atual.Foto;
                if (fotoMudou)
                {
                    fotoFinal = fotoBytes;
                }

                // 2) Monta uma CÓPIA do usuário com os dados novos.
                //    O usuário da Sessao só é trocado se o banco gravar sem erro.
                Usuario copia = new Usuario(atual.Nome_Usuario, atual.Senha, tb_Nome.Text.Trim(),
                                            atual.Data_Nasc, atual.Email, atual.Adm, atual.Genero);
                copia.IdUsuario = atual.IdUsuario; // o UPDATE acha a linha pelo ID
                copia.Foto = fotoFinal;

                // 3) Grava no banco: o nome na G8_USUARIO e,
                //    se a foto mudou, a foto (BLOB) na G8_IMAGENS / G8_IMAGEM_USUARIO
                UBD.Atualizar(copia);

                if (fotoMudou)
                {
                    UBD.SalvarFoto(copia, fotoFinal, nomeFoto);
                }

                // 4) Deu certo: agora sim a Sessao passa a ter os dados novos
                Sessao.Entrar(copia);

                MessageBox.Show("Perfil atualizado!", "Sucesso",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK; // avisa a tela principal que salvou (e fecha esta)
            }
            catch (OracleException ex)
            {
                MessageBox.Show("Erro no banco Oracle (" + ex.Number + "): " + ex.Message,
                                "Erro de Banco", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            // Não grava nada: só fecha. A Sessao continua com os dados antigos.
            DialogResult = DialogResult.Cancel;
        }
    }
}
