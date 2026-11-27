namespace YMH219_NotepadApp;

public class Form1 : Form
{
    private readonly NotDeposu _depo = new();
    private Not? _seciliNot;
    private bool _degisti;
    private bool _yukleniyor;

    private readonly TextBox _txtAra = new() { PlaceholderText = "Ara...", Dock = DockStyle.Top };
    private readonly ListBox _liste = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly TextBox _txtBaslik = new() { PlaceholderText = "Başlık", Dock = DockStyle.Top, Font = new Font("Segoe UI", 12f, FontStyle.Bold) };
    private readonly TextBox _txtIcerik = new() { Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11f), AcceptsReturn = true };
    private readonly Label _lblTarih = new() { Dock = DockStyle.Bottom, Height = 22, ForeColor = Color.DimGray };
    private readonly StatusStrip _durum = new();
    private readonly ToolStripStatusLabel _lblDurum = new("Hazır");
    private readonly System.Windows.Forms.Timer _otoKayit = new() { Interval = 5000 };

    public Form1()
    {
        Text = "Not Defteri - YMH219";
        Width = 900; Height = 600; MinimumSize = new Size(640, 400);
        StartPosition = FormStartPosition.CenterScreen;

        var araclar = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };
        araclar.Items.Add(Dugme("Yeni Not", (_, _) => YeniNot()));
        araclar.Items.Add(Dugme("Kaydet", (_, _) => NotuKaydet()));
        araclar.Items.Add(Dugme("Sil", (_, _) => NotuSil()));
        araclar.Items.Add(Dugme("TXT Olarak Dışa Aktar", (_, _) => DisaAktar()));

        var sol = new Panel { Dock = DockStyle.Left, Width = 250 };
        sol.Controls.Add(_liste);
        sol.Controls.Add(_txtAra);

        var sag = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 0, 0, 0) };
        sag.Controls.Add(_txtIcerik);
        sag.Controls.Add(_lblTarih);
        sag.Controls.Add(_txtBaslik);

        _durum.Items.Add(_lblDurum);

        Controls.Add(sag);
        Controls.Add(sol);
        Controls.Add(araclar);
        Controls.Add(_durum);

        _txtAra.TextChanged += (_, _) => ListeyiYenile();
        _liste.SelectedIndexChanged += (_, _) => SecimDegisti();
        _txtBaslik.TextChanged += (_, _) => Degisti();
        _txtIcerik.TextChanged += (_, _) => Degisti();
        _otoKayit.Tick += (_, _) => { if (_degisti && _seciliNot != null) NotuKaydet(sessiz: true); };
        FormClosing += (_, _) => { if (_degisti && _seciliNot != null) NotuKaydet(sessiz: true); };

        Load += (_, _) => Baslat();
    }

    private static ToolStripButton Dugme(string metin, EventHandler tikla)
    {
        var d = new ToolStripButton(metin) { DisplayStyle = ToolStripItemDisplayStyle.Text };
        d.Click += tikla;
        return d;
    }

    private void Baslat()
    {
        _depo.Yukle(); // açılışta otomatik yükleme
        if (_depo.Uyari != null) MessageBox.Show(_depo.Uyari, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        ListeyiYenile();
        if (_liste.Items.Count > 0) _liste.SelectedIndex = 0; else EditoruDoldur(null);
        _otoKayit.Start();
        Durum($"{_depo.Notlar.Count} not yüklendi.");
    }

    private void ListeyiYenile()
    {
        _yukleniyor = true;
        var secili = _seciliNot;
        _liste.BeginUpdate();
        _liste.Items.Clear();
        foreach (var n in _depo.Ara(_txtAra.Text).OrderByDescending(n => n.DuzenlemeTarihi))
            _liste.Items.Add(n);
        if (secili != null && _liste.Items.Contains(secili)) _liste.SelectedItem = secili;
        _liste.EndUpdate();
        _yukleniyor = false;
    }

    private void SecimDegisti()
    {
        if (_yukleniyor) return;
        if (_degisti && _seciliNot != null) NotuKaydet(sessiz: true);
        EditoruDoldur(_liste.SelectedItem as Not);
    }

    private void EditoruDoldur(Not? not)
    {
        _yukleniyor = true;
        _seciliNot = not;
        _txtBaslik.Text = not?.Baslik ?? "";
        _txtIcerik.Text = not?.Icerik ?? "";
        _txtBaslik.Enabled = _txtIcerik.Enabled = not != null;
        _lblTarih.Text = not == null ? "Bir not seçin veya 'Yeni Not' oluşturun."
            : $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}    Son düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        _degisti = false;
        _yukleniyor = false;
    }

    private void Degisti()
    {
        if (!_yukleniyor && _seciliNot != null) { _degisti = true; Durum("Kaydedilmemiş değişiklik var..."); }
    }

    private void YeniNot()
    {
        if (_degisti && _seciliNot != null) NotuKaydet(sessiz: true);
        _txtAra.Clear();
        var not = _depo.Ekle("Yeni Not", "");
        ListeyiYenile();
        _liste.SelectedItem = not;
        _depo.Kaydet();
        _txtBaslik.Focus();
        _txtBaslik.SelectAll();
        Durum("Yeni not oluşturuldu.");
    }

    private void NotuKaydet(bool sessiz = false)
    {
        if (_seciliNot == null) return;
        string baslik = _txtBaslik.Text.Trim();
        if (baslik.Length == 0) baslik = "(Başlıksız)";
        _depo.Guncelle(_seciliNot, baslik, _txtIcerik.Text);
        string? hata = _depo.Kaydet();
        if (hata != null)
        {
            Durum("Kaydedilemedi!");
            if (!sessiz) MessageBox.Show("Kaydetme hatası: " + hata, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        _degisti = false;
        var not = _seciliNot;
        ListeyiYenile();
        _lblTarih.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}    Son düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        Durum("Kaydedildi: " + DateTime.Now.ToString("HH:mm:ss"));
    }

    private void NotuSil()
    {
        if (_seciliNot == null) { Durum("Silinecek not seçili değil."); return; }
        if (MessageBox.Show($"'{_seciliNot.Baslik}' notu silinsin mi?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        _depo.Sil(_seciliNot);
        _seciliNot = null;
        _degisti = false;
        string? hata = _depo.Kaydet();
        ListeyiYenile();
        if (_liste.Items.Count > 0) _liste.SelectedIndex = 0; else EditoruDoldur(null);
        Durum(hata == null ? "Not silindi." : "Silindi ancak kaydedilemedi: " + hata);
    }

    private void DisaAktar()
    {
        if (_seciliNot == null) { MessageBox.Show("Önce bir not seçin.", "Bilgi"); return; }
        NotuKaydet(sessiz: true);
        using var dlg = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = string.Concat(_seciliNot.Baslik.Split(Path.GetInvalidFileNameChars())) + ".txt"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        string? hata = NotDeposu.TxtOlarakAktar(_seciliNot, dlg.FileName);
        if (hata != null) MessageBox.Show("Dışa aktarma hatası: " + hata, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        else Durum("Dışa aktarıldı: " + dlg.FileName);
    }

    private void Durum(string metin) => _lblDurum.Text = metin;
}
