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
        private int seciliPersonelId = -1;
        private string seciliResimKaynakYolu = null;

        public Form_YonetimPenceresi()
        {
            InitializeComponent();

            // Açılışta Stok paneli açık gelsin, Personel paneli gizli dursun
            panelStok.Visible = true;
            panelPersonel.Visible = false;
            panelStok.BringToFront();

            // Designer'da farklı bir Click olayı bağlıysa tek noktaya yönlendir
            btnResimSec.Click -= btnResimSec_Click_1;
            btnResimSec.Click -= btnResimSec_Click;
            btnResimSec.Click += btnResimSec_Click;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            PersonelleriListele();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void lblUrunAdi_Click(object sender, EventArgs e)
        {

        }

        private void lblUrunAdi_Click_1(object sender, EventArgs e)
        {

        }

        private void mnuPersonel_Click(object sender, EventArgs e)
        {
            panelPersonel.Visible = true;
            panelStok.Visible = false;
            panelPersonel.BringToFront();
            PersonelleriListele();
        }

        private void panelStok_Paint(object sender, PaintEventArgs e)
        {

        }

        private void mnuStokGuncelle_Click(object sender, EventArgs e)
        {
            panelStok.Visible = true;
            panelPersonel.Visible = false;
            panelStok.BringToFront();
        }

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

        // Yanlış veya fazla eklenen ürünü onay alarak kaldırır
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
                // Satış/ilişkili kaydı varsa silme yerine pasife çekmeyi dene (urunler tablosunda aktif sütunu varsa)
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
                    // aktif sütunu yoksa ana hatayı göster
                }

                MessageBox.Show("Bu ürün satış kayıtlarıyla ilişkili olduğu için doğrudan silinemiyor.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün kaldırılırken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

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

        private void PersonelAlanlariniTemizle()
        {
            seciliPersonelId = -1;
            txtAdSoyad.Clear();
            txtKullaniciAdi.Clear();
            txtSifre.Clear();
            cmbRol.SelectedIndex = -1;
        }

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

        private void mnuSatisEkrani_Click(object sender, EventArgs e)
        {
            this.Hide();
            Satis_Ekrani satisFormu = new Satis_Ekrani();
            satisFormu.ShowDialog();
            this.Show();
        }

        private void satışEkranıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Satis_Ekrani satisFormu = new Satis_Ekrani();
            satisFormu.ShowDialog();
            this.Show();
        }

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

        private void btnResimSec_Click_1(object sender, EventArgs e)
        {
            btnResimSec_Click(sender, e);
        }

        // Designer'da Click olayı btn_urun_kaldir_Click olarak bağlıysa da tek noktaya yönlendir
        private void btn_urun_kaldir_Click(object sender, EventArgs e)
        {
            btnUrunKaldir_Click(sender, e);
        }
    }
}
