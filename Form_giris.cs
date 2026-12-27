using MySqlConnector;
using System;
using System.Windows.Forms;

namespace Manav_otomasyonu
{
    public partial class Form_giris : Form
    {
        public Form_giris()
        {
            InitializeComponent();
        }

        private void Form_giriş_Load(object sender, EventArgs e)
        {
        }

        private void btn_giris_yap_Click(object sender, EventArgs e)
        {
            // Kullanıcının girdiği kullanıcı adı ve şifreyi al
            string kullaniciAdi = txt_kullanici_adi.Text.Trim();
            string parola = txt_parola.Text;

            // Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(parola))
            {
                MessageBox.Show("Kullanıcı adı ve parola boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DbBaglanti.BaglantiAl())
                {
                    conn.Open();

                    // 'personeller' tablosundaki gerçek sütun adları: id, ad_soyad, rol
                    string sql = @"SELECT id, ad_soyad, rol
                                   FROM personeller
                                   WHERE kullanici_adi = @kadi
                                     AND sifre = @sifre
                                     AND aktif = 1
                                   LIMIT 1";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);
                        cmd.Parameters.AddWithValue("@sifre", parola);

                        using (var dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                int personelId = Convert.ToInt32(dr["id"]);
                                string adSoyad = dr["ad_soyad"].ToString();
                                string rol = dr["rol"].ToString();

                                MessageBox.Show($"Hoş geldiniz {adSoyad} ({rol})", "Giriş Başarılı",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                                this.Hide();

                                // Mudur, Yonetici (ve Türkçe karşılıkları) veya admin ise yönetim ekranına yönlendir
                                if (YonetimYetkisiVarMi(rol, kullaniciAdi))
                                {
                                    Form_YonetimPenceresi yonetimFormu = new Form_YonetimPenceresi();
                                    yonetimFormu.ShowDialog();
                                }
                                else
                                {
                                    Satis_Ekrani satisFormu = new Satis_Ekrani();
                                    satisFormu.ShowDialog();
                                }

                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Kullanıcı adı veya parola hatalı.", "Hata",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool YonetimYetkisiVarMi(string rol, string kullaniciAdi)
        {
            string r = (rol ?? "").Trim().ToLowerInvariant();
            string kadi = (kullaniciAdi ?? "").Trim().ToLowerInvariant();

            return r == "mudur"
                || r == "müdür"
                || r == "yonetici"
                || r == "yönetici"
                || kadi == "admin";
        }
    }
}
