namespace AkilliSuTasarrufu
{
    partial class FrmKullaniciPanel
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
            lblHosgeldiniz = new Label();
            btnCikis = new Button();
            btnTuketimEkle = new Button();
            btnTuketimlerimiGor = new Button();
            btnAylikTuketim = new Button();
            btnTasarruf = new Button();
            lblBaslik = new Label();
            SuspendLayout();
            // 
            // lblPanelBaslik
            // 
            lblPanelBaslik.AutoSize = true;
            lblPanelBaslik.BackColor = Color.LightSkyBlue;
            lblPanelBaslik.Location = new Point(56, 91);
            lblPanelBaslik.Name = "lblPanelBaslik";
            lblPanelBaslik.Size = new Size(131, 20);
            lblPanelBaslik.TabIndex = 0;
            lblPanelBaslik.Text = "KULLANICI PANELİ";
            // 
            // lblHosgeldiniz
            // 
            lblHosgeldiniz.AutoSize = true;
            lblHosgeldiniz.BackColor = Color.LightSkyBlue;
            lblHosgeldiniz.Location = new Point(56, 127);
            lblHosgeldiniz.Name = "lblHosgeldiniz";
            lblHosgeldiniz.Size = new Size(93, 20);
            lblHosgeldiniz.TabIndex = 1;
            lblHosgeldiniz.Text = "Hoş Geldiniz";
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.Red;
            btnCikis.Location = new Point(304, 363);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(115, 47);
            btnCikis.TabIndex = 2;
            btnCikis.Text = "ÇIKIŞ YAP";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click_1;
            // 
            // btnTuketimEkle
            // 
            btnTuketimEkle.BackColor = Color.PaleTurquoise;
            btnTuketimEkle.Location = new Point(56, 169);
            btnTuketimEkle.Name = "btnTuketimEkle";
            btnTuketimEkle.Size = new Size(256, 59);
            btnTuketimEkle.TabIndex = 3;
            btnTuketimEkle.Text = "SU TÜKETİMİ EKLE";
            btnTuketimEkle.UseVisualStyleBackColor = false;
            btnTuketimEkle.Click += btnTuketimEkle_Click;
            // 
            // btnTuketimlerimiGor
            // 
            btnTuketimlerimiGor.BackColor = Color.PaleTurquoise;
            btnTuketimlerimiGor.Location = new Point(365, 169);
            btnTuketimlerimiGor.Name = "btnTuketimlerimiGor";
            btnTuketimlerimiGor.Size = new Size(248, 59);
            btnTuketimlerimiGor.TabIndex = 4;
            btnTuketimlerimiGor.Text = "TÜKETİMLERİ GÖR";
            btnTuketimlerimiGor.UseVisualStyleBackColor = false;
            btnTuketimlerimiGor.Click += btnTuketimlerimiGor_Click_1;
            // 
            // btnAylikTuketim
            // 
            btnAylikTuketim.BackColor = Color.PaleTurquoise;
            btnAylikTuketim.Location = new Point(56, 259);
            btnAylikTuketim.Name = "btnAylikTuketim";
            btnAylikTuketim.Size = new Size(256, 59);
            btnAylikTuketim.TabIndex = 5;
            btnAylikTuketim.Text = "AYLIK TÜKETİM";
            btnAylikTuketim.UseVisualStyleBackColor = false;
            btnAylikTuketim.Click += btnAylikTuketim_Click_1;
            // 
            // btnTasarruf
            // 
            btnTasarruf.BackColor = Color.PaleTurquoise;
            btnTasarruf.Location = new Point(365, 259);
            btnTasarruf.Name = "btnTasarruf";
            btnTasarruf.Size = new Size(248, 59);
            btnTasarruf.TabIndex = 6;
            btnTasarruf.Text = "TASARRUF DURUMU";
            btnTasarruf.UseVisualStyleBackColor = false;
            btnTasarruf.Click += btnTasarruf_Click_1;
            // 
            // lblBaslik
            // 
            lblBaslik.BackColor = Color.DeepSkyBlue;
            lblBaslik.Location = new Point(212, 9);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(291, 34);
            lblBaslik.TabIndex = 7;
            lblBaslik.Text = "AKILLI SU TASARRUFU VE TAKİP SİSTEMİ";
            // 
            // FrmKullaniciPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(796, 446);
            Controls.Add(lblBaslik);
            Controls.Add(btnTasarruf);
            Controls.Add(btnAylikTuketim);
            Controls.Add(btnTuketimlerimiGor);
            Controls.Add(btnTuketimEkle);
            Controls.Add(btnCikis);
            Controls.Add(lblHosgeldiniz);
            Controls.Add(lblPanelBaslik);
            Name = "FrmKullaniciPanel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kullanıcı Paneli";
            Load += FrmKullaniciPanel_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPanelBaslik;
        private Label lblHosgeldiniz;
        private Button btnCikis;
        private Button btnTuketimEkle;
        private Button btnTuketimlerimiGor;
        private Button btnAylikTuketim;
        private Button btnTasarruf;
        private Label lblBaslik;
    }
}