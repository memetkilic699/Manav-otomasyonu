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
            var KullaniciAdi = txt_kullanici_adi.Text;
            var Parola = txt_parola.Text;
            if (KullaniciAdi == "memet" && Parola == "1234") 
            {
                MessageBox.Show("Giriş Başarılı");
                Form_baslangic form_Baslangic = new Form_baslangic();
                this.Close();
                form_Baslangic.Show();
            }
            else 
            {
                MessageBox.Show("Kullanıcı Adı veya Parola hatalı");
                

            }
      
         }
    }
}
