namespace AkilliSuTasarrufu
{
    partial class FrmKullaniciEkle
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
            lblBaslik = new Label();
            lblSayfaBaslik = new Label();
            lblAdSoyad = new Label();
            lblKullaniciAdi = new Label();
            lblSifre = new Label();
            txtAdSoyad = new TextBox();
            txtKullaniciAdi = new TextBox();
            txtSifre = new TextBox();
            lblRol = new Label();
            cmbRol = new ComboBox();
            btnKaydet = new Button();
            btnGeri = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.BackColor = Color.DeepSkyBlue;
            lblBaslik.Location = new Point(246, 19);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(330, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "AKILLI SU TASARRUFU VE TAKİP SİSTEMİ";
            // 
            // lblSayfaBaslik
            // 
            lblSayfaBaslik.AutoSize = true;
            lblSayfaBaslik.BackColor = Color.DeepSkyBlue;
            lblSayfaBaslik.Location = new Point(321, 56);
            lblSayfaBaslik.Name = "lblSayfaBaslik";
            lblSayfaBaslik.Size = new Size(116, 20);
            lblSayfaBaslik.TabIndex = 1;
            lblSayfaBaslik.Text = "KULLANICI EKLE";
            // 
            // lblAdSoyad
            // 
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.BackColor = Color.Transparent;
            lblAdSoyad.Location = new Point(41, 91);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Size = new Size(73, 20);
            lblAdSoyad.TabIndex = 2;
            lblAdSoyad.Text = "Ad Soyad";
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.BackColor = Color.Transparent;
            lblKullaniciAdi.Location = new Point(41, 188);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(92, 20);
            lblKullaniciAdi.TabIndex = 3;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.BackColor = Color.Transparent;
            lblSifre.Location = new Point(41, 267);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(39, 20);
            lblSifre.TabIndex = 4;
            lblSifre.Text = "Şifre";
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.BackColor = Color.LightSkyBlue;
            txtAdSoyad.Location = new Point(41, 114);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(306, 27);
            txtAdSoyad.TabIndex = 5;
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.BackColor = Color.LightSkyBlue;
            txtKullaniciAdi.Location = new Point(41, 211);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(306, 27);
            txtKullaniciAdi.TabIndex = 6;
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.LightSkyBlue;
            txtSifre.Location = new Point(41, 290);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(306, 27);
            txtSifre.TabIndex = 7;
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.BackColor = Color.Transparent;
            lblRol.Location = new Point(41, 345);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(31, 20);
            lblRol.TabIndex = 8;
            lblRol.Text = "Rol";
            // 
            // cmbRol
            // 
            cmbRol.BackColor = SystemColors.ActiveCaption;
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.FormattingEnabled = true;
            cmbRol.Items.AddRange(new object[] { "Kullanıcı", "", "Yönetici" });
            cmbRol.Location = new Point(41, 368);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(306, 28);
            cmbRol.TabIndex = 9;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.LimeGreen;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Location = new Point(189, 418);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(132, 60);
            btnKaydet.TabIndex = 10;
            btnKaydet.Text = "KAYDET\t";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.Red;
            btnGeri.FlatStyle = FlatStyle.Flat;
            btnGeri.Location = new Point(351, 418);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(132, 60);
            btnGeri.TabIndex = 11;
            btnGeri.Text = "GERİ";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // FrmKullaniciEkle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 490);
            Controls.Add(btnGeri);
            Controls.Add(btnKaydet);
            Controls.Add(cmbRol);
            Controls.Add(lblRol);
            Controls.Add(txtSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(txtAdSoyad);
            Controls.Add(lblSifre);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(lblAdSoyad);
            Controls.Add(lblSayfaBaslik);
            Controls.Add(lblBaslik);
            Name = "FrmKullaniciEkle";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kullanıcı Ekle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblSayfaBaslik;
        private Label lblAdSoyad;
        private Label lblKullaniciAdi;
        private Label lblSifre;
        private TextBox txtAdSoyad;
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private Label lblRol;
        private ComboBox cmbRol;
        private Button btnKaydet;
        private Button btnGeri;
    }
}