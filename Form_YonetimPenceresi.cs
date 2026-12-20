using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manav_otomasyonu
{
    public partial class Form_YonetimPenceresi : Form
    {
        private int seciliPersonelId = -1;
        public Form_YonetimPenceresi()
        {
            InitializeComponent();
            

            InitializeComponent();

            // --- BURAYA YAPIŞTIRACAKSIN ---
            panelStok.Visible = true;       // Açılışta Stok paneli açık gelsin
            panelPersonel.Visible = false;  // Personel paneli gizli dursun
            panelStok.BringToFront();       // Stok panelini öne getirir
            // --- YAPIŞTIRMA BİTİŞİ ---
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
                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();

                    string kontrolSql = "SELECT COUNT(*) FROM urunler WHERE urun_adi = @ad";
                    using (MySqlCommand kontrolCmd = new MySqlCommand(kontrolSql, baglanti))
                    {
                        kontrolCmd.Parameters.AddWithValue("@ad", txtUrunAdi.Text.Trim());
                        int varMi = Convert.ToInt32(kontrolCmd.ExecuteScalar());

                        if (varMi > 0)
                        {
                            string guncelleSql = "UPDATE urunler SET kategori = @kat, fiyat = @fiyat, stok = stok + @stok WHERE urun_adi = @ad";
                            using (MySqlCommand cmd = new MySqlCommand(guncelleSql, baglanti))
                            {
                                cmd.Parameters.AddWithValue("@ad", txtUrunAdi.Text.Trim());
                                cmd.Parameters.AddWithValue("@kat", cmbKategori.Text);
                                cmd.Parameters.AddWithValue("@fiyat", fiyat);
                                cmd.Parameters.AddWithValue("@stok", stokMiktari);
                                cmd.ExecuteNonQuery();
                            }
                            MessageBox.Show("Ürün stoğu ve fiyatı güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            string ekleSql = "INSERT INTO urunler (urun_adi, kategori, fiyat, stok) VALUES (@ad, @kat, @fiyat, @stok)";
                            using (MySqlCommand cmd = new MySqlCommand(ekleSql, baglanti))
                            {
                                cmd.Parameters.AddWithValue("@ad", txtUrunAdi.Text.Trim());
                                cmd.Parameters.AddWithValue("@kat", cmbKategori.Text);
                                cmd.Parameters.AddWithValue("@fiyat", fiyat);
                                cmd.Parameters.AddWithValue("@stok", stokMiktari);
                                cmd.ExecuteNonQuery();
                            }
                            MessageBox.Show("Yeni ürün stoğa eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

                txtUrunAdi.Clear();
                txtFiyat.Clear();
                txtStok.Clear();
                cmbKategori.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok işlemi sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        // Formdaki giriş kutularını ve seçili personel kaydını sıfırlar
        private void PersonelAlanlariniTemizle()
        {
            seciliPersonelId = -1;       // Seçili personel kaydı kalmadığını gösterir
            txtAdSoyad.Clear();          // Ad Soyad kutusunu temizler
            txtKullaniciAdi.Clear();     // Kullanıcı Adı kutusunu temizler
            txtSifre.Clear();            // Şifre kutusunu temizler
            cmbRol.SelectedIndex = -1;   // Rol/Yetki seçimini kaldırır
        }

        // Personel tablosundaki kayıtları çekip DataGridView tablosunda gösterir
        private void PersonelleriListele()
        {
            try
            {
                // DbBaglanti üzerinden MySQL bağlantısını alır ve açar
                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();

                    // Tabloda göstermek için gerekli sütunları seçer
                    string sql = "SELECT id, ad_soyad, kullanici_adi, rol FROM personeller";

                    // Sorgu sonucunu DataTable'a doldurup tabloya (dgvPersoneller) bağlar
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
                // Hata oluşursa mesaj kutusunda gösterir
                MessageBox.Show("Personeller listelenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
            // Seçili personelin ad soyad, kullanıcı adı ve rol/yetki bilgisini günceller
private void btnPersonelGuncelle_Click(object sender, EventArgs e)
        {
            // Tablodan bir satır seçilmemişse kullanıcıyı uyarır
            if (seciliPersonelId <= 0)
            {
                MessageBox.Show("Önce tablodan bir personel seç.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // MySQL bağlantısını açar ve seçili id'ye göre kayıt bilgilerini günceller
                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();
                    string sql = "UPDATE personeller SET ad_soyad = @adSoyad, kullanici_adi = @kadi, rol = @rol WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@id", seciliPersonelId);                  // Güncellenecek personelin ID'si
                        cmd.Parameters.AddWithValue("@adSoyad", txtAdSoyad.Text.Trim());       // Yeni ad soyad
                        cmd.Parameters.AddWithValue("@kadi", txtKullaniciAdi.Text.Trim()); // Yeni kullanıcı adı
                        cmd.Parameters.AddWithValue("@rol", cmbRol.Text);                   // Yeni yetki / rol
                        cmd.ExecuteNonQuery();                                              // Güncelleme sorgusunu çalıştırır
                    }
                }

                MessageBox.Show("Personel bilgisi ve yetkisi güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PersonelAlanlariniTemizle(); // Kutuları temizler ve seçimi sıfırlar
                PersonelleriListele();        // Tabloyu güncel verilerle yeniler
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
            // Seçili personelin sadece şifresini yeni girilen değerle günceller
private void btnSifreYenile_Click(object sender, EventArgs e)
        {
            // Personel seçilmemişse işlemi durdurur
            if (seciliPersonelId <= 0)
            {
                MessageBox.Show("Önce tablodan bir personel seç.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Yeni şifre yazılmadıysa uyarır
            if (string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Yeni şifreyi Şifre kutusuna yaz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Seçili personelin sifre sütununu günceller
                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();
                    string sql = "UPDATE personeller SET sifre = @sifre WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@id", seciliPersonelId);             // Şifresi değişecek personel ID'si
                        cmd.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim()); // Yeni şifre
                        cmd.ExecuteNonQuery();                                         // Sorguyu çalıştırır
                    }
                }

                MessageBox.Show("Personel şifresi yenilendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSifre.Clear(); // Şifre kutusunu boşaltır
            }
            catch (Exception ex)
            {
                MessageBox.Show("Şifre yenilenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Onay aldıktan sonra seçili personeli veritabanından siler
        private void btnPersonelSil_Click(object sender, EventArgs e)
        {
            // Personel seçilmemişse uyarır
            if (seciliPersonelId <= 0)
            {
                MessageBox.Show("Önce tablodan bir personel seç.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Yanlışlıkla silmeyi önlemek için onay ister
            DialogResult onay = MessageBox.Show("Seçili personeli silmek istediğine emin misin?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            try
            {
                // Seçili id'ye ait kaydı personeller tablosundan siler
                using (MySqlConnection baglanti = DbBaglanti.BaglantiAl())
                {
                    baglanti.Open();
                    string sql = "DELETE FROM personeller WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, baglanti))
                    {
                        cmd.Parameters.AddWithValue("@id", seciliPersonelId); // Silinecek personel ID'si
                        cmd.ExecuteNonQuery();                               // Silme sorgusunu çalıştırır
                    }
                }

                MessageBox.Show("Personel kaydı silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PersonelAlanlariniTemizle(); // Kutuları ve seçimi sıfırlar
                PersonelleriListele();        // Tabloyu günceller
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
            // Tablodaki bir satıra tıklandığında personel bilgilerini kutulara doldurur ve ID'yi kaydeder
private void dgvPersoneller_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlık satırına (-1) veya boş satıra tıklanmadığından emin olur
            if (e.RowIndex >= 0 && dgvPersoneller.Rows[e.RowIndex].Cells["id"].Value != null)
            {
                DataGridViewRow row = dgvPersoneller.Rows[e.RowIndex];                        // Tıklanan satır
                seciliPersonelId = Convert.ToInt32(row.Cells["id"].Value);                   // Seçili personelin ID'si
                txtAdSoyad.Text = row.Cells["ad_soyad"].Value?.ToString();                   // Ad Soyad kutusunu doldurur
                txtKullaniciAdi.Text = row.Cells["kullanici_adi"].Value?.ToString();         // Kullanıcı Adı kutusunu doldurur
                cmbRol.Text = row.Cells["rol"].Value?.ToString();                            // Rol kutusunu seçili yapar
                txtSifre.Clear();                                                              // Yeni şifre girilecekse kutuyu boşaltır
            }
        }

       
            private void mnuSatisEkrani_Click(object sender, EventArgs e)
        {
            this.Hide();
            Satis_Ekrani satisFormu = new Satis_Ekrani();
            satisFormu.ShowDialog();
            this.Show(); // Satış ekranı kapanınca yönetim ekranına geri dönsün
        }
        private void satışEkranıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Satis_Ekrani satisFormu = new Satis_Ekrani();
            satisFormu.ShowDialog();
            this.Show();
        }
    }
    }
    
    
    
