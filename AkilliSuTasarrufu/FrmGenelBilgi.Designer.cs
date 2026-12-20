namespace AkilliSuTasarrufu
{
    partial class FrmGenelBilgi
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
            lblToplam = new Label();
            txtToplam = new TextBox();
            lblOrtalama = new Label();
            lblEnCok = new Label();
            txtOrtalama = new TextBox();
            txtEnCok = new TextBox();
            btnGeri = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.BackColor = Color.DeepSkyBlue;
            lblBaslik.Location = new Point(247, 21);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(326, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "AKILLI SU TASARRUFU VE TAKİP SİSTEMİ";
            // 
            // lblSayfaBaslik
            // 
            lblSayfaBaslik.AutoSize = true;
            lblSayfaBaslik.BackColor = Color.DeepSkyBlue;
            lblSayfaBaslik.Location = new Point(316, 59);
            lblSayfaBaslik.Name = "lblSayfaBaslik";
            lblSayfaBaslik.Size = new Size(183, 20);
            lblSayfaBaslik.TabIndex = 1;
            lblSayfaBaslik.Text = "GENEL TÜKETİM BİLGİLERİ";
            // 
            // lblToplam
            // 
            lblToplam.AutoSize = true;
            lblToplam.BackColor = Color.Transparent;
            lblToplam.Location = new Point(38, 106);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(116, 20);
            lblToplam.TabIndex = 2;
            lblToplam.Text = "Toplam Tüketim";
            // 
            // txtToplam
            // 
            txtToplam.BackColor = Color.LightSkyBlue;
            txtToplam.Location = new Point(38, 129);
            txtToplam.Name = "txtToplam";
            txtToplam.ReadOnly = true;
            txtToplam.Size = new Size(261, 27);
            txtToplam.TabIndex = 3;
            txtToplam.Text = "3.450 Litre";
            // 
            // lblOrtalama
            // 
            lblOrtalama.AutoSize = true;
            lblOrtalama.BackColor = Color.Transparent;
            lblOrtalama.Location = new Point(38, 199);
            lblOrtalama.Name = "lblOrtalama";
            lblOrtalama.Size = new Size(162, 20);
            lblOrtalama.TabIndex = 4;
            lblOrtalama.Text = "Kullanıcı Başı Ortalama";
            // 
            // lblEnCok
            // 
            lblEnCok.AutoSize = true;
            lblEnCok.BackColor = Color.Transparent;
            lblEnCok.Location = new Point(38, 288);
            lblEnCok.Name = "lblEnCok";
            lblEnCok.Size = new Size(110, 20);
            lblEnCok.TabIndex = 5;
            lblEnCok.Text = "En Çok Tüketen";
            // 
            // txtOrtalama
            // 
            txtOrtalama.BackColor = Color.LightSkyBlue;
            txtOrtalama.Location = new Point(38, 222);
            txtOrtalama.Name = "txtOrtalama";
            txtOrtalama.ReadOnly = true;
            txtOrtalama.Size = new Size(261, 27);
            txtOrtalama.TabIndex = 6;
            txtOrtalama.Text = "690 Litre";
            // 
            // txtEnCok
            // 
            txtEnCok.BackColor = Color.LightSkyBlue;
            txtEnCok.Location = new Point(38, 311);
            txtEnCok.Name = "txtEnCok";
            txtEnCok.ReadOnly = true;
            txtEnCok.Size = new Size(261, 27);
            txtEnCok.TabIndex = 7;
            txtEnCok.Text = "Ali Demir";
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.Red;
            btnGeri.FlatStyle = FlatStyle.Flat;
            btnGeri.Location = new Point(256, 368);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(139, 56);
            btnGeri.TabIndex = 8;
            btnGeri.Text = "GERİ";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // FrmGenelBilgi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeri);
            Controls.Add(txtEnCok);
            Controls.Add(txtOrtalama);
            Controls.Add(lblEnCok);
            Controls.Add(lblOrtalama);
            Controls.Add(txtToplam);
            Controls.Add(lblToplam);
            Controls.Add(lblSayfaBaslik);
            Controls.Add(lblBaslik);
            Name = "FrmGenelBilgi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Genel Tüketim Bilgileri";
            Load += FrmGenelBilgi_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblSayfaBaslik;
        private Label lblToplam;
        private TextBox txtToplam;
        private Label lblOrtalama;
        private Label lblEnCok;
        private TextBox txtOrtalama;
        private TextBox txtEnCok;
        private Button btnGeri;
    }
}