using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace IFFood.Classes
{
    // =====================================================================
    // CLASSE IMAGEMUTIL
    // Converte entre ARQUIVO/IMAGEM e BYTES (o que o BLOB do Oracle guarda).
    // Ao guardar, a foto é reduzida (no máximo 800 x 800) e salva como JPEG,
    // para o banco não ficar pesado.
    // =====================================================================
    internal static class ImagemUtil
    {
        private const int LadoMaximo = 800;

        // Lê o arquivo escolhido e devolve os bytes (JPEG já reduzido)
        public static byte[] ArquivoParaBytes(string caminho)
        {
            using Image original = Image.FromFile(caminho);

            // Calcula o novo tamanho sem distorcer e sem aumentar a foto
            double escala = Math.Min(1.0, (double)LadoMaximo / Math.Max(original.Width, original.Height));
            int largura = Math.Max(1, (int)(original.Width * escala));
            int altura = Math.Max(1, (int)(original.Height * escala));

            using Bitmap reduzida = new Bitmap(largura, altura);
            using (Graphics g = Graphics.FromImage(reduzida))
            {
                g.Clear(Color.White); // PNG transparente não vira fundo preto
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(original, 0, 0, largura, altura);
            }

            using MemoryStream ms = new MemoryStream();
            reduzida.Save(ms, ImageFormat.Jpeg);
            return ms.ToArray();
        }

        // Transforma os bytes do banco em uma Image para mostrar num PictureBox
        public static Image BytesParaImagem(byte[] bytes)
        {
            using MemoryStream ms = new MemoryStream(bytes);
            using Image img = Image.FromStream(ms);
            return new Bitmap(img); // cópia, para o MemoryStream poder ser fechado
        }
    }
}
