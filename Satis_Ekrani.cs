using MySqlConnector;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Manav_otomasyonu
{
    public partial class Satis_Ekrani : Form
    {
        // Seçili ödeme türü ("Nakit" veya "Kart") ve satış yapan personel bilgileri
        private string seciliOdemeTuru = "Nakit";
        private readonly int _personelId;
        private readonly string _personelAdSoyad;

        // Sepet tablosu, %8 KDV oranı ve son işlemdeki fiş / nakit / para üstü verileri
        private DataTable sepetTablosu;
        private const decimal KdvOrani = 0.08M;
        private string sonFisMetni = string.Empty;
        private decimal sonAlinanTutar = 0M;
        private decimal sonParaUstu = 0M;

        // Parametresiz çağrıldığında varsayılan kasiyer ile başlatır
        public Satis_Ekrani() : this(1, "Kasiyer")
        {
        }

        // Personel bilgisiyle formu kurar ve olayları bağlar
        public Satis_Ekrani(int personelId, string personelAdSoyad)
        {
            _personelId = personelId > 0 ? personelId : 1;
            _personelAdSoyad = string.IsNullOrWhiteSpace(personelAdSoyad) ? "Kasiyer" : personelAdSoyad;

            InitializeComponent();
            SepetTablosunuHazirla();
            OlaylariBagla();
        }

        // Form ilk açıldığında ürünleri yükler ve toplamları hesaplar
        private void Satis_Ekrani_Load(object sender, EventArgs e)
        {
            UrunleriYukle();
            ToplamlariHesapla();
        }

        // Form her ekrana geldiğinde (örneğin yeni ürün eklendikten sonra) listeyi tazeler
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            UrunleriYukle();
        }

        // Tasarımdaki kategori butonlarını ve satış tamamlama butonunu bağlar
        private void OlaylariBagla()
        {
            if (btnKategoriMeyve != null)
                btnKategoriMeyve.Click += (s, e) => UrunleriYukle("Meyve");

            if (btnKategoriSebze != null)
                btnKategoriSebze.Click += (s, e) => UrunleriYukle("Sebze");

            if (btnKategoriYesillik != null)
                btnKategoriYesillik.Click += (s, e) => UrunleriYukle("Yeşillik");

            if (btnSatisiTamamla != null)
                btnSatisiTamamla.Click += BtnSatisiTamamla_Click;
        }

        // Sepet tablosunu oluşturup dgvSepet'e bağlar
        private void SepetTablosunuHazirla()
        {
            sepetTablosu = new DataTable();
            sepetTablosu.Columns.Add("urun_id", typeof(int));
            sepetTablosu.Columns.Add("urun_adi", typeof(string));
            sepetTablosu.Columns.Add("miktar", typeof(decimal));
            sepetTablosu.Columns.Add("birim_fiyat", typeof(decimal));
            sepetTablosu.Columns.Add("ara_toplam", typeof(decimal));

            if (dgvSepet != null)
            {
                dgvSepet.DataSource = sepetTablosu;
                if (dgvSepet.Columns["urun_id"] != null) dgvSepet.Columns["urun_id"].Visible = false;
                if (dgvSepet.Columns["urun_adi"] != null) dgvSepet.Columns["urun_adi"].HeaderText = "Ürün";
                if (dgvSepet.Columns["miktar"] != null) dgvSepet.Columns["miktar"].HeaderText = "Miktar";
                if (dgvSepet.Columns["birim_fiyat"] != null) dgvSepet.Columns["birim_fiyat"].HeaderText = "Birim Fiyat";
                if (dgvSepet.Columns["ara_toplam"] != null) dgvSepet.Columns["ara_toplam"].HeaderText = "Ara Toplam";
            }
        }

        // Kartları yenilerken eski Image nesnelerini temizler
        private void KartlariTemizle()
        {
            foreach (Control ctrl in flowLayoutPanelUrunler.Controls)
            {
                if (ctrl is Button btn && btn.Image != null)
                {
                    Image eskiResim = btn.Image;
                    btn.Image = null;
                    eskiResim.Dispose();
                }
                ctrl.Dispose();
            }
            flowLayoutPanelUrunler.Controls.Clear();
        }

        // MySQL 'urunler' tablosundan ürünleri çekip flowLayoutPanelUrunler içine kart butonları ekler
        private void UrunleriYukle(string kategoriFiltre = null)
        {
            if (flowLayoutPanelUrunler == null) return;

            KartlariTemizle();

            try
            {
                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();

                    string sql = "SELECT id, urun_adi, kategori, birim, fiyat, stok, resim_yolu FROM urunler";
                    if (!string.IsNullOrWhiteSpace(kategoriFiltre))
                    {
                        sql += " WHERE LOWER(kategori) = LOWER(@kategori)";
                    }
                    sql += " ORDER BY id DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, baglanti))
                    {
                        if (!string.IsNullOrWhiteSpace(kategoriFiltre))
                        {
                            cmd.Parameters.AddWithValue("@kategori", kategoriFiltre);
                        }

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            int sayac = 0;
                            while (dr.Read())
                            {
                                sayac++;
                                int id = Convert.ToInt32(dr["id"]);
                                string ad = dr["urun_adi"].ToString();
                                string kategori = dr["kategori"].ToString();
                                string birim = dr["birim"].ToString();
                                decimal fiyat = Convert.ToDecimal(dr["fiyat"]);
                                decimal stok = Convert.ToDecimal(dr["stok"]);
                                string resimYolu = dr["resim_yolu"] == DBNull.Value ? null : dr["resim_yolu"].ToString();

                                Button btn = new Button
                                {
                                    Size = new Size(125, 145),
                                    Margin = new Padding(6),
                                    TextAlign = ContentAlignment.BottomCenter,
                                    TextImageRelation = TextImageRelation.ImageAboveText,
                                    BackColor = Color.White,
                                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                                    Text = $"{ad}\n{fiyat:0.00} ₺/{birim}\nStok: {stok:0.##}",
                                    Tag = new UrunKartVerisi
                                    {
                                        Id = id,
                                        UrunAdi = ad,
                                        Birim = birim,
                                        Fiyat = fiyat,
                                        Stok = stok
                                    }
                                };

                                btn.Image = UrunResmiGetir(ad, kategori, resimYolu);
                                btn.Click += UrunButonu_Click;
                                flowLayoutPanelUrunler.Controls.Add(btn);
                            }

                            if (sayac == 0)
                            {
                                Label lblUyari = new Label
                                {
                                    Text = "urunler tablosunda kayıt bulunamadı.",
                                    AutoSize = true,
                                    ForeColor = Color.Black,
                                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                                    Margin = new Padding(10)
                                };
                                flowLayoutPanelUrunler.Controls.Add(lblUyari);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün çekme hatası: " + ex.Message, "Veritabanı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Önce veritabanındaki resim_yolu'nu, yoksa 'resimler' klasörünü kontrol eder; ikisi de yoksa rozet üretir
        private Image UrunResmiGetir(string urunAdi, string kategori, string resimYolu)
        {
            if (!string.IsNullOrWhiteSpace(resimYolu))
            {
                string tamYol = Path.IsPathRooted(resimYolu)
                    ? resimYolu
                    : Path.Combine(Application.StartupPath, resimYolu);

                Image dbResim = DosyadanBoyutluResimYukle(tamYol);
                if (dbResim != null)
                    return dbResim;
            }

            string klasor = Path.Combine(Application.StartupPath, "resimler");
            string[] uzantilar = { ".png", ".jpg", ".jpeg", ".bmp", ".webp" };

            foreach (string uzanti in uzantilar)
            {
                string tamYol = Path.Combine(klasor, urunAdi + uzanti);
                Image klasorResim = DosyadanBoyutluResimYukle(tamYol);
                if (klasorResim != null)
                    return klasorResim;
            }

            Bitmap bmp = new Bitmap(68, 68);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                Color renk = Color.FromArgb(229, 57, 53);

                if (!string.IsNullOrEmpty(kategori) && kategori.Equals("Sebze", StringComparison.OrdinalIgnoreCase))
                    renk = Color.FromArgb(251, 140, 0);
                else if (!string.IsNullOrEmpty(kategori) && kategori.Equals("Yeşillik", StringComparison.OrdinalIgnoreCase))
                    renk = Color.FromArgb(67, 160, 71);

                g.Clear(Color.Transparent);
                using (Brush firca = new SolidBrush(renk))
                {
                    g.FillEllipse(firca, 8, 12, 52, 48);
                }
                using (Font f = new Font("Segoe UI", 9, FontStyle.Bold))
                {
                    string basHarf = string.IsNullOrEmpty(urunAdi) ? "?" : urunAdi.Substring(0, 1).ToUpper();
                    SizeF boyut = g.MeasureString(basHarf, f);
                    g.DrawString(basHarf, f, Brushes.White,
                        (68 - boyut.Width) / 2,
                        12 + (48 - boyut.Height) / 2);
                }
            }
            return bmp;
        }

        // Dosyayı kilitlemeden okuyup 68x68 kart boyutuna ölçekler
        private Image DosyadanBoyutluResimYukle(string tamYol)
        {
            if (string.IsNullOrWhiteSpace(tamYol) || !File.Exists(tamYol))
                return null;

            try
            {
                using (FileStream fs = new FileStream(tamYol, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Image imgTemp = Image.FromStream(fs))
                {
                    Bitmap hedef = new Bitmap(68, 68);
                    using (Graphics g = Graphics.FromImage(hedef))
                    {
                        g.Clear(Color.White);
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                        float oran = Math.Min(68f / imgTemp.Width, 68f / imgTemp.Height);
                        int genislik = Math.Max(1, (int)(imgTemp.Width * oran));
                        int yukseklik = Math.Max(1, (int)(imgTemp.Height * oran));
                        int x = (68 - genislik) / 2;
                        int y = (68 - yukseklik) / 2;

                        g.DrawImage(imgTemp, x, y, genislik, yukseklik);
                    }
                    return hedef;
                }
            }
            catch
            {
                return null;
            }
        }

        // Ürün kartına tıklandığında stok kontrolü yapıp sepete ekler
        private void UrunButonu_Click(object sender, EventArgs e)
        {
            if (!(sender is Button btn) || !(btn.Tag is UrunKartVerisi urun)) return;

            decimal eklenecekMiktar = 1.00M;
            DataRow mevcutSatir = null;

            foreach (DataRow row in sepetTablosu.Rows)
            {
                if (Convert.ToInt32(row["urun_id"]) == urun.Id)
                {
                    mevcutSatir = row;
                    break;
                }
            }

            decimal toplamIstek = eklenecekMiktar + (mevcutSatir != null ? Convert.ToDecimal(mevcutSatir["miktar"]) : 0M);
            if (toplamIstek > urun.Stok)
            {
                MessageBox.Show($"Yetersiz stok! Mevcut stok: {urun.Stok:0.##} {urun.Birim}", "Stok Uyarısı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (mevcutSatir != null)
            {
                decimal yeniMiktar = Convert.ToDecimal(mevcutSatir["miktar"]) + eklenecekMiktar;
                mevcutSatir["miktar"] = yeniMiktar;
                mevcutSatir["ara_toplam"] = Math.Round(yeniMiktar * urun.Fiyat, 2);
            }
            else
            {
                decimal araToplam = Math.Round(eklenecekMiktar * urun.Fiyat, 2);
                sepetTablosu.Rows.Add(urun.Id, urun.UrunAdi, eklenecekMiktar, urun.Fiyat, araToplam);
            }

            ToplamlariHesapla();
        }

        // Sepetteki ürünlere göre ara toplam, %8 KDV ve genel toplamı günceller
        private void ToplamlariHesapla()
        {
            decimal araToplam = 0M;
            foreach (DataRow row in sepetTablosu.Rows)
            {
                araToplam += Convert.ToDecimal(row["ara_toplam"]);
            }
            araToplam = Math.Round(araToplam, 2);

            decimal kdvTutar = Math.Round(araToplam * KdvOrani, 2);
            decimal genelToplam = Math.Round(araToplam + kdvTutar, 2);

            if (lblAraToplam != null) lblAraToplam.Text = $"Ara Toplam: {araToplam:0.00} ₺";
            if (lblKdv != null) lblKdv.Text = $"KDV (%8): {kdvTutar:0.00} ₺";
            if (lblGenelToplam != null) lblGenelToplam.Text = $"GENEL TOPLAM: {genelToplam:0.00} ₺";
        }

        // Nakit ödemede para üstünü hesaplar, satışı ve stok düşümünü transaction ile kaydeder, fiş oluşturur
        private void BtnSatisiTamamla_Click(object sender, EventArgs e)
        {
            if (sepetTablosu.Rows.Count == 0)
            {
                MessageBox.Show("Sepette ürün bulunmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal araToplam = 0M;
            foreach (DataRow row in sepetTablosu.Rows)
            {
                araToplam += Convert.ToDecimal(row["ara_toplam"]);
            }
            araToplam = Math.Round(araToplam, 2);
            decimal kdvTutar = Math.Round(araToplam * KdvOrani, 2);
            decimal genelToplam = Math.Round(araToplam + kdvTutar, 2);

            sonAlinanTutar = genelToplam;
            sonParaUstu = 0M;

            // Nakit seçiliyse alınan nakit tutarı sorulur ve para üstü gösterilir
            if (seciliOdemeTuru == "Nakit")
            {
                if (!NakitOdemeBilgisiAl(genelToplam, out sonAlinanTutar, out sonParaUstu))
                    return;

                MessageBox.Show($"Para Üstü: {sonParaUstu:0.00} ₺", "Nakit Ödeme",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            try
            {
                long satisId;
                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();
                    using (MySqlTransaction islem = baglanti.BeginTransaction())
                    {
                        string satisSql = @"INSERT INTO satislar (personel_id, toplam_tutar, odeme_turu)
                                           VALUES (@personelId, @toplamTutar, @odemeTuru);
                                           SELECT LAST_INSERT_ID();";

                        using (MySqlCommand satisCmd = new MySqlCommand(satisSql, baglanti, islem))
                        {
                            satisCmd.Parameters.AddWithValue("@personelId", _personelId);
                            satisCmd.Parameters.AddWithValue("@toplamTutar", genelToplam);
                            satisCmd.Parameters.AddWithValue("@odemeTuru", seciliOdemeTuru);
                            satisId = Convert.ToInt64(satisCmd.ExecuteScalar());
                        }

                        foreach (DataRow row in sepetTablosu.Rows)
                        {
                            int urunId = Convert.ToInt32(row["urun_id"]);
                            decimal miktar = Convert.ToDecimal(row["miktar"]);
                            decimal birimFiyat = Convert.ToDecimal(row["birim_fiyat"]);
                            decimal satirToplam = Convert.ToDecimal(row["ara_toplam"]);

                            string detaySql = @"INSERT INTO satis_detay (satis_id, urun_id, miktar, birim_fiyat, ara_toplam)
                                               VALUES (@satisId, @urunId, @miktar, @birimFiyat, @araToplam)";

                            using (MySqlCommand detayCmd = new MySqlCommand(detaySql, baglanti, islem))
                            {
                                detayCmd.Parameters.AddWithValue("@satisId", satisId);
                                detayCmd.Parameters.AddWithValue("@urunId", urunId);
                                detayCmd.Parameters.AddWithValue("@miktar", miktar);
                                detayCmd.Parameters.AddWithValue("@birimFiyat", birimFiyat);
                                detayCmd.Parameters.AddWithValue("@araToplam", satirToplam);
                                detayCmd.ExecuteNonQuery();
                            }

                            string stokSql = @"UPDATE urunler
                                              SET stok = GREATEST(0, stok - @miktar)
                                              WHERE id = @urunId";

                            using (MySqlCommand stokCmd = new MySqlCommand(stokSql, baglanti, islem))
                            {
                                stokCmd.Parameters.AddWithValue("@miktar", miktar);
                                stokCmd.Parameters.AddWithValue("@urunId", urunId);
                                stokCmd.ExecuteNonQuery();
                            }
                        }

                        islem.Commit();
                    }
                }

                // Ödeme türü ve nakit detaylarını içeren fiş metnini üretip ekranda gösterir ve yazdırır
                sonFisMetni = FisMetniOlustur(satisId, araToplam, kdvTutar, genelToplam,
                    seciliOdemeTuru, sonAlinanTutar, sonParaUstu);
                if (rtbFisCiktisi != null) rtbFisCiktisi.Text = sonFisMetni;

                FisiYazdir();

                sepetTablosu.Rows.Clear();
                ToplamlariHesapla();
                UrunleriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış kaydedilirken hata oluştu: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nakit ödemede alınan tutarı sorar ve para üstünü hesaplar
        private bool NakitOdemeBilgisiAl(decimal genelToplam, out decimal alinanTutar, out decimal paraUstu)
        {
            alinanTutar = genelToplam;
            paraUstu = 0M;

            using (Form prompt = new Form())
            {
                prompt.Width = 340;
                prompt.Height = 170;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = "Nakit Ödeme - Para Üstü";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                Label lblBilgi = new Label
                {
                    Left = 16,
                    Top = 14,
                    Width = 290,
                    Text = $"Genel Toplam: {genelToplam:0.00} ₺\nAlınan Nakit Tutar (₺):"
                };

                TextBox txtTutar = new TextBox
                {
                    Left = 16,
                    Top = 54,
                    Width = 290,
                    Text = genelToplam.ToString("0.00")
                };

                Button btnOnay = new Button
                {
                    Text = "Tamam",
                    Left = 216,
                    Width = 90,
                    Top = 88,
                    DialogResult = DialogResult.OK
                };

                prompt.Controls.Add(lblBilgi);
                prompt.Controls.Add(txtTutar);
                prompt.Controls.Add(btnOnay);
                prompt.AcceptButton = btnOnay;

                if (prompt.ShowDialog(this) != DialogResult.OK)
                    return false;

                string giris = txtTutar.Text.Replace(',', '.').Trim();
                if (!decimal.TryParse(giris, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out alinanTutar) || alinanTutar < genelToplam)
                {
                    MessageBox.Show($"Lütfen genel toplamdan ({genelToplam:0.00} ₺) düşük olmayan geçerli bir tutar girin.",
                        "Geçersiz Tutar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                paraUstu = Math.Round(alinanTutar - genelToplam, 2);
                return true;
            }
        }

        // Seçili ödeme türünü ("Nakit" veya "Kart") kaydeder ve butonların rengini günceller
        private void OdemeTuruSec(string tur, Button nakitBtn, Button kartBtn)
        {
            seciliOdemeTuru = tur;

            if (nakitBtn != null)
            {
                nakitBtn.BackColor = tur == "Nakit"
                    ? Color.FromArgb(27, 94, 32)
                    : Color.FromArgb(129, 199, 132);
            }

            if (kartBtn != null)
            {
                kartBtn.BackColor = tur == "Kart"
                    ? Color.FromArgb(13, 71, 161)
                    : Color.FromArgb(100, 181, 246);
            }

            Control[] lblDurum = this.Controls.Find("lblOdemeDurumu", true);
            if (lblDurum.Length > 0 && lblDurum[0] is Label durumLabel)
            {
                durumLabel.Text = $"Ödeme Türü: {seciliOdemeTuru}";
            }
        }

        // Nakit butonuna tıklandığında ödeme türünü Nakit olarak seçer
        private void btnOdemeNakit_Click(object sender, EventArgs e)
        {
            OdemeTuruSec("Nakit", btnOdemeNakit, btnOdemeKart);
        }

        // Kart butonuna tıklandığında ödeme türünü Kart olarak seçer
        private void btnOdemeKart_Click(object sender, EventArgs e)
        {
            OdemeTuruSec("Kart", btnOdemeNakit, btnOdemeKart);
        }

        // Fiş çıktısında ödeme türünü (Nakit / Kart) ve nakit ise alınan tutar ile para üstünü yazar
        private string FisMetniOlustur(long satisId, decimal araToplam, decimal kdvTutar, decimal genelToplam,
            string odemeTuru, decimal alinanTutar, decimal paraUstu)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("====================================");
            sb.AppendLine("       MANAV OTOMASYONU FİŞİ        ");
            sb.AppendLine("====================================");
            sb.AppendLine($"Fiş No   : #{satisId}");
            sb.AppendLine($"Tarih    : {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Kasiyer  : {_personelAdSoyad}");
            sb.AppendLine($"Ödeme    : {odemeTuru}");
            sb.AppendLine("------------------------------------");
            sb.AppendLine("Ürün          Miktar  Fiyat  Tutar");
            sb.AppendLine("------------------------------------");

            foreach (DataRow row in sepetTablosu.Rows)
            {
                string ad = row["urun_adi"].ToString();
                if (ad.Length > 12) ad = ad.Substring(0, 12);
                decimal miktar = Convert.ToDecimal(row["miktar"]);
                decimal fiyat = Convert.ToDecimal(row["birim_fiyat"]);
                decimal tutar = Convert.ToDecimal(row["ara_toplam"]);

                sb.AppendLine($"{ad,-12} {miktar,6:0.##} {fiyat,6:0.00} {tutar,6:0.00}");
            }

            sb.AppendLine("------------------------------------");
            sb.AppendLine($"Ara Toplam  : {araToplam:0.00} ₺");
            sb.AppendLine($"KDV (%8)    : {kdvTutar:0.00} ₺");
            sb.AppendLine($"GENEL TOPLAM: {genelToplam:0.00} ₺");

            if (odemeTuru == "Nakit")
            {
                sb.AppendLine($"Alınan Nakit: {alinanTutar:0.00} ₺");
                sb.AppendLine($"Para Üstü   : {paraUstu:0.00} ₺");
            }

            sb.AppendLine("====================================");
            return sb.ToString();
        }

        // Fişi önizleme penceresinde açar
        private void FisiYazdir()
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (s, ev) =>
            {
                using (Font yaziTipi = new Font("Consolas", 10))
                {
                    ev.Graphics.DrawString(sonFisMetni, yaziTipi, Brushes.Black, 10, 10);
                }
            };

            using (PrintPreviewDialog onizleme = new PrintPreviewDialog())
            {
                onizleme.Document = pd;
                onizleme.Width = 500;
                onizleme.Height = 650;
                onizleme.ShowDialog();
            }
        }

        // Designer'da bağlı boş olay metotları
        private void panel_sepet_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lblSepetBaslik_Click(object sender, EventArgs e)
        {
        }

        // Ürün butonunun Tag alanında ürün bilgilerini tutan sınıf
        private class UrunKartVerisi
        {
            public int Id { get; set; }
            public string UrunAdi { get; set; }
            public string Birim { get; set; }
            public decimal Fiyat { get; set; }
            public decimal Stok { get; set; }
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show(
                $"{_personelAdSoyad} profilinden çıkış yapmak istiyor musunuz?",
                "Çıkış Yap",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            // Sepet ve geçici verileri sıfırla
            sepetTablosu?.Rows.Clear();
            sonFisMetni = string.Empty;
            sonAlinanTutar = 0M;
            sonParaUstu = 0M;
            seciliOdemeTuru = "Nakit";

            // Giriş ekranını yeniden aç ve mevcut satış ekranını kapat
            Form_giris girisFormu = new Form_giris();
            girisFormu.StartPosition = FormStartPosition.CenterScreen;
            girisFormu.Show();

            this.Hide();
            this.Close();
        }
    }
}
