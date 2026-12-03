namespace IFFood.Classes
{
    // =====================================================================
    // CLASSE TEMA
    // Cores e estilo (paleta verde do IFSP Birigui) para o menu
    // e os botões. Para usar numa tela:  Tema.AplicarMenu(menuPrincipal);
    // =====================================================================
    internal static class Tema
    {
        public static readonly Color Verde = Color.FromArgb(47, 158, 65);           // verde IFSP (cor principal)
        public static readonly Color VerdeEscuro = Color.FromArgb(30, 115, 45);     // hover / selecionado
        public static readonly Color VerdeClaro = Color.FromArgb(226, 243, 229);    // fundos suaves
        public static readonly Color VerdeProfundo = Color.FromArgb(25, 43, 31);    // tom do papel de parede
        public static readonly Color Vermelho = Color.FromArgb(205, 25, 30);        // vermelho do IF (só para ações de remover)
        public static readonly Color Cobre = Color.FromArgb(196, 106, 40);          // destaque (preços, totais) - combina com os desenhos do fundo
        public static readonly Color Texto = Color.Black;                            // texto preto
        public static readonly Color TextoSuave = Color.Black;                       // textos de apoio (também preto)
        public static readonly Color Fundo = Color.FromArgb(243, 247, 244);         // branco com um toque de verde
        public static readonly Color Borda = Color.FromArgb(208, 220, 211);         // contornos suaves

        // Imagens embutidas no programa (Resources\Fundo.jpg e Logo sem fundo)
        private static Image? _fundo;
        private static Image? _logoSemFundo;
        public static Image ImagemFundo => _fundo ??= Carregar("IFFood.Fundo.jpg");
        public static Image LogoSemFundo => _logoSemFundo ??= Carregar("IFFood.LogoSemFundo.png");

        private static Image Carregar(string nome)
        {
            using Stream st = typeof(Tema).Assembly.GetManifestResourceStream(nome)!;
            using Image img = Image.FromStream(st);
            return new Bitmap(img);   // cópia, para o Stream poder ser fechado
        }

        // Usa o papel de parede como fundo da janela (recortado para preencher sem distorcer)
        public static void PapelDeParede(Form f)
        {
            void Montar()
            {
                if (f.ClientSize.Width < 10 || f.ClientSize.Height < 10) return;
                Image src = ImagemFundo;
                float escala = Math.Max((float)f.ClientSize.Width / src.Width, (float)f.ClientSize.Height / src.Height);
                int w = (int)Math.Ceiling(src.Width * escala), h = (int)Math.Ceiling(src.Height * escala);
                Bitmap bmp = new Bitmap(f.ClientSize.Width, f.ClientSize.Height);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.DrawImage(src, (bmp.Width - w) / 2, (bmp.Height - h) / 2, w, h);
                }
                Image? antiga = f.BackgroundImage;
                f.BackgroundImage = bmp;
                f.BackgroundImageLayout = ImageLayout.None;
                antiga?.Dispose();
            }

            f.BackColor = VerdeProfundo;
            f.SizeChanged += (s, e) => Montar();
            Montar();
        }

        // =================================================================
        // ESTILO GERAL DE UMA JANELA
        // Chame  Tema.AplicarJanela(this);  logo depois do InitializeComponent().
        // Pinta botões, listas, caixas de grupo e textos de forma padronizada.
        // =================================================================
        private static readonly HashSet<string> Primarios = new HashSet<string>
        {
            "btn_Entrar", "btn_ConfirmarCadastro", "btn_Escolher", "btn_Confirmar", "btn_ColocarNoCarrinho",
            "btn_Salvar", "btn_Finalizar", "btn_AbrirNoCarrinho", "btn_FecharPerfil"
        };

        private static readonly HashSet<string> Perigo = new HashSet<string>
        {
            "btn_RemoverItem", "btn_RemoverFoto"
        };

        public static void AplicarJanela(Form f, bool cartoesBrancos = false)
        {
            if (!cartoesBrancos) f.BackColor = Fundo;
            Estilizar(f.Controls, cartoesBrancos);
        }

        private static void Estilizar(Control.ControlCollection controles, bool cartoesBrancos)
        {
            foreach (Control c in controles)
            {
                // Fonte e cor "explícitas": assim nenhum controle herda o negrito/verde da caixa de grupo
                c.Font = new Font(c.Font, c.Font.Style);
                if (!(c is GroupBox) && c.ForeColor == SystemColors.ControlText) c.ForeColor = Texto;

                switch (c)
                {
                    case Button b:
                        if (Primarios.Contains(b.Name)) Botao(b);
                        else if (Perigo.Contains(b.Name)) BotaoPerigo(b);
                        else BotaoSecundario(b);
                        break;
                    case ListBox lb:
                        Lista(lb);
                        break;
                    case GroupBox gb:
                        Estilizar(gb.Controls, cartoesBrancos);   // primeiro os filhos...
                        gb.ForeColor = Texto;               // ...depois a própria caixa
                        gb.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                        if (cartoesBrancos) gb.BackColor = Color.White;
                        break;
                    case Label l:
                        if (l.ForeColor == Color.DimGray) l.ForeColor = TextoSuave;
                        break;
                    case TextBox tb:
                        tb.BackColor = Color.White;
                        break;
                    case ComboBox cb:
                        cb.FlatStyle = FlatStyle.Flat;
                        cb.BackColor = Color.White;
                        break;
                    case NumericUpDown nud:
                        nud.BackColor = Color.White;
                        break;
                    case Panel p:
                        Estilizar(p.Controls, cartoesBrancos);
                        break;
                }
            }
        }

        // Faixa verde de título no topo da janela
        public static void Faixa(Label l)
        {
            l.AutoSize = false;
            l.BackColor = Verde;
            l.ForeColor = Color.White;
            l.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            l.TextAlign = ContentAlignment.MiddleLeft;
            l.Padding = new Padding(18, 0, 0, 0);
        }

        // Caixinha de destaque (totais): fundo verde clarinho, letra verde escura
        public static void Destaque(Label l)
        {
            l.BackColor = VerdeClaro;
            l.ForeColor = Texto;
            l.TextAlign = ContentAlignment.MiddleLeft;
            l.Padding = new Padding(12, 0, 0, 0);
        }

        // ListBox com linhas zebradas e seleção verde
        public static void Lista(ListBox lb)
        {
            lb.DrawMode = DrawMode.OwnerDrawFixed;
            lb.ItemHeight = 28;
            lb.BackColor = Color.White;
            lb.BorderStyle = BorderStyle.FixedSingle;
            lb.DrawItem += (s, e) =>
            {
                if (e.Index < 0) return;
                ListBox box = (ListBox)s!;
                bool sel = (e.State & DrawItemState.Selected) == DrawItemState.Selected
                           && box.SelectionMode != SelectionMode.None;
                Color fundo = sel ? VerdeClaro : (e.Index % 2 == 0 ? Color.White : Color.FromArgb(247, 250, 248));
                using (SolidBrush br = new SolidBrush(fundo))
                    e.Graphics.FillRectangle(br, e.Bounds);
                if (sel)
                {
                    using SolidBrush barra = new SolidBrush(Verde);
                    e.Graphics.FillRectangle(barra, e.Bounds.X, e.Bounds.Y, 4, e.Bounds.Height);
                }
                string texto = Convert.ToString(box.Items[e.Index]) ?? "";
                TextRenderer.DrawText(e.Graphics, texto, box.Font,
                    new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height),
                    Texto,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix);
            };
        }

        // Deixa o MenuStrip verde, com letras brancas e menus suspensos brancos
        public static void AplicarMenu(MenuStrip menu)
        {
            menu.Renderer = new RenderizadorMenu();
            menu.BackColor = Verde;
            menu.ForeColor = Color.White;
            menu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            menu.Padding = new Padding(10, 6, 10, 6);

            foreach (ToolStripItem item in menu.Items)
            {
                AplicarFonte(item);
            }
        }

        // Fonte maior nos itens (e nos sub-itens, de forma recursiva)
        private static void AplicarFonte(ToolStripItem item)
        {
            if (item is ToolStripMenuItem mi)
            {
                if (mi.Owner is MenuStrip)
                {
                    mi.Padding = new Padding(10, 4, 10, 4);
                }
                else
                {
                    mi.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
                    mi.Padding = new Padding(0, 6, 0, 6);
                }

                foreach (ToolStripItem filho in mi.DropDownItems)
                {
                    AplicarFonte(filho);
                }
            }
        }

        // Menu verde sem mexer no tamanho (usado na tela de acesso, que tem layout apertado)
        public static void AplicarMenuCompacto(MenuStrip menu)
        {
            menu.Renderer = new RenderizadorMenu();
            menu.BackColor = Verde;
            menu.ForeColor = Color.White;
        }

        // Botão principal: verde cheio
        public static void Botao(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Verde;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.MouseOverBackColor = VerdeEscuro;
            b.FlatAppearance.MouseDownBackColor = VerdeEscuro;
        }

        // Botão secundário: branco com contorno verde
        public static void BotaoSecundario(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Verde;
            b.BackColor = Color.White;
            b.ForeColor = Texto;
            b.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.MouseOverBackColor = VerdeClaro;
            b.FlatAppearance.MouseDownBackColor = VerdeClaro;
        }

        // Botão de remover: branco com contorno vermelho (vermelho do IF)
        public static void BotaoPerigo(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = Vermelho;
            b.BackColor = Color.White;
            b.ForeColor = Vermelho;
            b.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(253, 235, 236);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(253, 235, 236);
        }
    }

    // Tabela de cores usada pelo menu
    internal class CoresMenu : ProfessionalColorTable
    {
        public CoresMenu()
        {
            UseSystemColors = false;
        }

        // Barra do menu
        public override Color MenuStripGradientBegin { get { return Tema.Verde; } }
        public override Color MenuStripGradientEnd { get { return Tema.Verde; } }

        // Item da BARRA (Perfil, Ver Carrinho, ADM) ao passar o mouse / abrir
        public override Color MenuItemSelectedGradientBegin { get { return Tema.VerdeEscuro; } }
        public override Color MenuItemSelectedGradientEnd { get { return Tema.VerdeEscuro; } }
        public override Color MenuItemPressedGradientBegin { get { return Tema.VerdeEscuro; } }
        public override Color MenuItemPressedGradientMiddle { get { return Tema.VerdeEscuro; } }
        public override Color MenuItemPressedGradientEnd { get { return Tema.VerdeEscuro; } }
        public override Color MenuItemBorder { get { return Tema.VerdeEscuro; } }

        // Item de dentro do menu suspenso ao passar o mouse
        public override Color MenuItemSelected { get { return Tema.VerdeClaro; } }

        // Menu suspenso branco, sem a faixa cinza do lado esquerdo
        public override Color ToolStripDropDownBackground { get { return Color.White; } }
        public override Color ImageMarginGradientBegin { get { return Color.White; } }
        public override Color ImageMarginGradientMiddle { get { return Color.White; } }
        public override Color ImageMarginGradientEnd { get { return Color.White; } }
        public override Color MenuBorder { get { return Tema.Borda; } }
        public override Color SeparatorDark { get { return Color.FromArgb(225, 225, 225); } }
        public override Color SeparatorLight { get { return Color.White; } }
    }

    // Desenha o menu com as cores acima e escolhe a cor da letra
    internal class RenderizadorMenu : ToolStripProfessionalRenderer
    {
        public RenderizadorMenu() : base(new CoresMenu())
        {
            RoundedEdges = false;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e.Item.Owner is MenuStrip)
            {
                e.TextColor = Color.White;        // letras brancas na barra verde
            }
            else if (e.Item.Enabled)
            {
                e.TextColor = Tema.Texto;         // letras escuras no menu branco
            }
            base.OnRenderItemText(e);
        }
    }
}
