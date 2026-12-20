namespace AkilliSuTasarrufu
{
    partial class FrmYoneticiPanel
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
            lblPanelBaslik = new Label();
            btnKullanicilariGor = new Button();
            btnGenelBilgi = new Button();
            btnKullaniciEkle = new Button();
            btnTuketimKayitlari = new Button();
            btnCikis = new Button();
            lblBaslik = new Label();
            SuspendLayout();
            // 
            // lblPanelBaslik
            // 
            lblPanelBaslik.AutoSize = true;
            lblPanelBaslik.BackColor = Color.DeepSkyBlue;
            lblPanelBaslik.Location = new Point(323, 76);
            lblPanelBaslik.Name = "lblPanelBaslik";
            lblPanelBaslik.Size = new Size(122, 20);
            lblPanelBaslik.TabIndex = 0;
            lblPanelBaslik.Text = "YÖNETİCİ PANELİ";
            // 
            // btnKullanicilariGor
            // 
            btnKullanicilariGor.BackColor = Color.LightSkyBlue;
            btnKullanicilariGor.Location = new Point(82, 150);
            btnKullanicilariGor.Name = "btnKullanicilariGor";
            btnKullanicilariGor.Size = new Size(289, 74);
            btnKullanicilariGor.TabIndex = 1;
            btnKullanicilariGor.Text = "Kullanıcıları Görüntüle";
            btnKullanicilariGor.UseVisualStyleBackColor = false;
            btnKullanicilariGor.Click += btnKullanicilariGor_Click;
            // 
            // btnGenelBilgi
            // 
            btnGenelBilgi.BackColor = Color.LightSkyBlue;
            btnGenelBilgi.Location = new Point(407, 255);
            btnGenelBilgi.Name = "btnGenelBilgi";
            btnGenelBilgi.Size = new Size(289, 74);
            btnGenelBilgi.TabIndex = 2;
            btnGenelBilgi.Text = "Genel Tüketim Bilgileri";
            btnGenelBilgi.UseVisualStyleBackColor = false;
            btnGenelBilgi.Click += btnGenelBilgi_Click;
            // 
            // btnKullaniciEkle
            // 
            btnKullaniciEkle.BackColor = Color.LightSkyBlue;
            btnKullaniciEkle.Location = new Point(407, 150);
            btnKullaniciEkle.Name = "btnKullaniciEkle";
            btnKullaniciEkle.Size = new Size(289, 74);
            btnKullaniciEkle.TabIndex = 3;
            btnKullaniciEkle.Text = "Kullanıcı Ekle";
            btnKullaniciEkle.UseVisualStyleBackColor = false;
            btnKullaniciEkle.Click += btnKullaniciEkle_Click;
            // 
            // btnTuketimKayitlari
            // 
            btnTuketimKayitlari.BackColor = Color.LightSkyBlue;
            btnTuketimKayitlari.Location = new Point(82, 255);
            btnTuketimKayitlari.Name = "btnTuketimKayitlari";
            btnTuketimKayitlari.Size = new Size(289, 74);
            btnTuketimKayitlari.TabIndex = 4;
            btnTuketimKayitlari.Text = "Tüketim Kayıtları";
            btnTuketimKayitlari.UseVisualStyleBackColor = false;
            btnTuketimKayitlari.Click += btnTuketimKayitlari_Click;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.Red;
            btnCikis.Location = new Point(334, 376);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(124, 62);
            btnCikis.TabIndex = 5;
            btnCikis.Text = "ÇIKIŞ YAP";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // lblBaslik
            // 
            lblBaslik.BackColor = Color.DeepSkyBlue;
            lblBaslik.Location = new Point(208, 9);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(387, 25);
            lblBaslik.TabIndex = 6;
            lblBaslik.Text = "AKILLI SU TASARRUFU VE TAKİP SİSTEMİ";
            // 
            // FrmYoneticiPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(lblBaslik);
            Controls.Add(btnCikis);
            Controls.Add(btnTuketimKayitlari);
            Controls.Add(btnKullaniciEkle);
            Controls.Add(btnGenelBilgi);
            Controls.Add(btnKullanicilariGor);
            Controls.Add(lblPanelBaslik);
            Name = "FrmYoneticiPanel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yönetici Paneli";
            Load += FrmYoneticiPanel_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPanelBaslik;
        private Button btnKullanicilariGor;
        private Button btnGenelBilgi;
        private Button btnKullaniciEkle;
        private Button btnTuketimKayitlari;
        private Button btnCikis;
        private Label lblBaslik;
    }
}