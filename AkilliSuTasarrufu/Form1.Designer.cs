namespace AkilliSuTasarrufu
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            btnGirisYap = new Button();
            lblGirisYap = new Label();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.BackColor = Color.DeepSkyBlue;
            lblBaslik.Location = new Point(214, 9);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(295, 38);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "AKILLI SU TASARRUFU VE TAKİP SİSTEMİ";
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.BackColor = Color.Transparent;
            lblKullaniciAdi.Location = new Point(26, 133);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(92, 20);
            lblKullaniciAdi.TabIndex = 1;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.BackColor = Color.LightSkyBlue;
            txtKullaniciAdi.Location = new Point(26, 166);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(350, 27);
            txtKullaniciAdi.TabIndex = 2;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.BackColor = Color.Transparent;
            lblSifre.Location = new Point(26, 231);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(39, 20);
            lblSifre.TabIndex = 3;
            lblSifre.Text = "Şifre";
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.LightSkyBlue;
            txtSifre.Location = new Point(26, 265);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(350, 27);
            txtSifre.TabIndex = 4;
            // 
            // btnGirisYap
            // 
            btnGirisYap.BackColor = Color.LimeGreen;
            btnGirisYap.Location = new Point(152, 330);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(94, 49);
            btnGirisYap.TabIndex = 5;
            btnGirisYap.Text = "GİRİŞ YAP";
            btnGirisYap.UseVisualStyleBackColor = false;
            btnGirisYap.Click += btnGirisYap_Click;
            // 
            // lblGirisYap
            // 
            lblGirisYap.AutoSize = true;
            lblGirisYap.BackColor = Color.LightSkyBlue;
            lblGirisYap.Location = new Point(327, 60);
            lblGirisYap.Name = "lblGirisYap";
            lblGirisYap.Size = new Size(66, 20);
            lblGirisYap.TabIndex = 6;
            lblGirisYap.Text = "Giriş Yap";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(lblGirisYap);
            Controls.Add(btnGirisYap);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(lblBaslik);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Giriş";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private Button btnGirisYap;
        private Label lblGirisYap;
    }
}
