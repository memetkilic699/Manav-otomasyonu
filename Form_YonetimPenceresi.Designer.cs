namespace Manav_otomasyonu
{
    partial class Form_YonetimPenceresi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelStok = new System.Windows.Forms.Panel();
            this.btn_urun_kaldir = new System.Windows.Forms.Button();
            this.lblResimYolu = new System.Windows.Forms.Label();
            this.pbUrunResim = new System.Windows.Forms.PictureBox();
            this.btnResimSec = new System.Windows.Forms.Button();
            this.btnUrunKaydet = new System.Windows.Forms.Button();
            this.txtStok = new System.Windows.Forms.TextBox();
            this.lblStok = new System.Windows.Forms.Label();
            this.txtFiyat = new System.Windows.Forms.TextBox();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.txtUrunAdi = new System.Windows.Forms.TextBox();
            this.lblUrunAdi = new System.Windows.Forms.Label();
            this.panelPersonel = new System.Windows.Forms.Panel();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.btnPersonelSil = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.btnSifreYenile = new System.Windows.Forms.Button();
            this.btnPersonelGuncelle = new System.Windows.Forms.Button();
            this.btnPersonelEkle = new System.Windows.Forms.Button();
            this.cmbRol = new System.Windows.Forms.ComboBox();
            this.lblRol = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.dgvPersoneller = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuStokGuncelle = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPersonel = new System.Windows.Forms.ToolStripMenuItem();
            this.satışEkranıToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSatisGecmisi = new System.Windows.Forms.ToolStripMenuItem();
            this.panelSatisGecmisi = new System.Windows.Forms.Panel();
            this.lblGunlukOzetBaslik = new System.Windows.Forms.Label();
            this.dgvGunlukOzet = new System.Windows.Forms.DataGridView();
            this.lblSatisGecmisiBaslik = new System.Windows.Forms.Label();
            this.lblGunlukToplam = new System.Windows.Forms.Label();
            this.dgvSatisGecmisi = new System.Windows.Forms.DataGridView();
            this.lblStokTakipBaslik = new System.Windows.Forms.Label();
            this.dgvStokTakip = new System.Windows.Forms.DataGridView();
            this.panelStok.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbUrunResim)).BeginInit();
            this.panelPersonel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersoneller)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.panelSatisGecmisi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGunlukOzet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatisGecmisi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokTakip)).BeginInit();
            this.SuspendLayout();
            // 
            // panelStok
            // 
            this.panelStok.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelStok.Controls.Add(this.btn_urun_kaldir);
            this.panelStok.Controls.Add(this.lblResimYolu);
            this.panelStok.Controls.Add(this.pbUrunResim);
            this.panelStok.Controls.Add(this.btnResimSec);
            this.panelStok.Controls.Add(this.btnUrunKaydet);
            this.panelStok.Controls.Add(this.txtStok);
            this.panelStok.Controls.Add(this.lblStok);
            this.panelStok.Controls.Add(this.txtFiyat);
            this.panelStok.Controls.Add(this.lblFiyat);
            this.panelStok.Controls.Add(this.cmbKategori);
            this.panelStok.Controls.Add(this.lblKategori);
            this.panelStok.Controls.Add(this.txtUrunAdi);
            this.panelStok.Controls.Add(this.lblUrunAdi);
            this.panelStok.Location = new System.Drawing.Point(15, 35);
            this.panelStok.Name = "panelStok";
            this.panelStok.Size = new System.Drawing.Size(620, 355);
            this.panelStok.TabIndex = 1;
            this.panelStok.Paint += new System.Windows.Forms.PaintEventHandler(this.panelStok_Paint);
            // 
            // btn_urun_kaldir
            // 
            this.btn_urun_kaldir.BackColor = System.Drawing.Color.Red;
            this.btn_urun_kaldir.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_urun_kaldir.Location = new System.Drawing.Point(115, 248);
            this.btn_urun_kaldir.Name = "btn_urun_kaldir";
            this.btn_urun_kaldir.Size = new System.Drawing.Size(220, 38);
            this.btn_urun_kaldir.TabIndex = 12;
            this.btn_urun_kaldir.Text = "Ürün Kaldır";
            this.btn_urun_kaldir.UseVisualStyleBackColor = false;
            this.btn_urun_kaldir.Click += new System.EventHandler(this.btn_urun_kaldir_Click);
            // 
            // lblResimYolu
            // 
            this.lblResimYolu.AutoSize = true;
            this.lblResimYolu.ForeColor = System.Drawing.Color.DimGray;
            this.lblResimYolu.Location = new System.Drawing.Point(418, 190);
            this.lblResimYolu.Name = "lblResimYolu";
            this.lblResimYolu.Size = new System.Drawing.Size(67, 16);
            this.lblResimYolu.TabIndex = 11;
            this.lblResimYolu.Text = "Seçilmedi";
            // 
            // pbUrunResim
            // 
            this.pbUrunResim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbUrunResim.Location = new System.Drawing.Point(400, 37);
            this.pbUrunResim.Name = "pbUrunResim";
            this.pbUrunResim.Size = new System.Drawing.Size(96, 96);
            this.pbUrunResim.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbUrunResim.TabIndex = 10;
            this.pbUrunResim.TabStop = false;
            // 
            // btnResimSec
            // 
            this.btnResimSec.Location = new System.Drawing.Point(400, 145);
            this.btnResimSec.Name = "btnResimSec";
            this.btnResimSec.Size = new System.Drawing.Size(96, 33);
            this.btnResimSec.TabIndex = 9;
            this.btnResimSec.Text = "Resim Seç";
            this.btnResimSec.UseVisualStyleBackColor = true;
            this.btnResimSec.Click += new System.EventHandler(this.btnResimSec_Click_1);
            // 
            // btnUrunKaydet
            // 
            this.btnUrunKaydet.BackColor = System.Drawing.Color.Lime;
            this.btnUrunKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUrunKaydet.Location = new System.Drawing.Point(115, 190);
            this.btnUrunKaydet.Name = "btnUrunKaydet";
            this.btnUrunKaydet.Size = new System.Drawing.Size(220, 38);
            this.btnUrunKaydet.TabIndex = 8;
            this.btnUrunKaydet.Text = "Stok / Ürün Kaydet";
            this.btnUrunKaydet.UseVisualStyleBackColor = false;
            this.btnUrunKaydet.Click += new System.EventHandler(this.btnUrunKaydet_Click);
            // 
            // txtStok
            // 
            this.txtStok.Location = new System.Drawing.Point(115, 142);
            this.txtStok.Name = "txtStok";
            this.txtStok.Size = new System.Drawing.Size(140, 22);
            this.txtStok.TabIndex = 7;
            // 
            // lblStok
            // 
            this.lblStok.Location = new System.Drawing.Point(25, 145);
            this.lblStok.Name = "lblStok";
            this.lblStok.Size = new System.Drawing.Size(80, 20);
            this.lblStok.TabIndex = 6;
            this.lblStok.Text = "Stok (Kg):";
            // 
            // txtFiyat
            // 
            this.txtFiyat.Location = new System.Drawing.Point(115, 102);
            this.txtFiyat.Name = "txtFiyat";
            this.txtFiyat.Size = new System.Drawing.Size(140, 22);
            this.txtFiyat.TabIndex = 5;
            // 
            // lblFiyat
            // 
            this.lblFiyat.Location = new System.Drawing.Point(25, 105);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.Size = new System.Drawing.Size(85, 20);
            this.lblFiyat.TabIndex = 4;
            this.lblFiyat.Text = "Fiyat (TL/Kg):";
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Items.AddRange(new object[] {
            "Meyve",
            "Sebze",
            "Yeşillik"});
            this.cmbKategori.Location = new System.Drawing.Point(128, 61);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(220, 24);
            this.cmbKategori.TabIndex = 3;
            // 
            // lblKategori
            // 
            this.lblKategori.Location = new System.Drawing.Point(25, 65);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(80, 20);
            this.lblKategori.TabIndex = 2;
            this.lblKategori.Text = "Kategori:";
            // 
            // txtUrunAdi
            // 
            this.txtUrunAdi.Location = new System.Drawing.Point(115, 22);
            this.txtUrunAdi.Name = "txtUrunAdi";
            this.txtUrunAdi.Size = new System.Drawing.Size(220, 22);
            this.txtUrunAdi.TabIndex = 1;
            // 
            // lblUrunAdi
            // 
            this.lblUrunAdi.Location = new System.Drawing.Point(25, 25);
            this.lblUrunAdi.Name = "lblUrunAdi";
            this.lblUrunAdi.Size = new System.Drawing.Size(80, 20);
            this.lblUrunAdi.TabIndex = 0;
            this.lblUrunAdi.Text = "Ürün Adı :";
            // 
            // panelPersonel
            // 
            this.panelPersonel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelPersonel.Controls.Add(this.btnCikisYap);
            this.panelPersonel.Controls.Add(this.btnPersonelSil);
            this.panelPersonel.Controls.Add(this.button4);
            this.panelPersonel.Controls.Add(this.btnSifreYenile);
            this.panelPersonel.Controls.Add(this.btnPersonelGuncelle);
            this.panelPersonel.Controls.Add(this.btnPersonelEkle);
            this.panelPersonel.Controls.Add(this.cmbRol);
            this.panelPersonel.Controls.Add(this.lblRol);
            this.panelPersonel.Controls.Add(this.txtSifre);
            this.panelPersonel.Controls.Add(this.lblSifre);
            this.panelPersonel.Controls.Add(this.txtKullaniciAdi);
            this.panelPersonel.Controls.Add(this.lblKullaniciAdi);
            this.panelPersonel.Controls.Add(this.txtAdSoyad);
            this.panelPersonel.Controls.Add(this.lblAdSoyad);
            this.panelPersonel.Controls.Add(this.dgvPersoneller);
            this.panelPersonel.Location = new System.Drawing.Point(15, 35);
            this.panelPersonel.Name = "panelPersonel";
            this.panelPersonel.Size = new System.Drawing.Size(620, 355);
            this.panelPersonel.TabIndex = 2;
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.BackColor = System.Drawing.Color.Red;
            this.btnCikisYap.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCikisYap.Location = new System.Drawing.Point(205, 313);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(209, 28);
            this.btnCikisYap.TabIndex = 14;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.UseVisualStyleBackColor = false;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);
            // 
            // btnPersonelSil
            // 
            this.btnPersonelSil.Location = new System.Drawing.Point(459, 272);
            this.btnPersonelSil.Name = "btnPersonelSil";
            this.btnPersonelSil.Size = new System.Drawing.Size(144, 35);
            this.btnPersonelSil.TabIndex = 13;
            this.btnPersonelSil.Text = "Personel Çıkar";
            this.btnPersonelSil.UseVisualStyleBackColor = true;
            this.btnPersonelSil.Click += new System.EventHandler(this.btnPersonelSil_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(526, 295);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(8, 8);
            this.button4.TabIndex = 12;
            this.button4.Text = "button4";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // btnSifreYenile
            // 
            this.btnSifreYenile.Location = new System.Drawing.Point(321, 272);
            this.btnSifreYenile.Name = "btnSifreYenile";
            this.btnSifreYenile.Size = new System.Drawing.Size(130, 35);
            this.btnSifreYenile.TabIndex = 11;
            this.btnSifreYenile.Text = "Şifre Yenile";
            this.btnSifreYenile.UseVisualStyleBackColor = true;
            this.btnSifreYenile.Click += new System.EventHandler(this.btnSifreYenile_Click);
            // 
            // btnPersonelGuncelle
            // 
            this.btnPersonelGuncelle.Location = new System.Drawing.Point(158, 272);
            this.btnPersonelGuncelle.Name = "btnPersonelGuncelle";
            this.btnPersonelGuncelle.Size = new System.Drawing.Size(155, 35);
            this.btnPersonelGuncelle.TabIndex = 10;
            this.btnPersonelGuncelle.Text = "Bilgi / Yetki Güncelle";
            this.btnPersonelGuncelle.UseVisualStyleBackColor = true;
            this.btnPersonelGuncelle.Click += new System.EventHandler(this.btnPersonelGuncelle_Click);
            // 
            // btnPersonelEkle
            // 
            this.btnPersonelEkle.Location = new System.Drawing.Point(15, 272);
            this.btnPersonelEkle.Name = "btnPersonelEkle";
            this.btnPersonelEkle.Size = new System.Drawing.Size(135, 35);
            this.btnPersonelEkle.TabIndex = 9;
            this.btnPersonelEkle.Text = "Personel Ekle";
            this.btnPersonelEkle.UseVisualStyleBackColor = true;
            this.btnPersonelEkle.Click += new System.EventHandler(this.btnPersonelEkle_Click);
            // 
            // cmbRol
            // 
            this.cmbRol.FormattingEnabled = true;
            this.cmbRol.Items.AddRange(new object[] {
            "Mudur",
            "Kasiyer",
            "Cavus"});
            this.cmbRol.Location = new System.Drawing.Point(405, 225);
            this.cmbRol.Name = "cmbRol";
            this.cmbRol.Size = new System.Drawing.Size(198, 24);
            this.cmbRol.TabIndex = 8;
            // 
            // lblRol
            // 
            this.lblRol.Location = new System.Drawing.Point(310, 228);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(90, 20);
            this.lblRol.TabIndex = 7;
            this.lblRol.Text = "Yetki (Rol):";
            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(105, 225);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(185, 22);
            this.txtSifre.TabIndex = 6;
            // 
            // lblSifre
            // 
            this.lblSifre.Location = new System.Drawing.Point(15, 228);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(85, 20);
            this.lblSifre.TabIndex = 5;
            this.lblSifre.Text = "Şifre:";
            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.Location = new System.Drawing.Point(405, 185);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(198, 22);
            this.txtKullaniciAdi.TabIndex = 4;
            // 
            // lblKullaniciAdi
            // 
            this.lblKullaniciAdi.Location = new System.Drawing.Point(310, 188);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(90, 20);
            this.lblKullaniciAdi.TabIndex = 3;
            this.lblKullaniciAdi.Text = "Kullanıcı Adı:";
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.Location = new System.Drawing.Point(105, 185);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(185, 22);
            this.txtAdSoyad.TabIndex = 2;
            // 
            // lblAdSoyad
            // 
            this.lblAdSoyad.Location = new System.Drawing.Point(15, 188);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(85, 20);
            this.lblAdSoyad.TabIndex = 1;
            this.lblAdSoyad.Text = "Ad Soyad:";
            // 
            // dgvPersoneller
            // 
            this.dgvPersoneller.AllowUserToAddRows = false;
            this.dgvPersoneller.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPersoneller.Location = new System.Drawing.Point(15, 15);
            this.dgvPersoneller.MultiSelect = false;
            this.dgvPersoneller.Name = "dgvPersoneller";
            this.dgvPersoneller.ReadOnly = true;
            this.dgvPersoneller.RowHeadersWidth = 51;
            this.dgvPersoneller.RowTemplate.Height = 24;
            this.dgvPersoneller.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPersoneller.Size = new System.Drawing.Size(588, 155);
            this.dgvPersoneller.TabIndex = 0;
            this.dgvPersoneller.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPersoneller_CellClick);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuStokGuncelle,
            this.mnuPersonel,
            this.satışEkranıToolStripMenuItem,
            this.mnuSatisGecmisi});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1472, 28);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuStokGuncelle
            // 
            this.mnuStokGuncelle.Name = "mnuStokGuncelle";
            this.mnuStokGuncelle.Size = new System.Drawing.Size(113, 24);
            this.mnuStokGuncelle.Text = "Stok Güncelle";
            this.mnuStokGuncelle.Click += new System.EventHandler(this.mnuStokGuncelle_Click);
            // 
            // mnuPersonel
            // 
            this.mnuPersonel.Name = "mnuPersonel";
            this.mnuPersonel.Size = new System.Drawing.Size(78, 24);
            this.mnuPersonel.Text = "Personel";
            this.mnuPersonel.Click += new System.EventHandler(this.mnuPersonel_Click);
            // 
            // satışEkranıToolStripMenuItem
            // 
            this.satışEkranıToolStripMenuItem.Name = "satışEkranıToolStripMenuItem";
            this.satışEkranıToolStripMenuItem.Size = new System.Drawing.Size(98, 24);
            this.satışEkranıToolStripMenuItem.Text = "Satış Ekranı";
            this.satışEkranıToolStripMenuItem.Click += new System.EventHandler(this.satışEkranıToolStripMenuItem_Click);
            // 
            // mnuSatisGecmisi
            // 
            this.mnuSatisGecmisi.Name = "mnuSatisGecmisi";
            this.mnuSatisGecmisi.Size = new System.Drawing.Size(110, 24);
            this.mnuSatisGecmisi.Text = "Satış Geçmişi";
            // 
            // panelSatisGecmisi
            // 
            this.panelSatisGecmisi.Controls.Add(this.dgvStokTakip);
            this.panelSatisGecmisi.Controls.Add(this.lblStokTakipBaslik);
            this.panelSatisGecmisi.Controls.Add(this.dgvSatisGecmisi);
            this.panelSatisGecmisi.Controls.Add(this.lblGunlukToplam);
            this.panelSatisGecmisi.Controls.Add(this.lblSatisGecmisiBaslik);
            this.panelSatisGecmisi.Controls.Add(this.dgvGunlukOzet);
            this.panelSatisGecmisi.Controls.Add(this.lblGunlukOzetBaslik);
            this.panelSatisGecmisi.Location = new System.Drawing.Point(655, 35);
            this.panelSatisGecmisi.Name = "panelSatisGecmisi";
            this.panelSatisGecmisi.Size = new System.Drawing.Size(817, 540);
            this.panelSatisGecmisi.TabIndex = 4;
            // 
            // lblGunlukOzetBaslik
            // 
            this.lblGunlukOzetBaslik.Location = new System.Drawing.Point(16, 12);
            this.lblGunlukOzetBaslik.Name = "lblGunlukOzetBaslik";
            this.lblGunlukOzetBaslik.Size = new System.Drawing.Size(280, 22);
            this.lblGunlukOzetBaslik.TabIndex = 0;
            this.lblGunlukOzetBaslik.Text = "Günlük Personel Satış Özeti";
            // 
            // dgvGunlukOzet
            // 
            this.dgvGunlukOzet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGunlukOzet.Location = new System.Drawing.Point(16, 38);
            this.dgvGunlukOzet.Name = "dgvGunlukOzet";
            this.dgvGunlukOzet.RowHeadersWidth = 51;
            this.dgvGunlukOzet.RowTemplate.Height = 24;
            this.dgvGunlukOzet.Size = new System.Drawing.Size(400, 205);
            this.dgvGunlukOzet.TabIndex = 1;
            // 
            // lblSatisGecmisiBaslik
            // 
            this.lblSatisGecmisiBaslik.Location = new System.Drawing.Point(16, 255);
            this.lblSatisGecmisiBaslik.Name = "lblSatisGecmisiBaslik";
            this.lblSatisGecmisiBaslik.Size = new System.Drawing.Size(190, 22);
            this.lblSatisGecmisiBaslik.TabIndex = 5;
            this.lblSatisGecmisiBaslik.Text = "Satış Geçmişi (Fişler)";
            // 
            // lblGunlukToplam
            // 
            this.lblGunlukToplam.Location = new System.Drawing.Point(212, 255);
            this.lblGunlukToplam.Name = "lblGunlukToplam";
            this.lblGunlukToplam.Size = new System.Drawing.Size(204, 22);
            this.lblGunlukToplam.TabIndex = 6;
            this.lblGunlukToplam.Text = "Bugünkü Toplam Ciro: 0,00 ₺";
            // 
            // dgvSatisGecmisi
            // 
            this.dgvSatisGecmisi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSatisGecmisi.Location = new System.Drawing.Point(16, 281);
            this.dgvSatisGecmisi.Name = "dgvSatisGecmisi";
            this.dgvSatisGecmisi.RowHeadersWidth = 51;
            this.dgvSatisGecmisi.RowTemplate.Height = 24;
            this.dgvSatisGecmisi.Size = new System.Drawing.Size(400, 243);
            this.dgvSatisGecmisi.TabIndex = 7;
            // 
            // lblStokTakipBaslik
            // 
            this.lblStokTakipBaslik.Location = new System.Drawing.Point(432, 12);
            this.lblStokTakipBaslik.Name = "lblStokTakipBaslik";
            this.lblStokTakipBaslik.Size = new System.Drawing.Size(280, 22);
            this.lblStokTakipBaslik.TabIndex = 8;
            this.lblStokTakipBaslik.Text = "Kalan Stok Takibi";
            // 
            // dgvStokTakip
            // 
            this.dgvStokTakip.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStokTakip.Location = new System.Drawing.Point(432, 38);
            this.dgvStokTakip.Name = "dgvStokTakip";
            this.dgvStokTakip.RowHeadersWidth = 51;
            this.dgvStokTakip.RowTemplate.Height = 24;
            this.dgvStokTakip.Size = new System.Drawing.Size(369, 486);
            this.dgvStokTakip.TabIndex = 9;
            // 
            // Form_YonetimPenceresi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1472, 587);
            this.Controls.Add(this.panelSatisGecmisi);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.panelPersonel);
            this.Controls.Add(this.panelStok);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form_YonetimPenceresi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yönetim Paneli";
            this.panelStok.ResumeLayout(false);
            this.panelStok.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbUrunResim)).EndInit();
            this.panelPersonel.ResumeLayout(false);
            this.panelPersonel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersoneller)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelSatisGecmisi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGunlukOzet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatisGecmisi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStokTakip)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panelStok;
        private System.Windows.Forms.TextBox txtUrunAdi;
        private System.Windows.Forms.Label lblUrunAdi;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.Label lblFiyat;
        private System.Windows.Forms.Button btnUrunKaydet;
        private System.Windows.Forms.TextBox txtStok;
        private System.Windows.Forms.Label lblStok;
        private System.Windows.Forms.TextBox txtFiyat;
        private System.Windows.Forms.Panel panelPersonel;
        private System.Windows.Forms.DataGridView dgvPersoneller;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Button btnPersonelSil;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnSifreYenile;
        private System.Windows.Forms.Button btnPersonelGuncelle;
        private System.Windows.Forms.Button btnPersonelEkle;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuStokGuncelle;
        private System.Windows.Forms.ToolStripMenuItem mnuPersonel;
        private System.Windows.Forms.ToolStripMenuItem satışEkranıToolStripMenuItem;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.Label lblResimYolu;
        private System.Windows.Forms.PictureBox pbUrunResim;
        private System.Windows.Forms.Button btnResimSec;
        private System.Windows.Forms.Button btn_urun_kaldir;
        private System.Windows.Forms.ToolStripMenuItem mnuSatisGecmisi;
        private System.Windows.Forms.Panel panelSatisGecmisi;
        private System.Windows.Forms.Label lblGunlukOzetBaslik;
        private System.Windows.Forms.DataGridView dgvGunlukOzet;
        private System.Windows.Forms.Label lblGunlukToplam;
        private System.Windows.Forms.Label lblSatisGecmisiBaslik;
        private System.Windows.Forms.DataGridView dgvStokTakip;
        private System.Windows.Forms.Label lblStokTakipBaslik;
        private System.Windows.Forms.DataGridView dgvSatisGecmisi;
    }
}