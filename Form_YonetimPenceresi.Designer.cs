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
            this.components = new System.ComponentModel.Container();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuStokGuncelle = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPersonel = new System.Windows.Forms.ToolStripMenuItem();
            this.panelStok = new System.Windows.Forms.Panel();
            this.lblUrunAdi = new System.Windows.Forms.Label();
            this.txtUrunAdi = new System.Windows.Forms.TextBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.txtFiyat = new System.Windows.Forms.TextBox();
            this.lblStok = new System.Windows.Forms.Label();
            this.txtStok = new System.Windows.Forms.TextBox();
            this.btnUrunKaydet = new System.Windows.Forms.Button();
            this.panelPersonel = new System.Windows.Forms.Panel();
            this.dgvPersoneller = new System.Windows.Forms.DataGridView();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblRol = new System.Windows.Forms.Label();
            this.cmbRol = new System.Windows.Forms.ComboBox();
            this.btnPersonelEkle = new System.Windows.Forms.Button();
            this.btnPersonelGuncelle = new System.Windows.Forms.Button();
            this.btnSifreYenile = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.btnPersonelSil = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.stokGüncelleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.personelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1.SuspendLayout();
            this.panelStok.SuspendLayout();
            this.panelPersonel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersoneller)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuStokGuncelle});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(169, 28);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // mnuStokGuncelle
            // 
            this.mnuStokGuncelle.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPersonel});
            this.mnuStokGuncelle.Name = "mnuStokGuncelle";
            this.mnuStokGuncelle.Size = new System.Drawing.Size(168, 24);
            this.mnuStokGuncelle.Text = "Stok Güncelle";
            // 
            // mnuPersonel
            // 
            this.mnuPersonel.Name = "mnuPersonel";
            this.mnuPersonel.Size = new System.Drawing.Size(224, 26);
            this.mnuPersonel.Text = "Personel";
            this.mnuPersonel.Click += new System.EventHandler(this.mnuPersonel_Click);
            // 
            // panelStok
            // 
            this.panelStok.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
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
            // lblUrunAdi
            // 
            this.lblUrunAdi.Location = new System.Drawing.Point(25, 25);
            this.lblUrunAdi.Name = "lblUrunAdi";
            this.lblUrunAdi.Size = new System.Drawing.Size(80, 20);
            this.lblUrunAdi.TabIndex = 0;
            this.lblUrunAdi.Text = "Ürün Adı :";
            // 
            // txtUrunAdi
            // 
            this.txtUrunAdi.Location = new System.Drawing.Point(115, 22);
            this.txtUrunAdi.Name = "txtUrunAdi";
            this.txtUrunAdi.Size = new System.Drawing.Size(220, 22);
            this.txtUrunAdi.TabIndex = 1;
            // 
            // lblKategori
            // 
            this.lblKategori.Location = new System.Drawing.Point(25, 65);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(80, 20);
            this.lblKategori.TabIndex = 2;
            this.lblKategori.Text = "Kategori:";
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
            // lblFiyat
            // 
            this.lblFiyat.Location = new System.Drawing.Point(25, 105);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.Size = new System.Drawing.Size(85, 20);
            this.lblFiyat.TabIndex = 4;
            this.lblFiyat.Text = "Fiyat (TL/Kg):";
            // 
            // txtFiyat
            // 
            this.txtFiyat.Location = new System.Drawing.Point(115, 102);
            this.txtFiyat.Name = "txtFiyat";
            this.txtFiyat.Size = new System.Drawing.Size(140, 22);
            this.txtFiyat.TabIndex = 5;
            // 
            // lblStok
            // 
            this.lblStok.Location = new System.Drawing.Point(25, 145);
            this.lblStok.Name = "lblStok";
            this.lblStok.Size = new System.Drawing.Size(80, 20);
            this.lblStok.TabIndex = 6;
            this.lblStok.Text = "Stok (Kg):";
            // 
            // txtStok
            // 
            this.txtStok.Location = new System.Drawing.Point(115, 142);
            this.txtStok.Name = "txtStok";
            this.txtStok.Size = new System.Drawing.Size(140, 22);
            this.txtStok.TabIndex = 7;
            // 
            // btnUrunKaydet
            // 
            this.btnUrunKaydet.Location = new System.Drawing.Point(115, 190);
            this.btnUrunKaydet.Name = "btnUrunKaydet";
            this.btnUrunKaydet.Size = new System.Drawing.Size(220, 38);
            this.btnUrunKaydet.TabIndex = 8;
            this.btnUrunKaydet.Text = "Stok / Ürün Kaydet";
            this.btnUrunKaydet.UseVisualStyleBackColor = true;
            // 
            // panelPersonel
            // 
            this.panelPersonel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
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
            // 
            // lblAdSoyad
            // 
            this.lblAdSoyad.Location = new System.Drawing.Point(15, 188);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(85, 20);
            this.lblAdSoyad.TabIndex = 1;
            this.lblAdSoyad.Text = "Ad Soyad:";
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.Location = new System.Drawing.Point(105, 185);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(185, 22);
            this.txtAdSoyad.TabIndex = 2;
            // 
            // lblKullaniciAdi
            // 
            this.lblKullaniciAdi.Location = new System.Drawing.Point(310, 188);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(90, 20);
            this.lblKullaniciAdi.TabIndex = 3;
            this.lblKullaniciAdi.Text = "Kullanıcı Adı:";
            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.Location = new System.Drawing.Point(405, 185);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(198, 22);
            this.txtKullaniciAdi.TabIndex = 4;
            // 
            // lblSifre
            // 
            this.lblSifre.Location = new System.Drawing.Point(15, 228);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(85, 20);
            this.lblSifre.TabIndex = 5;
            this.lblSifre.Text = "Şifre:";
            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(105, 225);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(185, 22);
            this.txtSifre.TabIndex = 6;
            // 
            // lblRol
            // 
            this.lblRol.Location = new System.Drawing.Point(310, 228);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(90, 20);
            this.lblRol.TabIndex = 7;
            this.lblRol.Text = "Yetki (Rol):";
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
            // btnPersonelEkle
            // 
            this.btnPersonelEkle.Location = new System.Drawing.Point(15, 272);
            this.btnPersonelEkle.Name = "btnPersonelEkle";
            this.btnPersonelEkle.Size = new System.Drawing.Size(135, 35);
            this.btnPersonelEkle.TabIndex = 9;
            this.btnPersonelEkle.Text = "Personel Ekle";
            this.btnPersonelEkle.UseVisualStyleBackColor = true;
            // 
            // btnPersonelGuncelle
            // 
            this.btnPersonelGuncelle.Location = new System.Drawing.Point(158, 272);
            this.btnPersonelGuncelle.Name = "btnPersonelGuncelle";
            this.btnPersonelGuncelle.Size = new System.Drawing.Size(155, 35);
            this.btnPersonelGuncelle.TabIndex = 10;
            this.btnPersonelGuncelle.Text = "Bilgi / Yetki Güncelle";
            this.btnPersonelGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnSifreYenile
            // 
            this.btnSifreYenile.Location = new System.Drawing.Point(321, 272);
            this.btnSifreYenile.Name = "btnSifreYenile";
            this.btnSifreYenile.Size = new System.Drawing.Size(130, 35);
            this.btnSifreYenile.TabIndex = 11;
            this.btnSifreYenile.Text = "Şifre Yenile";
            this.btnSifreYenile.UseVisualStyleBackColor = true;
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
            // btnPersonelSil
            // 
            this.btnPersonelSil.Location = new System.Drawing.Point(459, 272);
            this.btnPersonelSil.Name = "btnPersonelSil";
            this.btnPersonelSil.Size = new System.Drawing.Size(144, 35);
            this.btnPersonelSil.TabIndex = 13;
            this.btnPersonelSil.Text = "Personel Çıkar";
            this.btnPersonelSil.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stokGüncelleToolStripMenuItem,
            this.personelToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1472, 28);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // stokGüncelleToolStripMenuItem
            // 
            this.stokGüncelleToolStripMenuItem.Name = "stokGüncelleToolStripMenuItem";
            this.stokGüncelleToolStripMenuItem.Size = new System.Drawing.Size(113, 24);
            this.stokGüncelleToolStripMenuItem.Text = "Stok Güncelle";
            // 
            // personelToolStripMenuItem
            // 
            this.personelToolStripMenuItem.Name = "personelToolStripMenuItem";
            this.personelToolStripMenuItem.Size = new System.Drawing.Size(78, 24);
            this.personelToolStripMenuItem.Text = "Personel";
            // 
            // Form_YonetimPenceresi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1472, 587);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.panelPersonel);
            this.Controls.Add(this.panelStok);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form_YonetimPenceresi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yönetim Paneli";
            this.contextMenuStrip1.ResumeLayout(false);
            this.panelStok.ResumeLayout(false);
            this.panelStok.PerformLayout();
            this.panelPersonel.ResumeLayout(false);
            this.panelPersonel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersoneller)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuStokGuncelle;
        private System.Windows.Forms.ToolStripMenuItem mnuPersonel;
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
        private System.Windows.Forms.ToolStripMenuItem stokGüncelleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem personelToolStripMenuItem;
    }
}