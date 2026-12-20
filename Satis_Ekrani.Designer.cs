namespace Manav_otomasyonu
{
    partial class Satis_Ekrani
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
            this.panel_UrunSecimi = new System.Windows.Forms.Panel();
            this.flowLayoutPanelUrunler = new System.Windows.Forms.FlowLayoutPanel();
            this.btnKategoriYesillik = new System.Windows.Forms.Button();
            this.btnKategoriSebze = new System.Windows.Forms.Button();
            this.btnKategoriMeyve = new System.Windows.Forms.Button();
            this.panel_Sepet = new System.Windows.Forms.Panel();
            this.btnOdemeKart = new System.Windows.Forms.Button();
            this.btnOdemeNakit = new System.Windows.Forms.Button();
            this.panel_FisOnizleme = new System.Windows.Forms.Panel();
            this.rtbFisCiktisi = new System.Windows.Forms.RichTextBox();
            this.lblFisBaslik = new System.Windows.Forms.Label();
            this.btnSatisiTamamla = new System.Windows.Forms.Button();
            this.lblGenelToplam = new System.Windows.Forms.Label();
            this.lblKdv = new System.Windows.Forms.Label();
            this.lblAraToplam = new System.Windows.Forms.Label();
            this.dgvSepet = new System.Windows.Forms.DataGridView();
            this.lblSepetBaslik = new System.Windows.Forms.Label();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.panel_UrunSecimi.SuspendLayout();
            this.panel_Sepet.SuspendLayout();
            this.panel_FisOnizleme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_UrunSecimi
            // 
            this.panel_UrunSecimi.Controls.Add(this.flowLayoutPanelUrunler);
            this.panel_UrunSecimi.Controls.Add(this.btnKategoriYesillik);
            this.panel_UrunSecimi.Controls.Add(this.btnKategoriSebze);
            this.panel_UrunSecimi.Controls.Add(this.btnKategoriMeyve);
            this.panel_UrunSecimi.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel_UrunSecimi.Location = new System.Drawing.Point(0, 0);
            this.panel_UrunSecimi.Name = "panel_UrunSecimi";
            this.panel_UrunSecimi.Size = new System.Drawing.Size(430, 673);
            this.panel_UrunSecimi.TabIndex = 0;
            // 
            // flowLayoutPanelUrunler
            // 
            this.flowLayoutPanelUrunler.AutoScroll = true;
            this.flowLayoutPanelUrunler.BackColor = System.Drawing.Color.Silver;
            this.flowLayoutPanelUrunler.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowLayoutPanelUrunler.Location = new System.Drawing.Point(0, 63);
            this.flowLayoutPanelUrunler.Name = "flowLayoutPanelUrunler";
            this.flowLayoutPanelUrunler.Size = new System.Drawing.Size(430, 610);
            this.flowLayoutPanelUrunler.TabIndex = 1;
            // 
            // btnKategoriYesillik
            // 
            this.btnKategoriYesillik.Location = new System.Drawing.Point(220, 3);
            this.btnKategoriYesillik.Name = "btnKategoriYesillik";
            this.btnKategoriYesillik.Size = new System.Drawing.Size(104, 55);
            this.btnKategoriYesillik.TabIndex = 0;
            this.btnKategoriYesillik.Text = "Yeşillik";
            this.btnKategoriYesillik.UseVisualStyleBackColor = true;
            // 
            // btnKategoriSebze
            // 
            this.btnKategoriSebze.Location = new System.Drawing.Point(110, 3);
            this.btnKategoriSebze.Name = "btnKategoriSebze";
            this.btnKategoriSebze.Size = new System.Drawing.Size(104, 55);
            this.btnKategoriSebze.TabIndex = 0;
            this.btnKategoriSebze.Text = "Sebze";
            this.btnKategoriSebze.UseVisualStyleBackColor = true;
            // 
            // btnKategoriMeyve
            // 
            this.btnKategoriMeyve.Location = new System.Drawing.Point(0, 3);
            this.btnKategoriMeyve.Name = "btnKategoriMeyve";
            this.btnKategoriMeyve.Size = new System.Drawing.Size(104, 55);
            this.btnKategoriMeyve.TabIndex = 0;
            this.btnKategoriMeyve.Text = "Meyve";
            this.btnKategoriMeyve.UseVisualStyleBackColor = true;
            // 
            // panel_Sepet
            // 
            this.panel_Sepet.Controls.Add(this.btnCikisYap);
            this.panel_Sepet.Controls.Add(this.btnOdemeKart);
            this.panel_Sepet.Controls.Add(this.btnOdemeNakit);
            this.panel_Sepet.Controls.Add(this.panel_FisOnizleme);
            this.panel_Sepet.Controls.Add(this.btnSatisiTamamla);
            this.panel_Sepet.Controls.Add(this.lblGenelToplam);
            this.panel_Sepet.Controls.Add(this.lblKdv);
            this.panel_Sepet.Controls.Add(this.lblAraToplam);
            this.panel_Sepet.Controls.Add(this.dgvSepet);
            this.panel_Sepet.Controls.Add(this.lblSepetBaslik);
            this.panel_Sepet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Sepet.Location = new System.Drawing.Point(430, 0);
            this.panel_Sepet.Name = "panel_Sepet";
            this.panel_Sepet.Size = new System.Drawing.Size(1032, 673);
            this.panel_Sepet.TabIndex = 1;
            this.panel_Sepet.Paint += new System.Windows.Forms.PaintEventHandler(this.panel_sepet_Paint);
            // 
            // btnOdemeKart
            // 
            this.btnOdemeKart.BackColor = System.Drawing.Color.Blue;
            this.btnOdemeKart.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnOdemeKart.Location = new System.Drawing.Point(460, 180);
            this.btnOdemeKart.Name = "btnOdemeKart";
            this.btnOdemeKart.Size = new System.Drawing.Size(209, 60);
            this.btnOdemeKart.TabIndex = 5;
            this.btnOdemeKart.Text = "Kart";
            this.btnOdemeKart.UseVisualStyleBackColor = false;
            this.btnOdemeKart.Click += new System.EventHandler(this.btnOdemeKart_Click);
            // 
            // btnOdemeNakit
            // 
            this.btnOdemeNakit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnOdemeNakit.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnOdemeNakit.Location = new System.Drawing.Point(460, 103);
            this.btnOdemeNakit.Name = "btnOdemeNakit";
            this.btnOdemeNakit.Size = new System.Drawing.Size(209, 60);
            this.btnOdemeNakit.TabIndex = 5;
            this.btnOdemeNakit.Text = "Nakit";
            this.btnOdemeNakit.UseVisualStyleBackColor = false;
            this.btnOdemeNakit.Click += new System.EventHandler(this.btnOdemeNakit_Click);
            // 
            // panel_FisOnizleme
            // 
            this.panel_FisOnizleme.Controls.Add(this.rtbFisCiktisi);
            this.panel_FisOnizleme.Controls.Add(this.lblFisBaslik);
            this.panel_FisOnizleme.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel_FisOnizleme.Location = new System.Drawing.Point(702, 0);
            this.panel_FisOnizleme.Name = "panel_FisOnizleme";
            this.panel_FisOnizleme.Size = new System.Drawing.Size(330, 673);
            this.panel_FisOnizleme.TabIndex = 4;
            // 
            // rtbFisCiktisi
            // 
            this.rtbFisCiktisi.BackColor = System.Drawing.Color.Silver;
            this.rtbFisCiktisi.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rtbFisCiktisi.Location = new System.Drawing.Point(15, 63);
            this.rtbFisCiktisi.Name = "rtbFisCiktisi";
            this.rtbFisCiktisi.ReadOnly = true;
            this.rtbFisCiktisi.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbFisCiktisi.Size = new System.Drawing.Size(300, 597);
            this.rtbFisCiktisi.TabIndex = 1;
            this.rtbFisCiktisi.Text = "";
            // 
            // lblFisBaslik
            // 
            this.lblFisBaslik.AutoSize = true;
            this.lblFisBaslik.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFisBaslik.Location = new System.Drawing.Point(3, 11);
            this.lblFisBaslik.Name = "lblFisBaslik";
            this.lblFisBaslik.Size = new System.Drawing.Size(159, 30);
            this.lblFisBaslik.TabIndex = 0;
            this.lblFisBaslik.Text = "FİŞ ÖNİZLEME";
            // 
            // btnSatisiTamamla
            // 
            this.btnSatisiTamamla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnSatisiTamamla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSatisiTamamla.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSatisiTamamla.ForeColor = System.Drawing.Color.White;
            this.btnSatisiTamamla.Location = new System.Drawing.Point(15, 600);
            this.btnSatisiTamamla.Name = "btnSatisiTamamla";
            this.btnSatisiTamamla.Size = new System.Drawing.Size(420, 55);
            this.btnSatisiTamamla.TabIndex = 3;
            this.btnSatisiTamamla.Text = "Satışı Tamamla";
            this.btnSatisiTamamla.UseVisualStyleBackColor = false;
            // 
            // lblGenelToplam
            // 
            this.lblGenelToplam.AutoSize = true;
            this.lblGenelToplam.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGenelToplam.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblGenelToplam.Location = new System.Drawing.Point(170, 555);
            this.lblGenelToplam.Name = "lblGenelToplam";
            this.lblGenelToplam.Size = new System.Drawing.Size(184, 31);
            this.lblGenelToplam.TabIndex = 2;
            this.lblGenelToplam.Text = "GENEL TOPLAM";
            // 
            // lblKdv
            // 
            this.lblKdv.AutoSize = true;
            this.lblKdv.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKdv.Location = new System.Drawing.Point(220, 525);
            this.lblKdv.Name = "lblKdv";
            this.lblKdv.Size = new System.Drawing.Size(87, 23);
            this.lblKdv.TabIndex = 2;
            this.lblKdv.Text = "KDV (%8)";
            // 
            // lblAraToplam
            // 
            this.lblAraToplam.AutoSize = true;
            this.lblAraToplam.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAraToplam.Location = new System.Drawing.Point(220, 495);
            this.lblAraToplam.Name = "lblAraToplam";
            this.lblAraToplam.Size = new System.Drawing.Size(109, 25);
            this.lblAraToplam.TabIndex = 2;
            this.lblAraToplam.Text = "Ara Toplam";
            // 
            // dgvSepet
            // 
            this.dgvSepet.AllowUserToAddRows = false;
            this.dgvSepet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSepet.BackgroundColor = System.Drawing.Color.Silver;
            this.dgvSepet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSepet.Location = new System.Drawing.Point(20, 63);
            this.dgvSepet.Name = "dgvSepet";
            this.dgvSepet.RowHeadersVisible = false;
            this.dgvSepet.RowHeadersWidth = 51;
            this.dgvSepet.RowTemplate.Height = 24;
            this.dgvSepet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSepet.Size = new System.Drawing.Size(420, 418);
            this.dgvSepet.TabIndex = 1;
            // 
            // lblSepetBaslik
            // 
            this.lblSepetBaslik.AutoSize = true;
            this.lblSepetBaslik.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSepetBaslik.Location = new System.Drawing.Point(15, 11);
            this.lblSepetBaslik.Name = "lblSepetBaslik";
            this.lblSepetBaslik.Size = new System.Drawing.Size(194, 30);
            this.lblSepetBaslik.TabIndex = 0;
            this.lblSepetBaslik.Text = "ALIŞVERİŞ SEPETİ";
            this.lblSepetBaslik.Click += new System.EventHandler(this.lblSepetBaslik_Click);
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.BackColor = System.Drawing.Color.Red;
            this.btnCikisYap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikisYap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikisYap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikisYap.ForeColor = System.Drawing.Color.White;
            this.btnCikisYap.Location = new System.Drawing.Point(460, 260);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(209, 60);
            this.btnCikisYap.TabIndex = 6;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.UseVisualStyleBackColor = false;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);
            // 
            // Satis_Ekrani
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1462, 673);
            this.Controls.Add(this.panel_Sepet);
            this.Controls.Add(this.panel_UrunSecimi);
            this.Name = "Satis_Ekrani";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Satış Ekranı";
            this.Load += new System.EventHandler(this.Satis_Ekrani_Load);
            this.panel_UrunSecimi.ResumeLayout(false);
            this.panel_Sepet.ResumeLayout(false);
            this.panel_Sepet.PerformLayout();
            this.panel_FisOnizleme.ResumeLayout(false);
            this.panel_FisOnizleme.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSepet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion 

        private System.Windows.Forms.Panel panel_UrunSecimi;
        private System.Windows.Forms.Button btnKategoriYesillik;
        private System.Windows.Forms.Button btnKategoriSebze;
        private System.Windows.Forms.Button btnKategoriMeyve;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelUrunler;
        private System.Windows.Forms.Panel panel_Sepet;
        private System.Windows.Forms.Label lblSepetBaslik;
        private System.Windows.Forms.DataGridView dgvSepet;
        private System.Windows.Forms.Label lblGenelToplam;
        private System.Windows.Forms.Label lblKdv;
        private System.Windows.Forms.Label lblAraToplam;
        private System.Windows.Forms.Button btnSatisiTamamla;
        private System.Windows.Forms.Panel panel_FisOnizleme;
        private System.Windows.Forms.Label lblFisBaslik;
        private System.Windows.Forms.RichTextBox rtbFisCiktisi;
        private System.Windows.Forms.Button btnOdemeKart;
        private System.Windows.Forms.Button btnOdemeNakit;
        private System.Windows.Forms.Button btnCikisYap;
    }
}