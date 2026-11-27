using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;

namespace YMH219_NotepadApp;

public class Form1 : Form
{
    /// <summary>Sol paneldeki bir filtre satırı (Tüm Notlar, Sabitlenenler, kategori, Çöp Kutusu).</summary>
    private sealed class FiltreOgesi
    {
        public FiltreTuru Tur;
        public string? Kategori;
        public string Etiket = "";
        public int Sayi;
    }

    private readonly NotDeposu _depo;
    private Not? _seciliNot;
    private Not? _yuklu; // editöre en son yüklenen not
    private FiltreOgesi? _aktif;
    private bool _degisti;
    private bool _odakModu;
    private int _kilit; // >0 iken olaylar kullanıcı değişikliği sayılmaz
    private bool Kilitli => _kilit > 0;

    private readonly string _temaDosyasi;

    // Denetimler
    private readonly ToolStrip _araclar = new() { GripStyle = ToolStripGripStyle.Hidden, Padding = new Padding(6, 4, 6, 4) };
    private readonly ToolStripButton _btnSabit = new("Sabitle") { DisplayStyle = ToolStripItemDisplayStyle.Text };
    private readonly ToolStripButton _btnSil = new("Çöpe Taşı") { DisplayStyle = ToolStripItemDisplayStyle.Text };
    private readonly ToolStripButton _btnGeri = new("Geri Yükle") { DisplayStyle = ToolStripItemDisplayStyle.Text, Visible = false };
    private readonly ToolStripButton _btnTema = new("Koyu Tema") { DisplayStyle = ToolStripItemDisplayStyle.Text, Alignment = ToolStripItemAlignment.Right };
    private readonly ToolStripButton _btnOdak = new("Odak Modu") { DisplayStyle = ToolStripItemDisplayStyle.Text, Alignment = ToolStripItemAlignment.Right };

    private readonly Panel _yan = new() { Dock = DockStyle.Left, Width = 170, Tag = "yan" };
    private readonly ListBox _kenarListe = new()
    {
        Dock = DockStyle.Fill, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 34,
        BorderStyle = BorderStyle.None, IntegralHeight = false, Tag = "yan"
    };

