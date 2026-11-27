namespace YMH219_NotepadApp;

/// <summary>Açık/Koyu tema renkleri ve temayı denetimlere uygulayan yardımcı sınıf.</summary>
public static class Tema
{
    public static bool Koyu { get; set; }

    private static Color C(int r, int g, int b) => Color.FromArgb(r, g, b);

    public static Color Zemin => Koyu ? C(30, 30, 34) : Color.White;
    public static Color Yan => Koyu ? C(37, 37, 43) : C(243, 243, 246);
    public static Color Kart => Koyu ? C(43, 43, 50) : Color.White;
    public static Color KartSecili => Koyu ? C(58, 62, 90) : C(228, 236, 255);
    public static Color Yazi => Koyu ? C(235, 235, 240) : C(30, 30, 35);
    public static Color Soluk => Koyu ? C(150, 150, 160) : C(110, 110, 120);
    public static Color Vurgu => C(79, 110, 255);
    public static Color Ayrac => Koyu ? C(60, 60, 68) : C(224, 224, 230);
    public static Color Rozet => Koyu ? C(64, 64, 76) : C(236, 236, 242);

    /// <summary>Denetimin ve alt denetimlerinin renklerini geçerli temaya göre ayarlar.
    /// Tag = "yan" kenar paneli, "kart" kart listesi, diğerleri editör zemini rengini alır.</summary>
    public static void Uygula(Control kok)
    {
        kok.BackColor = (kok.Tag as string) switch
        {
            "yan" => Yan,
            "kart" => Kart,
            _ => Zemin,
        };
        kok.ForeColor = Yazi;

        if (kok is ToolStrip ts)
        {
            ts.BackColor = Yan;
            ts.Renderer = new ToolStripProfessionalRenderer(new TemaRenkleri()) { RoundedEdges = false };
            foreach (ToolStripItem item in ts.Items)
            {
                item.ForeColor = Yazi;
                if (item is ToolStripComboBox cb)
                {
                    cb.ComboBox.FlatStyle = FlatStyle.Flat;
                    cb.BackColor = Kart;
                    cb.ForeColor = Yazi;
                }
            }
        }

        if (kok is ComboBox combo) combo.FlatStyle = FlatStyle.Flat;

        foreach (Control c in kok.Controls) Uygula(c);
    }

    private sealed class TemaRenkleri : ProfessionalColorTable
    {
        private static Color Vurgulu => Koyu ? Color.FromArgb(62, 66, 96) : Color.FromArgb(214, 224, 255);
        public override Color ToolStripGradientBegin => Yan;
        public override Color ToolStripGradientMiddle => Yan;
        public override Color ToolStripGradientEnd => Yan;
        public override Color ToolStripBorder => Ayrac;
        public override Color ButtonSelectedGradientBegin => Vurgulu;
        public override Color ButtonSelectedGradientMiddle => Vurgulu;
        public override Color ButtonSelectedGradientEnd => Vurgulu;
        public override Color ButtonSelectedHighlight => Vurgulu;
        public override Color ButtonSelectedBorder => Tema.Vurgu;
        public override Color ButtonPressedGradientBegin => Vurgulu;
        public override Color ButtonPressedGradientMiddle => Vurgulu;
        public override Color ButtonPressedGradientEnd => Vurgulu;
        public override Color ButtonPressedBorder => Tema.Vurgu;
        public override Color ButtonCheckedGradientBegin => Vurgulu;
        public override Color ButtonCheckedGradientMiddle => Vurgulu;
        public override Color ButtonCheckedGradientEnd => Vurgulu;
        public override Color SeparatorDark => Ayrac;
        public override Color SeparatorLight => Ayrac;
    }
}
