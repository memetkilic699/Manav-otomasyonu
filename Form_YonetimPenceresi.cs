using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manav_otomasyonu
{
    public partial class Form_YonetimPenceresi : Form
    {
        // Tablodan seçilen personelin ID'si (-1: seçim yok); güncelleme, şifre yenileme ve silme için referans tutulur
        private int seciliPersonelId = -1;

        // Ürün kaydında seçilen görselin diskteki kaynak yolu
        private string seciliResimKaynakYolu = null;

        // Oturum açan kullanıcının rolü ve kullanıcı adı; yetki kontrollerinde kullanılır
        private readonly string _aktifRol;
        private readonly string _aktifKullaniciAdi;

        // Parametresiz çağrıldığında varsayılan Yönetici/admin yetkisiyle formu başlatır
        public Form_YonetimPenceresi() : this("Yonetici", "admin")
        {
        }

        // Giriş ekranından gelen rol ve kullanıcı adı ile formu kurar, panelleri ve menü yetkilerini hazırlar
        public Form_YonetimPenceresi(string aktifRol, string aktifKullaniciAdi)
        {
            _aktifRol = aktifRol ?? "Yonetici";
            _aktifKullaniciAdi = aktifKullaniciAdi ?? string.Empty;

            InitializeComponent();

            // Sağdaki Satış Geçmişi + Stok Takip panelinin taşmadan görünmesi için pencere boyutunu büyütür
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1280, 620);
            this.Size = new Size(1505, 635);

            // Satış geçmişi panelinin boyut/konum, tablo ve etiket hizalamalarını sabitler
            SatisGecmisiPaneliniKur();

            // Açılışta yalnızca Stok panelinin görünür olmasını sağlar
            PanelleriAyarla("stok");

            // Rol bazlı menü görünürlüğünü (Personel ve Satış Geçmişi) uygular
            YetkiMenuleriniUygula();

            // Designer'da bağlı olmasa bile Satış Geçmişi menüsünü Click olayına bağlar
            SatisGecmisiMenusunuBagla();

            // Designer'da farklı bir Click olayı bağlıysa tek noktaya yönlendirerek çift tetiklenmeyi önler
            btnResimSec.Click -= btnResimSec_Click_1;
            btnResimSec.Click -= btnResimSec_Click;
            btnResimSec.Click += btnResimSec_Click;
        }

        // Pencere büyütüldüğünde sağdaki rapor panelini ve stok tablosunu form genişliğine göre esnetir
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            Panel pnlGecmis = this.Controls.Find("panelSatisGecmisi", true).FirstOrDefault() as Panel;
            if (pnlGecmis == null || this.ClientSize.Width <= 0) return;

            int hedefGenislik = Math.Max(817, this.ClientSize.Width - pnlGecmis.Left - 16);
            int hedefYukseklik = Math.Max(540, this.ClientSize.Height - pnlGecmis.Top - 16);
            pnlGecmis.Size = new Size(hedefGenislik, hedefYukseklik);

            DataGridView dgvStok = pnlGecmis.Controls.Find("dgvStokTakip", true).FirstOrDefault() as DataGridView;
            if (dgvStok != null)
            {
                dgvStok.Width = Math.Max(260, pnlGecmis.Width - dgvStok.Left - 16);
                dgvStok.Height = Math.Max(300, pnlGecmis.Height - dgvStok.Top - 16);
            }

            Label lblStokBaslik = pnlGecmis.Controls.OfType<Label>()
                .FirstOrDefault(l => l.Text.IndexOf("Stok", StringComparison.OrdinalIgnoreCase) >= 0);
            if (lblStokBaslik != null && dgvStok != null)
            {
                lblStokBaslik.Location = new Point(dgvStok.Left, 12);
                lblStokBaslik.BringToFront();
            }
        }

        // Aktif kullanıcının Yönetici, Müdür veya admin olup olmadığını büyük/küçük harf duyarsız kontrol eder
        private bool YoneticiVeyaMudurMu()
        {
            string rol = (_aktifRol ?? string.Empty).Trim().ToLowerInvariant();
            string kadi = (_aktifKullaniciAdi ?? string.Empty).Trim().ToLowerInvariant();

            return rol == "mudur"
                || rol == "müdür"
                || rol == "yonetici"
                || rol == "yönetici"
                || kadi == "admin";
        }

        // Yetkisiz (örneğin Kasiyer) hesaplarda hassas yönetim menülerini gizleyerek erişimi sınırlar
        private void YetkiMenuleriniUygula()
        {
            bool yetkili = YoneticiVeyaMudurMu();

            // Form kontrol ağacında mnuSatisGecmisi varsa görünürlüğünü yetkiye göre ayarlar
            Control[] gecmisMenuler = this.Controls.Find("mnuSatisGecmisi", true);
            foreach (Control ctrl in gecmisMenuler)
                ctrl.Visible = yetkili;

            try
            {
                // ToolStrip/MenuStrip öğesi adı farklı olsa bile metinden yakalayıp yetkiye göre gizler/gösterir
                ToolStripItem item = menuStrip1?.Items
                    .Cast<ToolStripItem>()
                    .FirstOrDefault(i => i.Name == "mnuSatisGecmisi" || i.Text.Contains("Satış Geçmişi"));
                if (item != null) item.Visible = yetkili;
            }
            catch
            {
                // Menü kontrolü bulunamazsa uygulamanın açılmasını engellememek için sessiz geçer
            }
        }

        // Üst menüdeki Satış Geçmişi öğesini (alt menüler dahil) mnuSatisGecmisi_Click olayına bağlar
        private void SatisGecmisiMenusunuBagla()
        {
            if (menuStrip1 == null) return;

            foreach (ToolStripItem item in menuStrip1.Items)
            {
                BaglaMenuOgesiRecursive(item);
            }
        }

        // İç içe ToolStripMenuItem yapısında "Satış Geçmişi" öğesini bulup çift bağlanmayı önleyerek bağlar
        private void BaglaMenuOgesiRecursive(ToolStripItem item)
        {
            if (item is ToolStripMenuItem menuItem)
            {
                bool eslesiyor =
                    string.Equals(menuItem.Name, "mnuSatisGecmisi", StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrWhiteSpace(menuItem.Text) &&
                     menuItem.Text.IndexOf("Satış Geçmişi", StringComparison.OrdinalIgnoreCase) >= 0);

                if (eslesiyor)
                {
                    menuItem.Click -= mnuSatisGecmisi_Click;
                    menuItem.Click += mnuSatisGecmisi_Click;
                }

                foreach (ToolStripItem subItem in menuItem.DropDownItems)
                {
                    BaglaMenuOgesiRecursive(subItem);
                }
            }
        }

        // panelSatisGecmisi içindeki üç DataGridView, etiket ve ciro göstergesini 817x540 panel düzenine göre hizalar
        private void SatisGecmisiPaneliniKur()
        {
            Panel pnlGecmis = this.Controls.Find("panelSatisGecmisi", true).FirstOrDefault() as Panel;
            if (pnlGecmis == null) return;

            // Sağdaki yönetim alanında sabit konum ve boyutu garanti altına alır
            pnlGecmis.Location = new Point(655, 35);
            pnlGecmis.Size = new Size(817, 540);

            DataGridView dgvOzet = pnlGecmis.Controls.Find("dgvGunlukOzet", true).FirstOrDefault() as DataGridView;
            DataGridView dgvGecmis = pnlGecmis.Controls.Find("dgvSatisGecmisi", true).FirstOrDefault() as DataGridView;
            DataGridView dgvStok = pnlGecmis.Controls.Find("dgvStokTakip", true).FirstOrDefault() as DataGridView;
            Label lblToplam = pnlGecmis.Controls.Find("lblGunlukToplam", true).FirstOrDefault() as Label;

            // Sol üst: Günlük personel satış özeti tablosu (alttaki başlık/ciro satırına yer bırakmak için 185 px)
            if (dgvOzet != null)
            {
                dgvOzet.Location = new Point(16, 38);
                dgvOzet.Size = new Size(400, 185);
            }

            // Sol orta: Bugünkü toplam ciro göstergesi
            if (lblToplam != null)
            {
                lblToplam.Text = "Bugünkü Toplam Ciro: 0,00 ₺";
                lblToplam.Location = new Point(212, 250);
                lblToplam.Size = new Size(204, 22);
                lblToplam.TextAlign = ContentAlignment.MiddleRight;
                lblToplam.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                lblToplam.BringToFront();
            }

            // Sol alt: Son satış fişleri listesi
            if (dgvGecmis != null)
            {
                dgvGecmis.Location = new Point(16, 278);
                dgvGecmis.Size = new Size(400, 246);
            }

            // Sağ sütun: Kalan stok takip tablosu
            if (dgvStok != null)
            {
                dgvStok.Location = new Point(432, 38);
                dgvStok.Size = new Size(369, 486);
            }

            // Tüm rapor tablolarını salt okunur, tam satır seçili ve genişliğe uyumlu hale getirir
            foreach (DataGridView dgv in new[] { dgvOzet, dgvGecmis, dgvStok }.Where(d => d != null))
            {
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv.ReadOnly = true;
                dgv.AllowUserToAddRows = false;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }

            // Başlık etiketlerinin üst tabloya kaymasını veya altında kalmasını engeller
            SatisGecmisiEtiketleriniHizala(pnlGecmis, dgvOzet, dgvGecmis, dgvStok);
        }

        // panelSatisGecmisi içindeki başlık etiketlerini tablo koordinatlarına göre sabitler ve öne alır
        private void SatisGecmisiEtiketleriniHizala(Panel pnlGecmis, DataGridView dgvOzet, DataGridView dgvGecmis, DataGridView dgvStok)
        {
            if (pnlGecmis == null) return;

            foreach (Label lbl in pnlGecmis.Controls.OfType<Label>())
            {
                if (lbl.Name == "lblGunlukToplam")
                    continue;

                lbl.AutoSize = true;
                lbl.Dock = DockStyle.None;
                lbl.Anchor = AnchorStyles.Top | AnchorStyles.Left;

                if (lbl.Text.IndexOf("Günlük", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    lbl.Location = new Point(16, 12);
                    lbl.BringToFront();
                }
                else if (lbl.Text.IndexOf("Satış Geçmişi", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         lbl.Text.IndexOf("Fişler", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    int yPos = dgvGecmis != null ? dgvGecmis.Top - 26 : 252;
                    lbl.Location = new Point(16, yPos);
                    lbl.BringToFront();
                }
                else if (lbl.Text.IndexOf("Stok", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    int xPos = dgvStok != null ? dgvStok.Left : 432;
                    lbl.Location = new Point(xPos, 12);
                    lbl.BringToFront();
                }
            }
        }

        // Seçilen sekmeye göre yalnızca ilgili paneli açıp diğerlerini gizler (üst üste binmeyi önler)
        private void PanelleriAyarla(string aktifPanel)
        {
            bool stokAcik = aktifPanel == "stok";
            bool personelAcik = aktifPanel == "personel";
            bool gecmisAcik = aktifPanel == "gecmis";

            panelStok.Visible = stokAcik;
            panelPersonel.Visible = personelAcik;

            Panel pnlGecmis = this.Controls.Find("panelSatisGecmisi", true).FirstOrDefault() as Panel;
            if (pnlGecmis != null)
            {
                pnlGecmis.Visible = gecmisAcik;
                if (gecmisAcik)
                {
                    pnlGecmis.BringToFront();
                    DataGridView dgvOzet = pnlGecmis.Controls.Find("dgvGunlukOzet", true).FirstOrDefault() as DataGridView;
                    DataGridView dgvGecmis = pnlGecmis.Controls.Find("dgvSatisGecmisi", true).FirstOrDefault() as DataGridView;
                    DataGridView dgvStok = pnlGecmis.Controls.Find("dgvStokTakip", true).FirstOrDefault() as DataGridView;
                    SatisGecmisiEtiketleriniHizala(pnlGecmis, dgvOzet, dgvGecmis, dgvStok);
                }
            }

            if (stokAcik) panelStok.BringToFront();
            if (personelAcik) panelPersonel.BringToFront();
        }

        // Form ekranda ilk göründüğünde personel listesini güncel veritabanı kaydıyla doldurur
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            PersonelleriListele();
        }

        // Designer'da bağlı boş olay metodu (sağ tık menüsü açılırken ek kural gerekirse kullanılır)
        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
        }

        // Designer'da bağlı boş etiket tıklama olayı
        private void lblUrunAdi_Click(object sender, EventArgs e)
        {
        }

        // Designer'da bağlı boş etiket tıklama olayı (ikinci kopya)
        private void lblUrunAdi_Click_1(object sender, EventArgs e)
        {
        }

        // Personel sekmesine geçişte yetki kontrolü yapar, paneli açar ve listeyi yeniler
        private void mnuPersonel_Click(object sender, EventArgs e)
        {
            if (!YoneticiVeyaMudurMu())
            {
                MessageBox.Show("Personel yönetimi sadece Yönetici ve Müdür içindir.", "Yetki Uyarısı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PanelleriAyarla("personel");
            PersonelleriListele();
        }

        // Designer'da bağlı boş panel çizim olayı
        private void panelStok_Paint(object sender, PaintEventArgs e)
        {
        }

        // Stok Güncelle sekmesine basıldığında stok panelini öne getirir
        private void mnuStokGuncelle_Click(object sender, EventArgs e)
        {
            PanelleriAyarla("stok");
        }

        // Satış Geçmişi sekmesine basıldığında yetkiyi doğrular, diğer panelleri gizler ve raporları yükler
        private void mnuSatisGecmisi_Click(object sender, EventArgs e)
        {
            if (!YoneticiVeyaMudurMu())
            {
                MessageBox.Show("Satış geçmişi sadece Yönetici ve Müdür tarafından görüntülenebilir.", "Yetki Uyarısı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PanelleriAyarla("gecmis");
            SatisGecmisiVeStokYukle();
        }

        // Günlük personel ciro özetini, satış fiş geçmişini ve güncel stok durumunu MySQL'den çekip tablolara basar
        private void SatisGecmisiVeStokYukle()
        {
            try
            {
                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();

                    // Bugün yapılan satışları personele göre gruplayıp işlem adedi ve toplam ciroyu hesaplar
                    string ozetSql = @"SELECT COALESCE(p.ad_soyad, CONCAT('Personel #', s.personel_id)) AS personel,
                                              COUNT(s.id) AS islem_sayisi,
                                              COALESCE(SUM(s.toplam_tutar), 0) AS gunluk_ciro
                                       FROM satislar s
                                       LEFT JOIN personeller p ON p.id = s.personel_id
                                       WHERE DATE(s.satis_tarihi) = CURDATE()
                                       GROUP BY s.personel_id, p.ad_soyad
                                       ORDER BY gunluk_ciro DESC";

                    DataTable dtOzet = new DataTable();
                    using (MySqlDataAdapter da = new MySqlDataAdapter(ozetSql, baglanti))
                        da.Fill(dtOzet);

                    // En güncel 200 satış fişini ödeme türü ve personel adıyla birlikte listeler
                    string satisSql = @"SELECT s.id AS fis_no,
                                              s.satis_tarihi AS tarih,
                                              COALESCE(p.ad_soyad, CONCAT('Personel #', s.personel_id)) AS personel,
                                              s.odeme_turu,
                                              s.toplam_tutar
                                       FROM satislar s
                                       LEFT JOIN personeller p ON p.id = s.personel_id
                                       ORDER BY s.id DESC
                                       LIMIT 200";

                    DataTable dtSatis = new DataTable();
                    using (MySqlDataAdapter da = new MySqlDataAdapter(satisSql, baglanti))
                        da.Fill(dtSatis);

                    // Kritik/düşük stoklu ürünlerin en üstte görünmesi için stok miktarına göre sıralı takip tablosu çeker
                    string stokSql = @"SELECT id, urun_adi, kategori, birim, fiyat, stok
                                       FROM urunler
                                       ORDER BY stok ASC, urun_adi ASC";

                    DataTable dtStok = new DataTable();
                    using (MySqlDataAdapter da = new MySqlDataAdapter(stokSql, baglanti))
                        da.Fill(dtStok);

                    DataGridView dgvOzet = this.Controls.Find("dgvGunlukOzet", true).FirstOrDefault() as DataGridView;
                    DataGridView dgvGecmis = this.Controls.Find("dgvSatisGecmisi", true).FirstOrDefault() as DataGridView;
                    DataGridView dgvStok = this.Controls.Find("dgvStokTakip", true).FirstOrDefault() as DataGridView;
                    Label lblToplam = this.Controls.Find("lblGunlukToplam", true).FirstOrDefault() as Label;

                    if (dgvOzet != null) dgvOzet.DataSource = dtOzet;
                    if (dgvGecmis != null) dgvGecmis.DataSource = dtSatis;
                    if (dgvStok != null) dgvStok.DataSource = dtStok;

                    // Günlük özet satırlarını toplayıp toplam ciro etiketini günceller
                    if (lblToplam != null)
                    {
                        decimal gunlukGenel = 0M;
                        foreach (DataRow r in dtOzet.Rows)
                            gunlukGenel += Convert.ToDecimal(r["gunluk_ciro"]);

                        lblToplam.Text = $"Bugünkü Toplam Ciro: {gunlukGenel:0.00} ₺";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış geçmişi yüklenirken hata: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bilgisayardan ürün görseli seçtirir, dosya adını gösterir ve PictureBox'ta kilitsiz önizler
        private void btnResimSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Ürün Görseli Seç";
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.webp";

                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                seciliResimKaynakYolu = ofd.FileName;
                lblResimYolu.Text = Path.GetFileName(ofd.FileName);

                using (var fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                using (var img = Image.FromStream(fs))
                {
                    pbUrunResim.Image?.Dispose();
                    pbUrunResim.Image = new Bitmap(img);
                }
            }
        }

        // Seçilen ürün görselini uygulama klasöründeki urun_resimleri altına çakışmayacak adla kopyalar
        private string ResimKlasoruneKopyala(string kaynakYolu, string urunAdi)
        {
            if (string.IsNullOrWhiteSpace(kaynakYolu) || !File.Exists(kaynakYolu))
                return null;

            string hedefKlasor = Path.Combine(Application.StartupPath, "urun_resimleri");
            Directory.CreateDirectory(hedefKlasor);

            string uzanti = Path.GetExtension(kaynakYolu).ToLowerInvariant();
            string temizAd = string.Concat(urunAdi.ToLowerInvariant().Where(char.IsLetterOrDigit));
            if (string.IsNullOrEmpty(temizAd)) temizAd = "urun";

            string dosyaAdi = $"{temizAd}_{DateTime.Now:yyyyMMddHHmmss}{uzanti}";
            string hedefYol = Path.Combine(hedefKlasor, dosyaAdi);

            File.Copy(kaynakYolu, hedefYol, true);
            return Path.Combine("urun_resimleri", dosyaAdi);
        }

        // Stok formundaki metin kutularını, seçili kategoriyi ve görsel önizlemesini sıfırlar
        private void StokAlanlariniTemizle()
        {
            txtUrunAdi.Clear();
            txtFiyat.Clear();
            txtStok.Clear();
            cmbKategori.SelectedIndex = -1;

            seciliResimKaynakYolu = null;
            pbUrunResim.Image?.Dispose();
            pbUrunResim.Image = null;
            lblResimYolu.Text = "Seçilmedi";
        }

        // Girilen ürünü doğrular; varsa stoğunu artırıp fiyat/resim günceller, yoksa yeni ürün ekler
        private void btnUrunKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUrunAdi.Text) || cmbKategori.SelectedIndex == -1)
            {
                MessageBox.Show("Ürün adı ve kategori seçmelisin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtFiyat.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal fiyat) ||
                !decimal.TryParse(txtStok.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal stokMiktari))
            {
                MessageBox.Show("Fiyat ve stok için geçerli sayısal değer gir.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string urunAdi = txtUrunAdi.Text.Trim();
                string kaydedilenResimYolu = ResimKlasoruneKopyala(seciliResimKaynakYolu, urunAdi);

                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();

                    string kontrolSql = "SELECT COUNT(*) FROM urunler WHERE urun_adi = @ad";
                    using (MySqlCommand kontrolCmd = new MySqlCommand(kontrolSql, baglanti))
                    {
                        kontrolCmd.Parameters.AddWithValue("@ad", urunAdi);
                        int varMi = Convert.ToInt32(kontrolCmd.ExecuteScalar());

                        if (varMi > 0)
                        {
                            string guncelleSql = @"UPDATE urunler
                                                   SET kategori = @kat,
                                                       fiyat = @fiyat,
                                                       stok = stok + @stok,
                                                       resim_yolu = COALESCE(@resim, resim_yolu)
                                                   WHERE urun_adi = @ad";
                            using (MySqlCommand cmd = new MySqlCommand(guncelleSql, baglanti))
                            {
                                cmd.Parameters.AddWithValue("@ad", urunAdi);
                                cmd.Parameters.AddWithValue("@kat", cmbKategori.Text);
                                cmd.Parameters.AddWithValue("@fiyat", fiyat);
                                cmd.Parameters.AddWithValue("@stok", stokMiktari);
                                cmd.Parameters.AddWithValue("@resim", (object)kaydedilenResimYolu ?? DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }
                            MessageBox.Show("Ürün stoğu ve fiyatı güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            string ekleSql = @"INSERT INTO urunler (urun_adi, kategori, fiyat, stok, resim_yolu)
                                               VALUES (@ad, @kat, @fiyat, @stok, @resim)";
                            using (MySqlCommand cmd = new MySqlCommand(ekleSql, baglanti))
                            {
                                cmd.Parameters.AddWithValue("@ad", urunAdi);
                                cmd.Parameters.AddWithValue("@kat", cmbKategori.Text);
                                cmd.Parameters.AddWithValue("@fiyat", fiyat);
                                cmd.Parameters.AddWithValue("@stok", stokMiktari);
                                cmd.Parameters.AddWithValue("@resim", (object)kaydedilenResimYolu ?? DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }
                            MessageBox.Show("Yeni ürün stoğa eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

                StokAlanlariniTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok işlemi sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Onay aldıktan sonra ürünü siler; satış geçmişinde bağlıysa (1451) veri bütünlüğü için pasife çekmeyi dener
        private void btnUrunKaldir_Click(object sender, EventArgs e)
        {
            string urunAdi = txtUrunAdi.Text.Trim();

            if (string.IsNullOrWhiteSpace(urunAdi))
            {
                MessageBox.Show("Kaldırmak için ürün adını yazın.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                "\"" + urunAdi + "\" ürününü kaldırmak istediğinize emin misiniz?",
                "Ürün Kaldır",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();

                    string silSql = "DELETE FROM urunler WHERE urun_adi = @ad";
                    using (MySqlCommand cmd = new MySqlCommand(silSql, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@ad", urunAdi);
                        int etkilenen = cmd.ExecuteNonQuery();

                        if (etkilenen > 0)
                        {
                            MessageBox.Show("Ürün kaldırıldı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            StokAlanlariniTemizle();
                        }
                        else
                        {
                            MessageBox.Show("Bu isimde bir ürün bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                try
                {
                    using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                    {
                        baglanti.Open();
                        string pasifSql = "UPDATE urunler SET aktif = 0 WHERE urun_adi = @ad";
                        using (MySqlCommand cmd = new MySqlCommand(pasifSql, baglanti))
                        {
                            cmd.Parameters.AddWithValue("@ad", urunAdi);
                            int etkilenen = cmd.ExecuteNonQuery();
                            if (etkilenen > 0)
                            {
                                MessageBox.Show("Ürün satış geçmişinde bulunduğu için pasife alındı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                StokAlanlariniTemizle();
                                return;
                            }
                        }
                    }
                }
                catch
                {
                }

                MessageBox.Show("Bu ürün satış kayıtlarıyla ilişkili olduğu için doğrudan silinemiyor.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün kaldırılırken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Zorunlu alanları kontrol edip yeni personel kaydını veritabanına ekler ve listeyi yeniler
        private void btnPersonelEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ||
                string.IsNullOrWhiteSpace(txtSifre.Text) ||
                cmbRol.SelectedIndex == -1)
            {
                MessageBox.Show("Ad soyad, kullanıcı adı, şifre ve rol zorunludur.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();
                    string sql = "INSERT INTO personeller (ad_soyad, kullanici_adi, sifre, rol) VALUES (@adSoyad, @kadi, @sifre, @rol)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@adSoyad", txtAdSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@kadi", txtKullaniciAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());
                        cmd.Parameters.AddWithValue("@rol", cmbRol.Text);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Personel eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PersonelAlanlariniTemizle();
                PersonelleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Personel eklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Personel giriş alanlarını ve seçili ID bilgisini başlangıç durumuna döndürür
        private void PersonelAlanlariniTemizle()
        {
            seciliPersonelId = -1;
            txtAdSoyad.Clear();
            txtKullaniciAdi.Clear();
            txtSifre.Clear();
            cmbRol.SelectedIndex = -1;
        }

        // Personelleri ID'ye göre tersten sıralayıp dgvPersoneller tablosunda gösterir
        private void PersonelleriListele()
        {
            try
            {
                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();
                    string sql = "SELECT id, ad_soyad, kullanici_adi, rol FROM personeller ORDER BY id DESC";
                    using (MySqlDataAdapter da = new MySqlDataAdapter(sql, baglanti))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvPersoneller.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Personeller listelenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Seçili personelin ad soyad, kullanıcı adı ve rol bilgilerini günceller
        private void btnPersonelGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliPersonelId <= 0)
            {
                MessageBox.Show("Önce tablodan bir personel seç.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();
                    string sql = "UPDATE personeller SET ad_soyad = @adSoyad, kullanici_adi = @kadi, rol = @rol WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@id", seciliPersonelId);
                        cmd.Parameters.AddWithValue("@adSoyad", txtAdSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@kadi", txtKullaniciAdi.Text.Trim());
                        cmd.Parameters.AddWithValue("@rol", cmbRol.Text);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Personel bilgisi ve yetkisi güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PersonelAlanlariniTemizle();
                PersonelleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Seçili personelin şifresini mevcut rol/bilgilerine dokunmadan yeni değerle günceller
        private void btnSifreYenile_Click(object sender, EventArgs e)
        {
            if (seciliPersonelId <= 0)
            {
                MessageBox.Show("Önce tablodan bir personel seç.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Yeni şifreyi Şifre kutusuna yaz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();
                    string sql = "UPDATE personeller SET sifre = @sifre WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@id", seciliPersonelId);
                        cmd.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Personel şifresi yenilendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSifre.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Şifre yenilenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Onay aldıktan sonra seçili personeli veritabanından siler ve tabloyu günceller
        private void btnPersonelSil_Click(object sender, EventArgs e)
        {
            if (seciliPersonelId <= 0)
            {
                MessageBox.Show("Önce tablodan bir personel seç.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili personeli silmek istediğine emin misin?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();
                    string sql = "DELETE FROM personeller WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@id", seciliPersonelId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Personel kaydı silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PersonelAlanlariniTemizle();
                PersonelleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tabloda tıklanan personel satırını düzenleme kutularına aktarır; güvenlik için şifre kutusunu boşaltır
        private void dgvPersoneller_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPersoneller.Rows[e.RowIndex].Cells["id"].Value != null)
            {
                DataGridViewRow row = dgvPersoneller.Rows[e.RowIndex];
                seciliPersonelId = Convert.ToInt32(row.Cells["id"].Value);
                txtAdSoyad.Text = row.Cells["ad_soyad"].Value?.ToString();
                txtKullaniciAdi.Text = row.Cells["kullanici_adi"].Value?.ToString();
                cmbRol.Text = row.Cells["rol"].Value?.ToString();
                txtSifre.Clear();
            }
        }

        // Yönetim penceresini gizleyip Satış Ekranını kalıcı (ShowDialog) açar; kapanınca geri döner
        private void mnuSatisEkrani_Click(object sender, EventArgs e)
        {
            this.Hide();
            Satis_Ekrani satisFormu = new Satis_Ekrani();
            satisFormu.ShowDialog();
            this.Show();
        }

        // Menüdeki Türkçe isimli Satış Ekranı kısayolunu aynı akışa yönlendirir
        private void satışEkranıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Satis_Ekrani satisFormu = new Satis_Ekrani();
            satisFormu.ShowDialog();
            this.Show();
        }

        // Onay sonrası geçici verileri temizler, giriş ekranını açar ve yönetim penceresini kapatır
        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show(
                "Yönetim panelinden çıkış yapmak istiyor musunuz?",
                "Çıkış Yap",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            PersonelAlanlariniTemizle();
            dgvPersoneller.DataSource = null;

            Form_giris girisFormu = new Form_giris();
            girisFormu.StartPosition = FormStartPosition.CenterScreen;
            girisFormu.Show();

            this.Hide();
            this.Close();
        }

        // Designer'da eski isimle bağlı kalmış resim seçme olayını ana metoda yönlendirir
        private void btnResimSec_Click_1(object sender, EventArgs e)
        {
            btnResimSec_Click(sender, e);
        }

        // Designer'da Click olayı btn_urun_kaldir_Click olarak bağlıysa tek noktaya (btnUrunKaldir_Click) yönlendirir
        private void btn_urun_kaldir_Click(object sender, EventArgs e)
        {
            btnUrunKaldir_Click(sender, e);
        }
    }
}
