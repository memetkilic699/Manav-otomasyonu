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
            this.panel_urunsecimi = new System.Windows.Forms.Panel();
            this.btn_meyve = new System.Windows.Forms.Button();
            this.btn_sebze = new System.Windows.Forms.Button();
            this.btn_yeşillik = new System.Windows.Forms.Button();
            this.flowLayoutPanel_Urunler = new System.Windows.Forms.FlowLayoutPanel();
            this.panel_sepet = new System.Windows.Forms.Panel();
            this.lbl_sepet_baslik = new System.Windows.Forms.Label();
            this.dgv_sepet = new System.Windows.Forms.DataGridView();
            this.lbl_ara_toplam = new System.Windows.Forms.Label();
            this.lbl_kdv = new System.Windows.Forms.Label();
            this.lbl_genel_toplam = new System.Windows.Forms.Label();
            this.btn_satisi_tamamla = new System.Windows.Forms.Button();
            this.panel_fis_izleme = new System.Windows.Forms.Panel();
            this.lblFisBaslik = new System.Windows.Forms.Label();
            this.rtbFisCiktisi = new System.Windows.Forms.RichTextBox();
            this.panel_urunsecimi.SuspendLayout();
            this.panel_sepet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_sepet)).BeginInit();
            this.panel_fis_izleme.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_urunsecimi
            // 
            this.panel_urunsecimi.Controls.Add(this.flowLayoutPanel_Urunler);
            this.panel_urunsecimi.Controls.Add(this.btn_yeşillik);
            this.panel_urunsecimi.Controls.Add(this.btn_sebze);
            this.panel_urunsecimi.Controls.Add(this.btn_meyve);
            this.panel_urunsecimi.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel_urunsecimi.Location = new System.Drawing.Point(0, 0);
            this.panel_urunsecimi.Name = "panel_urunsecimi";
            this.panel_urunsecimi.Size = new System.Drawing.Size(430, 673);
            this.panel_urunsecimi.TabIndex = 0;
            // 
            // btn_meyve
            // 
            this.btn_meyve.Location = new System.Drawing.Point(0, 3);
            this.btn_meyve.Name = "btn_meyve";
            this.btn_meyve.Size = new System.Drawing.Size(104, 55);
            this.btn_meyve.TabIndex = 0;
            this.btn_meyve.Text = "Meyve";
            this.btn_meyve.UseVisualStyleBackColor = true;
            // 
            // btn_sebze
            // 
            this.btn_sebze.Location = new System.Drawing.Point(110, 3);
            this.btn_sebze.Name = "btn_sebze";
            this.btn_sebze.Size = new System.Drawing.Size(104, 55);
            this.btn_sebze.TabIndex = 0;
            this.btn_sebze.Text = "Sebze";
            this.btn_sebze.UseVisualStyleBackColor = true;
            // 
            // btn_yeşillik
            // 
            this.btn_yeşillik.Location = new System.Drawing.Point(220, 3);
            this.btn_yeşillik.Name = "btn_yeşillik";
            this.btn_yeşillik.Size = new System.Drawing.Size(104, 55);
            this.btn_yeşillik.TabIndex = 0;
            this.btn_yeşillik.Text = "Yeşillik";
            this.btn_yeşillik.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanel_Urunler
            // 
            this.flowLayoutPanel_Urunler.AutoScroll = true;
            this.flowLayoutPanel_Urunler.BackColor = System.Drawing.Color.Silver;
            this.flowLayoutPanel_Urunler.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowLayoutPanel_Urunler.Location = new System.Drawing.Point(0, 63);
            this.flowLayoutPanel_Urunler.Name = "flowLayoutPanel_Urunler";
            this.flowLayoutPanel_Urunler.Size = new System.Drawing.Size(430, 610);
            this.flowLayoutPanel_Urunler.TabIndex = 1;
            // 
            // panel_sepet
            // 
            this.panel_sepet.Controls.Add(this.panel_fis_izleme);
            this.panel_sepet.Controls.Add(this.btn_satisi_tamamla);
            this.panel_sepet.Controls.Add(this.lbl_genel_toplam);
            this.panel_sepet.Controls.Add(this.lbl_kdv);
            this.panel_sepet.Controls.Add(this.lbl_ara_toplam);
            this.panel_sepet.Controls.Add(this.dgv_sepet);
            this.panel_sepet.Controls.Add(this.lbl_sepet_baslik);
            this.panel_sepet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_sepet.Location = new System.Drawing.Point(430, 0);
            this.panel_sepet.Name = "panel_sepet";
            this.panel_sepet.Size = new System.Drawing.Size(1032, 673);
            this.panel_sepet.TabIndex = 1;
            this.panel_sepet.Paint += new System.Windows.Forms.PaintEventHandler(this.panel_sepet_Paint);
            // 
            // lbl_sepet_baslik
            // 
            this.lbl_sepet_baslik.AutoSize = true;
            this.lbl_sepet_baslik.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_sepet_baslik.Location = new System.Drawing.Point(15, 15);
            this.lbl_sepet_baslik.Name = "lbl_sepet_baslik";
            this.lbl_sepet_baslik.Size = new System.Drawing.Size(201, 31);
            this.lbl_sepet_baslik.TabIndex = 0;
            this.lbl_sepet_baslik.Text = "ALIŞVERİŞ SEPETİ";
            // 
            // dgv_sepet
            // 
            this.dgv_sepet.AllowUserToAddRows = false;
            this.dgv_sepet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_sepet.BackgroundColor = System.Drawing.Color.Silver;
            this.dgv_sepet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_sepet.Location = new System.Drawing.Point(15, 50);
            this.dgv_sepet.Name = "dgv_sepet";
            this.dgv_sepet.RowHeadersVisible = false;
            this.dgv_sepet.RowHeadersWidth = 51;
            this.dgv_sepet.RowTemplate.Height = 24;
            this.dgv_sepet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_sepet.Size = new System.Drawing.Size(420, 430);
            this.dgv_sepet.TabIndex = 1;
            // 
            // lbl_ara_toplam
            // 
            this.lbl_ara_toplam.AutoSize = true;
            this.lbl_ara_toplam.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_ara_toplam.Location = new System.Drawing.Point(220, 495);
            this.lbl_ara_toplam.Name = "lbl_ara_toplam";
            this.lbl_ara_toplam.Size = new System.Drawing.Size(109, 25);
            this.lbl_ara_toplam.TabIndex = 2;
            this.lbl_ara_toplam.Text = "Ara Toplam";
            // 
            // lbl_kdv
            // 
            this.lbl_kdv.AutoSize = true;
            this.lbl_kdv.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_kdv.Location = new System.Drawing.Point(220, 525);
            this.lbl_kdv.Name = "lbl_kdv";
            this.lbl_kdv.Size = new System.Drawing.Size(87, 23);
            this.lbl_kdv.TabIndex = 2;
            this.lbl_kdv.Text = "KDV (%8)";
            // 
            // lbl_genel_toplam
            // 
            this.lbl_genel_toplam.AutoSize = true;
            this.lbl_genel_toplam.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_genel_toplam.ForeColor = System.Drawing.Color.DarkGreen;
            this.lbl_genel_toplam.Location = new System.Drawing.Point(170, 555);
            this.lbl_genel_toplam.Name = "lbl_genel_toplam";
            this.lbl_genel_toplam.Size = new System.Drawing.Size(184, 31);
            this.lbl_genel_toplam.TabIndex = 2;
            this.lbl_genel_toplam.Text = "GENEL TOPLAM";
            // 
            // btn_satisi_tamamla
            // 
            this.btn_satisi_tamamla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_satisi_tamamla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_satisi_tamamla.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_satisi_tamamla.ForeColor = System.Drawing.Color.White;
            this.btn_satisi_tamamla.Location = new System.Drawing.Point(15, 600);
            this.btn_satisi_tamamla.Name = "btn_satisi_tamamla";
            this.btn_satisi_tamamla.Size = new System.Drawing.Size(420, 55);
            this.btn_satisi_tamamla.TabIndex = 3;
            this.btn_satisi_tamamla.Text = "Satışı Tamamla";
            this.btn_satisi_tamamla.UseVisualStyleBackColor = false;
            // 
            // panel_fis_izleme
            // 
            this.panel_fis_izleme.Controls.Add(this.rtbFisCiktisi);
            this.panel_fis_izleme.Controls.Add(this.lblFisBaslik);
            this.panel_fis_izleme.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel_fis_izleme.Location = new System.Drawing.Point(702, 0);
            this.panel_fis_izleme.Name = "panel_fis_izleme";
            this.panel_fis_izleme.Size = new System.Drawing.Size(330, 673);
            this.panel_fis_izleme.TabIndex = 4;
            // 
            // lblFisBaslik
            // 
            this.lblFisBaslik.AutoSize = true;
            this.lblFisBaslik.Font = new System.Drawing.Font("Segoe UI", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFisBaslik.Location = new System.Drawing.Point(15, 15);
            this.lblFisBaslik.Name = "lblFisBaslik";
            this.lblFisBaslik.Size = new System.Drawing.Size(166, 31);
            this.lblFisBaslik.TabIndex = 0;
            this.lblFisBaslik.Text = "FİŞ ÖNİZLEME";
            // 
            // rtbFisCiktisi
            // 
            this.rtbFisCiktisi.BackColor = System.Drawing.Color.Silver;
            this.rtbFisCiktisi.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rtbFisCiktisi.Location = new System.Drawing.Point(15, 50);
            this.rtbFisCiktisi.Name = "rtbFisCiktisi";
            this.rtbFisCiktisi.ReadOnly = true;
            this.rtbFisCiktisi.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbFisCiktisi.Size = new System.Drawing.Size(300, 610);
            this.rtbFisCiktisi.TabIndex = 1;
            this.rtbFisCiktisi.Text = "";
            // 
            // Form_baslangic
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1462, 673);
            this.Controls.Add(this.panel_sepet);
            this.Controls.Add(this.panel_urunsecimi);
            this.Name = "Form_baslangic";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Satış Ekranı";
            this.panel_urunsecimi.ResumeLayout(false);
            this.panel_sepet.ResumeLayout(false);
            this.panel_sepet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_sepet)).EndInit();
            this.panel_fis_izleme.ResumeLayout(false);
            this.panel_fis_izleme.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_urunsecimi;
        private System.Windows.Forms.Button btn_yeşillik;
        private System.Windows.Forms.Button btn_sebze;
        private System.Windows.Forms.Button btn_meyve;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel_Urunler;
        private System.Windows.Forms.Panel panel_sepet;
        private System.Windows.Forms.Label lbl_sepet_baslik;
        private System.Windows.Forms.DataGridView dgv_sepet;
        private System.Windows.Forms.Label lbl_genel_toplam;
        private System.Windows.Forms.Label lbl_kdv;
        private System.Windows.Forms.Label lbl_ara_toplam;
        private System.Windows.Forms.Button btn_satisi_tamamla;
        private System.Windows.Forms.Panel panel_fis_izleme;
        private System.Windows.Forms.Label lblFisBaslik;
        private System.Windows.Forms.RichTextBox rtbFisCiktisi;
    }
}