    private readonly Panel _orta = new() { Dock = DockStyle.Left, Width = 290 };
    private readonly Panel _ustOrta = new() { Dock = DockStyle.Top, Height = 66, Padding = new Padding(8, 8, 8, 4), Tag = "kart" };
    private readonly TextBox _txtAra = new() { PlaceholderText = "Ara (başlık, içerik, kategori)...  Ctrl+F", Dock = DockStyle.Top, Font = new Font("Segoe UI", 10f) };
    private readonly ComboBox _cmbSirala = new() { Dock = DockStyle.Bottom, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
    private readonly ListBox _kartListe = new()
    {
        Dock = DockStyle.Fill, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 78,
        BorderStyle = BorderStyle.None, IntegralHeight = false, Tag = "kart"
    };

    private readonly Panel _sag = new() { Dock = DockStyle.Fill, Padding = new Padding(14, 6, 14, 6) };
    private readonly ToolStrip _bicim = new() { GripStyle = ToolStripGripStyle.Hidden, Padding = new Padding(0, 2, 0, 2) };
    private readonly ToolStripButton _btnK = new("K") { Font = new Font("Segoe UI", 10f, FontStyle.Bold), ToolTipText = "Kalın (Ctrl+B)" };
    private readonly ToolStripButton _btnT = new("T") { Font = new Font("Segoe UI", 10f, FontStyle.Italic), ToolTipText = "İtalik (Ctrl+I)" };
    private readonly ToolStripButton _btnA = new("A") { Font = new Font("Segoe UI", 10f, FontStyle.Underline), ToolTipText = "Altı çizili (Ctrl+U)" };
    private readonly ToolStripButton _btnListe = new("• Liste") { ToolTipText = "Madde işareti" };
    private readonly ToolStripButton _btnVurgu = new("Vurgula") { ToolTipText = "Seçili metni vurgula / vurguyu kaldır" };
    private readonly ToolStripComboBox _cmbBoyut = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 54, ToolTipText = "Yazı boyutu" };
    private readonly ToolStripComboBox _cmbKat = new() { DropDownStyle = ComboBoxStyle.DropDown, Width = 130, ToolTipText = "Kategori (yeni kategori için yazıp Enter'a basın)" };
    private readonly TextBox _txtBaslik = new()
    {
        PlaceholderText = "Başlık", Dock = DockStyle.Top, Font = new Font("Segoe UI", 18f, FontStyle.Bold),
        BorderStyle = BorderStyle.None
    };
    private readonly RichTextBox _rtb = new()
    {
        Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 11f),
        AcceptsTab = true, DetectUrls = true
    };

    private readonly StatusStrip _durum = new();
    private readonly ToolStripStatusLabel _lblDurum = new("Hazır") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
    private readonly ToolStripStatusLabel _lblTarih = new();
    private readonly ToolStripStatusLabel _lblSayac = new();

    private readonly System.Windows.Forms.Timer _otoKayit = new() { Interval = 5000 };
    private readonly Font _kartBaslikFont = new("Segoe UI", 10.5f, FontStyle.Bold);
    private readonly Font _kartMetinFont = new("Segoe UI", 9f);
    private readonly Font _kartKucukFont = new("Segoe UI", 8f);

    public Form1() : this(new NotDeposu()) { }

    public Form1(NotDeposu depo)
    {
        _depo = depo;
        Text = "Not Defteri - YMH219";
        Width = 1100; Height = 680; MinimumSize = new Size(820, 480);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        _temaDosyasi = Path.Combine(Path.GetDirectoryName(_depo.DosyaYolu)!, "tema.txt");

        ArayuzuKur();
        OlaylariBagla();
        Load += (_, _) => Baslat();
    }

    // ============================================================ Arayüz kurulumu

    private void ArayuzuKur()
    {
        // Üst araç çubuğu
        _araclar.Items.Add(Dugme("Yeni Not", (_, _) => YeniNot(), "Ctrl+N"));
        _araclar.Items.Add(Dugme("Kaydet", (_, _) => NotuKaydet(), "Ctrl+S"));
        _araclar.Items.Add(_btnSabit);
        _araclar.Items.Add(_btnSil);
        _araclar.Items.Add(_btnGeri);
        _araclar.Items.Add(new ToolStripSeparator());
        _araclar.Items.Add(Dugme("Dışa Aktar", (_, _) => DisaAktar(), "TXT veya RTF olarak"));
        _araclar.Items.Add(Dugme("İçe Aktar", (_, _) => IceAktar(), "TXT dosyasını not olarak ekle"));
        _araclar.Items.Add(_btnOdak);
        _araclar.Items.Add(_btnTema);

        // Biçim çubuğu
        foreach (var d in new[] { _btnK, _btnT, _btnA, _btnListe, _btnVurgu }) d.DisplayStyle = ToolStripItemDisplayStyle.Text;
        _cmbBoyut.Items.AddRange(new object[] { "9", "10", "11", "12", "14", "16", "18", "22", "28" });
        _bicim.Items.AddRange(new ToolStripItem[]
        {
            _btnK, _btnT, _btnA, new ToolStripSeparator(), _btnListe, _btnVurgu, new ToolStripSeparator(),
            new ToolStripLabel("Boyut:"), _cmbBoyut, new ToolStripSeparator(),
            new ToolStripLabel("Kategori:"), _cmbKat
        });

        // Sıralama
        _cmbSirala.Items.AddRange(new object[] { "Son düzenlenen", "A - Z", "Oluşturma tarihi" });
        _cmbSirala.SelectedIndex = 0;

        // Sol: kategoriler
        _yan.Padding = new Padding(0, 6, 0, 0);
        _yan.Controls.Add(_kenarListe);

        // Orta: arama + kartlar
        _ustOrta.Controls.Add(_cmbSirala);
        _ustOrta.Controls.Add(_txtAra);
        _orta.Controls.Add(_kartListe);
        _orta.Controls.Add(_ustOrta);

        // Sağ: editör (alttan üste ekle: Fill, başlık, biçim çubuğu)
        _sag.Controls.Add(_rtb);
        _sag.Controls.Add(_txtBaslik);
        _sag.Controls.Add(_bicim);

        _durum.Items.AddRange(new ToolStripItem[] { _lblDurum, _lblTarih, _lblSayac });

        Controls.Add(_sag);
        Controls.Add(_orta);
        Controls.Add(_yan);
        Controls.Add(_araclar);
        Controls.Add(_durum);
    }

    private static ToolStripButton Dugme(string metin, EventHandler tikla, string ipucu)
    {
        var d = new ToolStripButton(metin) { DisplayStyle = ToolStripItemDisplayStyle.Text, ToolTipText = ipucu };
        d.Click += tikla;
        return d;
    }

    private void OlaylariBagla()
    {
        _kenarListe.DrawItem += KenarCiz;
        _kartListe.DrawItem += KartCiz;
        _kenarListe.SelectedIndexChanged += (_, _) => FiltreSecildi();
        _kartListe.SelectedIndexChanged += (_, _) => KartSecildi();
        _txtAra.TextChanged += (_, _) => KartlariYenile();
        _cmbSirala.SelectedIndexChanged += (_, _) => KartlariYenile();

        _txtBaslik.TextChanged += (_, _) => Degisti();
        _rtb.TextChanged += (_, _) => { Degisti(); SayaclariGuncelle(); };
        _rtb.SelectionChanged += (_, _) => BicimDurumunuGuncelle();
        _rtb.LinkClicked += (_, e) =>
        {
            try { if (e.LinkText != null) System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(e.LinkText) { UseShellExecute = true }); }
            catch (Exception) { Durum("Bağlantı açılamadı."); }
        };

        _btnK.Click += (_, _) => StilDegistir(FontStyle.Bold);
        _btnT.Click += (_, _) => StilDegistir(FontStyle.Italic);
        _btnA.Click += (_, _) => StilDegistir(FontStyle.Underline);
        _btnListe.Click += (_, _) => { _rtb.SelectionBullet = !_rtb.SelectionBullet; Degisti(); _rtb.Focus(); };
        _btnVurgu.Click += (_, _) => Vurgula();
        _cmbBoyut.SelectedIndexChanged += (_, _) => BoyutDegistir();
        _cmbKat.SelectedIndexChanged += (_, _) => KategoriUygula();
        _cmbKat.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { KategoriUygula(); e.SuppressKeyPress = true; } };
        _cmbKat.Leave += (_, _) => KategoriUygula();

        _btnSabit.Click += (_, _) => SabitDegistir();
        _btnSil.Click += (_, _) => NotuSil();
        _btnGeri.Click += (_, _) => GeriYukle();
        _btnTema.Click += (_, _) => TemaDegistir();
        _btnOdak.Click += (_, _) => OdakModunuDegistir();

        _otoKayit.Tick += (_, _) => { if (_degisti && _seciliNot != null) NotuKaydet(sessiz: true); };
        FormClosing += (_, _) => { if (_degisti && _seciliNot != null) NotuKaydet(sessiz: true); };
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Control | Keys.N: YeniNot(); return true;
            case Keys.Control | Keys.S: NotuKaydet(); return true;
            case Keys.Control | Keys.F: _txtAra.Focus(); _txtAra.SelectAll(); return true;
            case Keys.F11: OdakModunuDegistir(); return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    // ============================================================ Başlangıç

    private void Baslat()
    {
        try { Tema.Koyu = File.Exists(_temaDosyasi) && File.ReadAllText(_temaDosyasi).Trim() == "koyu"; }
        catch (IOException) { Tema.Koyu = false; }
        TemayiUygula();

        _depo.Yukle(); // açılışta otomatik yükleme
        if (_depo.Uyari != null) MessageBox.Show(_depo.Uyari, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        Yenile();
        _otoKayit.Start();
        Durum($"{_depo.Say(FiltreTuru.Tumu)} not yüklendi.");
    }

    // ============================================================ Listeleri yenileme

    /// <summary>Kenar çubuğu + kart listesini + kategori kutusunu yeniler.</summary>
    private void Yenile()
    {
        KenarCubuguYenile();
        KartlariYenile();
    }

    private void KenarCubuguYenile()
    {
        var eskiTur = _aktif?.Tur ?? FiltreTuru.Tumu;
        var eskiKat = _aktif?.Kategori;
        _kilit++;
        try
        {
            _kenarListe.BeginUpdate();
            _kenarListe.Items.Clear();
            _kenarListe.Items.Add(new FiltreOgesi { Tur = FiltreTuru.Tumu, Etiket = "Tüm Notlar", Sayi = _depo.Say(FiltreTuru.Tumu) });
            _kenarListe.Items.Add(new FiltreOgesi { Tur = FiltreTuru.Sabit, Etiket = "★ Sabitlenenler", Sayi = _depo.Say(FiltreTuru.Sabit) });
            foreach (string k in _depo.Kategoriler())
                _kenarListe.Items.Add(new FiltreOgesi { Tur = FiltreTuru.Kategori, Kategori = k, Etiket = k, Sayi = _depo.Say(FiltreTuru.Kategori, k) });
            _kenarListe.Items.Add(new FiltreOgesi { Tur = FiltreTuru.Cop, Etiket = "Çöp Kutusu", Sayi = _depo.Say(FiltreTuru.Cop) });

            int index = 0;
            for (int i = 0; i < _kenarListe.Items.Count; i++)
            {
                var o = (FiltreOgesi)_kenarListe.Items[i];
                if (o.Tur == eskiTur && string.Equals(o.Kategori, eskiKat, StringComparison.CurrentCultureIgnoreCase)) { index = i; break; }
            }
            _kenarListe.SelectedIndex = index;
            _aktif = (FiltreOgesi)_kenarListe.Items[index];
            _kenarListe.EndUpdate();

            // Kategori kutusunun listesi
            string yaziliMetin = _cmbKat.Text;
            _cmbKat.Items.Clear();
            foreach (string k in _depo.Kategoriler()) _cmbKat.Items.Add(k);
            _cmbKat.Text = yaziliMetin;
        }
        finally { _kilit--; }
    }

    private Siralama SecilenSiralama => _cmbSirala.SelectedIndex switch
    {
        1 => Siralama.AZ,
        2 => Siralama.Olusturma,
        _ => Siralama.SonDuzenlenen,
    };

    private void KartlariYenile()
    {
        if (Kilitli || _aktif == null) return;
        _kilit++;
        try
        {
            var liste = _depo.Listele(_aktif.Tur, _aktif.Kategori, _txtAra.Text, SecilenSiralama);
            int ustIndex = _kartListe.TopIndex;
            _kartListe.BeginUpdate();
            _kartListe.Items.Clear();
            foreach (var n in liste) _kartListe.Items.Add(n);

            Not? hedef = _seciliNot != null && liste.Contains(_seciliNot) ? _seciliNot : liste.FirstOrDefault();
            if (hedef != null) _kartListe.SelectedItem = hedef;
            if (ustIndex >= 0 && ustIndex < _kartListe.Items.Count) _kartListe.TopIndex = ustIndex;
            _kartListe.EndUpdate();

            if (hedef != _yuklu) EditoruDoldur(hedef);
            else BicimDugmeleriniGuncelle();
        }
        finally { _kilit--; }
    }

    // ============================================================ Seçim olayları

    private void FiltreSecildi()
    {
        if (Kilitli || _kenarListe.SelectedItem is not FiltreOgesi o) return;
        if (_degisti && _seciliNot != null) NotuKaydet(sessiz: true);
        _aktif = o;
        KartlariYenile();
    }

    private void KartSecildi()
    {
        if (Kilitli) return;
        if (_degisti && _seciliNot != null) NotuKaydet(sessiz: true);
        _kilit++;
        try { EditoruDoldur(_kartListe.SelectedItem as Not); }
        finally { _kilit--; }
    }

    private void EditoruDoldur(Not? not)
    {
        _kilit++;
        try
        {
            _seciliNot = not;
            _yuklu = not;
            _txtBaslik.Text = not?.Baslik ?? "";
            if (not == null) _rtb.Clear();
            else if (!string.IsNullOrEmpty(not.Rtf))
            {
                try { _rtb.Rtf = not.Rtf; }
                catch (ArgumentException) { _rtb.Text = not.Icerik; }
            }
            else _rtb.Text = not.Icerik;

            bool secili = not != null;
            bool cop = not?.Silindi == true;
            _txtBaslik.Enabled = _rtb.Enabled = secili;
            _txtBaslik.ReadOnly = _rtb.ReadOnly = cop;
            _cmbKat.Enabled = secili && !cop;
            _cmbKat.Text = not?.Kategori ?? "";
            _degisti = false;

            _lblTarih.Text = not == null ? "" :
                $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}  |  Son düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            if (not == null) Durum("Bir not seçin veya 'Yeni Not' oluşturun.");
            BicimDugmeleriniGuncelle();
            SayaclariGuncelle();
        }
        finally { _kilit--; }
    }

    private void BicimDugmeleriniGuncelle()
    {
        bool secili = _seciliNot != null;
        bool cop = _seciliNot?.Silindi == true;
        _btnSabit.Enabled = secili && !cop;
        _btnSabit.Text = _seciliNot?.Sabit == true ? "Sabitlemeyi Kaldır" : "Sabitle";
        _btnSil.Enabled = secili;
        _btnSil.Text = cop ? "Kalıcı Sil" : "Çöpe Taşı";
        _btnGeri.Visible = cop;
        _bicim.Enabled = secili && !cop;
    }

    // ============================================================ Not işlemleri

    private void Degisti()
    {
        if (!Kilitli && _seciliNot != null && !_seciliNot.Silindi) { _degisti = true; Durum("Kaydedilmemiş değişiklik var..."); }
    }

    private void YeniNot()
    {
        if (_degisti && _seciliNot != null) NotuKaydet(sessiz: true);
        _txtAra.Clear();
        if (_aktif?.Tur == FiltreTuru.Cop || _aktif?.Tur == FiltreTuru.Sabit)
        {
            _aktif = null; // Tüm Notlar'a dön
            _kenarListe.SelectedIndex = 0;
        }
        string kategori = _aktif?.Tur == FiltreTuru.Kategori ? _aktif.Kategori! : "Genel";
        var not = _depo.Ekle("Yeni Not", "", kategori);
        _seciliNot = not;
        _depo.Kaydet();
        Yenile();
        _txtBaslik.Focus();
        _txtBaslik.SelectAll();
        Durum("Yeni not oluşturuldu.");
    }

    private void NotuKaydet(bool sessiz = false)
    {
        if (_seciliNot == null || _seciliNot.Silindi) return;
        string baslik = _txtBaslik.Text.Trim();
        if (baslik.Length == 0) baslik = "(Başlıksız)";
        _depo.Guncelle(_seciliNot, baslik, _rtb.Text, _rtb.Rtf);
        string? hata = _depo.Kaydet();
        if (hata != null)
        {
            Durum("Kaydedilemedi!");
            if (!sessiz) MessageBox.Show("Kaydetme hatası: " + hata, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        _degisti = false;
        var not = _seciliNot;
        Yenile();
        _lblTarih.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}  |  Son düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        Durum("Kaydedildi: " + DateTime.Now.ToString("HH:mm:ss"));
    }

    private void SabitDegistir()
    {
        if (_seciliNot == null || _seciliNot.Silindi) return;
        if (_degisti) NotuKaydet(sessiz: true);
        _depo.SabitDegistir(_seciliNot);
        string? hata = _depo.Kaydet();
        Yenile();
        Durum(hata != null ? "Kaydedilemedi: " + hata : _seciliNot.Sabit ? "Not sabitlendi." : "Sabitleme kaldırıldı.");
    }

    private void NotuSil()
    {
        if (_seciliNot == null) return;
        var not = _seciliNot;
        string mesaj;
        if (not.Silindi)
        {
            if (MessageBox.Show($"'{not.Baslik}' notu kalıcı olarak silinsin mi? Bu işlem geri alınamaz.", "Kalıcı Silme",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            _depo.Sil(not);
            mesaj = "Not kalıcı olarak silindi.";
        }
        else
        {
            _depo.CopeTasi(not);
            mesaj = "Not Çöp Kutusu'na taşındı. (Çöp Kutusu'ndan geri yükleyebilirsiniz.)";
        }
        _seciliNot = null;
        _degisti = false;
        string? hata = _depo.Kaydet();
        Yenile();
        Durum(hata == null ? mesaj : "İşlem yapıldı ancak kaydedilemedi: " + hata);
    }

    private void GeriYukle()
    {
        if (_seciliNot == null || !_seciliNot.Silindi) return;
        _depo.GeriYukle(_seciliNot);
        _seciliNot = null;
        string? hata = _depo.Kaydet();
        Yenile();
        Durum(hata == null ? "Not geri yüklendi." : "Geri yüklendi ancak kaydedilemedi: " + hata);
    }

    private void KategoriUygula()
    {
        if (Kilitli || _seciliNot == null || _seciliNot.Silindi) return;
        string yeni = _cmbKat.Text.Trim();
        if (yeni.Length == 0) yeni = "Genel";
        if (string.Equals(yeni, _seciliNot.Kategori, StringComparison.CurrentCulture)) return;
        if (_degisti) NotuKaydet(sessiz: true);
        _depo.KategoriDegistir(_seciliNot, yeni);
        string? hata = _depo.Kaydet();
        Yenile();
        Durum(hata == null ? $"Kategori: {yeni}" : "Kaydedilemedi: " + hata);
    }

    private void DisaAktar()
    {
        if (_seciliNot == null) { MessageBox.Show("Önce bir not seçin.", "Bilgi"); return; }
        if (_degisti) NotuKaydet(sessiz: true);
        var not = _seciliNot;
        using var dlg = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt|Zengin Metin (*.rtf)|*.rtf",
            FileName = GuvenliDosyaAdi(not.Baslik)
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        string? hata;
        if (dlg.FilterIndex == 2)
        {
            string rtf = not.Rtf ?? new RichTextBox { Text = not.Icerik }.Rtf ?? "";
            hata = NotDeposu.DosyaYaz(dlg.FileName, rtf, bomluUtf8: false);
        }
        else hata = NotDeposu.TxtOlarakAktar(not, dlg.FileName);

        if (hata != null) MessageBox.Show("Dışa aktarma hatası: " + hata, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        else Durum("Dışa aktarıldı: " + dlg.FileName);
    }

    private void IceAktar()
    {
        using var dlg = new OpenFileDialog { Filter = "Metin Dosyası (*.txt)|*.txt", Title = "Not olarak içe aktar" };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        if (_degisti && _seciliNot != null) NotuKaydet(sessiz: true);
        string kategori = _aktif?.Tur == FiltreTuru.Kategori ? _aktif.Kategori! : "Genel";
        var not = _depo.TxtIceAktar(dlg.FileName, kategori, out string? hata);
        if (not == null)
        {
            MessageBox.Show("İçe aktarma hatası: " + hata, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        _seciliNot = not;
        _depo.Kaydet();
        Yenile();
        Durum("İçe aktarıldı: " + not.Baslik);
    }

    private static string GuvenliDosyaAdi(string ad)
    {
        string temiz = string.Concat(ad.Split(Path.GetInvalidFileNameChars())).Trim();
        return temiz.Length == 0 ? "not" : temiz;
    }

    // ============================================================ Biçimlendirme

    private void StilDegistir(FontStyle stil)
    {
        var f = _rtb.SelectionFont ?? _rtb.Font;
        _rtb.SelectionFont = new Font(f, f.Style ^ stil);
        Degisti();
        BicimDurumunuGuncelle();
        _rtb.Focus();
    }

    private void BoyutDegistir()
    {
        if (Kilitli || !float.TryParse(_cmbBoyut.Text, out float boyut)) return;
        var f = _rtb.SelectionFont ?? _rtb.Font;
        _rtb.SelectionFont = new Font(f.FontFamily, boyut, f.Style);
        Degisti();
        _rtb.Focus();
    }

    private static readonly Color VurguRengi = Color.FromArgb(255, 230, 120);

    private void Vurgula()
    {
        if (_rtb.SelectionLength == 0) { Durum("Önce vurgulanacak metni seçin."); return; }
        bool zatenVar = _rtb.SelectionBackColor.ToArgb() == VurguRengi.ToArgb();
        if (zatenVar)
        {
            _rtb.SelectionBackColor = _rtb.BackColor;
            _rtb.SelectionColor = Tema.Yazi;
        }
        else
        {
            _rtb.SelectionBackColor = VurguRengi;
            _rtb.SelectionColor = Color.Black;
        }
        Degisti();
        _rtb.Focus();
    }

    private void BicimDurumunuGuncelle()
    {
        _kilit++;
        try
        {
            var f = _rtb.SelectionFont;
            _btnK.Checked = f?.Bold == true;
            _btnT.Checked = f?.Italic == true;
            _btnA.Checked = f?.Underline == true;
            _btnListe.Checked = _rtb.SelectionBullet;
            if (f != null) _cmbBoyut.Text = ((int)Math.Round(f.Size)).ToString();
        }
        finally { _kilit--; }
    }

    // ============================================================ Sayaçlar / durum

    private static readonly Regex Bosluk = new(@"\S+", RegexOptions.Compiled);

    private void SayaclariGuncelle()
    {
        string metin = _rtb.Text;
        int kelime = Bosluk.Matches(metin).Count;
        int dakika = kelime == 0 ? 0 : Math.Max(1, (int)Math.Ceiling(kelime / 200.0));
        _lblSayac.Text = $"{kelime} kelime  |  {metin.Replace("\n", "").Length} karakter  |  ~{dakika} dk okuma";
    }

    private void Durum(string metin) => _lblDurum.Text = metin;

    // ============================================================ Tema / odak modu

    private void TemaDegistir()
    {
        Tema.Koyu = !Tema.Koyu;
        TemayiUygula();
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_temaDosyasi)!);
            File.WriteAllText(_temaDosyasi, Tema.Koyu ? "koyu" : "acik");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Durum("Tema tercihi kaydedilemedi."); }
    }

    private void TemayiUygula()
    {
        SuspendLayout();
        Tema.Uygula(this);
        _ustOrta.BackColor = Tema.Kart;
        _txtAra.BackColor = Tema.Zemin;
        _cmbSirala.BackColor = Tema.Zemin;
        _rtb.BackColor = Tema.Zemin;
        _sag.BackColor = Tema.Zemin;
        _btnTema.Text = Tema.Koyu ? "Açık Tema" : "Koyu Tema";
        ResumeLayout(true);
        _kenarListe.Invalidate();
        _kartListe.Invalidate();
    }

    private void OdakModunuDegistir()
    {
        _odakModu = !_odakModu;
        _yan.Visible = !_odakModu;
        _orta.Visible = !_odakModu;
        _btnOdak.Text = _odakModu ? "Panelleri Göster" : "Odak Modu";
        if (_odakModu) _rtb.Focus();
    }

    // ============================================================ Özel çizim (kartlar ve kenar çubuğu)

    private void KenarCiz(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || _kenarListe.Items[e.Index] is not FiltreOgesi o) return;
        var g = e.Graphics;
        var r = e.Bounds;
        bool secili = (e.State & DrawItemState.Selected) != 0;

        using (var zemin = new SolidBrush(secili ? Tema.KartSecili : Tema.Yan)) g.FillRectangle(zemin, r);
        if (secili) using (var b = new SolidBrush(Tema.Vurgu)) g.FillRectangle(b, r.X, r.Y + 4, 3, r.Height - 8);

        var etiketAlan = new Rectangle(r.X + 14, r.Y, r.Width - 56, r.Height);
        TextRenderer.DrawText(g, o.Etiket, Font, etiketAlan, Tema.Yazi,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.Left);
        var sayiAlan = new Rectangle(r.Right - 44, r.Y, 36, r.Height);
        TextRenderer.DrawText(g, o.Sayi.ToString(), _kartKucukFont, sayiAlan, Tema.Soluk,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
    }

    private void KartCiz(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || _kartListe.Items[e.Index] is not Not n) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = e.Bounds;
        bool secili = (e.State & DrawItemState.Selected) != 0;

        using (var zemin = new SolidBrush(secili ? Tema.KartSecili : Tema.Kart)) g.FillRectangle(zemin, r);
        if (secili) using (var b = new SolidBrush(Tema.Vurgu)) g.FillRectangle(b, r.X, r.Y, 4, r.Height);
        using (var kalem = new Pen(Tema.Ayrac)) g.DrawLine(kalem, r.X, r.Bottom - 1, r.Right, r.Bottom - 1);

        const int kenar = 14;
        const TextFormatFlags bayrak = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.Left | TextFormatFlags.SingleLine;

        // Başlık (+ sabit yıldızı)
        string baslik = (n.Sabit ? "★ " : "") + n;
        TextRenderer.DrawText(g, baslik, _kartBaslikFont, new Rectangle(r.X + kenar, r.Y + 8, r.Width - kenar * 2 - 52, 22),
            n.Sabit ? Tema.Vurgu : Tema.Yazi, bayrak);

        // Tarih (sağ üst)
        string tarih = n.DuzenlemeTarihi.Date == DateTime.Today ? n.DuzenlemeTarihi.ToString("HH:mm") : n.DuzenlemeTarihi.ToString("dd.MM");
        TextRenderer.DrawText(g, tarih, _kartKucukFont, new Rectangle(r.Right - 56, r.Y + 11, 46, 18), Tema.Soluk,
            TextFormatFlags.Right | TextFormatFlags.SingleLine);

        // Önizleme
        string onizleme = Regex.Replace(n.Icerik ?? "", @"\s+", " ").Trim();
        if (onizleme.Length == 0) onizleme = "İçerik yok";
        TextRenderer.DrawText(g, onizleme, _kartMetinFont, new Rectangle(r.X + kenar, r.Y + 31, r.Width - kenar * 2, 18), Tema.Soluk, bayrak);

        // Kategori rozeti
        var olcu = TextRenderer.MeasureText(g, n.Kategori, _kartKucukFont);
        var rozet = new Rectangle(r.X + kenar, r.Y + 52, Math.Min(olcu.Width + 14, r.Width - kenar * 2), 18);
        using (var yol = YuvarlakDikdortgen(rozet, 8))
        using (var firca = new SolidBrush(Tema.Rozet))
            g.FillPath(firca, yol);
        TextRenderer.DrawText(g, n.Kategori, _kartKucukFont, rozet, Tema.Soluk,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private static GraphicsPath YuvarlakDikdortgen(Rectangle r, int yaricap)
    {
        int d = yaricap * 2;
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, d, d, 180, 90);
        yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}


