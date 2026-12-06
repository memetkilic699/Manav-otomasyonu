using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector; // En üstteki using satırlarının arasına ekle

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
            string kullaniciAdi = txt_kullanici_adi.Text.Trim();
            string parola = txt_parola.Text;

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
                    string sql = @"SELECT personel_id, ad_soyad, gorev 
                           FROM kullanicilar 
                           WHERE kullanici_adi = @kadi AND sifre = @sifre 
                           LIMIT 1";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@kadi", kullaniciAdi);
                        cmd.Parameters.AddWithValue("@sifre", parola);

                        using (var dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                int personelId = Convert.ToInt32(dr["personel_id"]);
                                string adSoyad = dr["ad_soyad"].ToString();
                                string gorev = dr["gorev"].ToString(); // Mudur, Kasiyer, Cavus

                                MessageBox.Show($"Hoş geldiniz {adSoyad} ({gorev})", "Giriş Başarılı",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Şimdilik parametresiz Form_baslangic açmak istersen bu 3 satırı kullan:
                                Satis_Ekrani form_Baslangic = new Satis_Ekrani();
                                this.Hide();
                                form_Baslangic.ShowDialog();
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
    }
}
