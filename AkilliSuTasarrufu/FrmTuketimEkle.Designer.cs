namespace AkilliSuTasarrufu
{
    partial class FrmTuketimEkle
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
            lblTarih = new Label();
            dtpTarih = new DateTimePicker();
            lblNot = new Label();
            txtNot = new TextBox();
            btnGeri = new Button();
            btnKaydet = new Button();
            txtMiktar = new TextBox();
            lblMiktar = new Label();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.BackColor = Color.DeepSkyBlue;
            lblBaslik.Location = new Point(221, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(326, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "AKILLI SU TASARRUFU VE TAKİP SİSTEMİ";
            // 
            // lblSayfaBaslik
            // 
            lblSayfaBaslik.AutoSize = true;
            lblSayfaBaslik.BackColor = Color.DeepSkyBlue;
            lblSayfaBaslik.Location = new Point(322, 62);
            lblSayfaBaslik.Name = "lblSayfaBaslik";
            lblSayfaBaslik.Size = new Size(117, 20);
            lblSayfaBaslik.TabIndex = 1;
            lblSayfaBaslik.Text = "Su Tüketimi Ekle";
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.BackColor = Color.Transparent;
            lblTarih.Location = new Point(69, 129);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(40, 20);
            lblTarih.TabIndex = 2;
            lblTarih.Text = "Tarih";
            // 
            // dtpTarih
            // 
            dtpTarih.Location = new Point(69, 161);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(281, 27);
            dtpTarih.TabIndex = 3;
            // 
            // lblNot
            // 
            lblNot.AutoSize = true;
            lblNot.BackColor = Color.Transparent;
            lblNot.Location = new Point(69, 291);
            lblNot.Name = "lblNot";
            lblNot.Size = new Size(34, 20);
            lblNot.TabIndex = 4;
            lblNot.Text = "Not";
            // 
            // txtNot
            // 
            txtNot.BackColor = Color.LightSkyBlue;
            txtNot.Location = new Point(69, 314);
            txtNot.Name = "txtNot";
            txtNot.Size = new Size(281, 27);
            txtNot.TabIndex = 5;
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.Red;
            btnGeri.Location = new Point(142, 367);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(113, 50);
            btnGeri.TabIndex = 6;
            btnGeri.Text = "GERİ";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.LimeGreen;
            btnKaydet.Location = new Point(306, 367);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(113, 50);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "KAYDET";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // txtMiktar
            // 
            txtMiktar.BackColor = Color.LightSkyBlue;
            txtMiktar.Location = new Point(69, 242);
            txtMiktar.Name = "txtMiktar";
            txtMiktar.Size = new Size(281, 27);
            txtMiktar.TabIndex = 8;
            // 
            // lblMiktar
            // 
            lblMiktar.AutoSize = true;
            lblMiktar.Location = new Point(69, 219);
            lblMiktar.Name = "lblMiktar";
            lblMiktar.Size = new Size(94, 20);
            lblMiktar.TabIndex = 9;
            lblMiktar.Text = "Miktar (Litre)";
            // 
            // FrmTuketimEkle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(lblMiktar);
            Controls.Add(txtMiktar);
            Controls.Add(btnKaydet);
            Controls.Add(btnGeri);
            Controls.Add(txtNot);
            Controls.Add(lblNot);
            Controls.Add(dtpTarih);
            Controls.Add(lblTarih);
            Controls.Add(lblSayfaBaslik);
            Controls.Add(lblBaslik);
            Name = "FrmTuketimEkle";
            Text = "Su Tüketimi Ekle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblSayfaBaslik;
        private Label lblTarih;
        private DateTimePicker dtpTarih;
        private Label lblNot;
        private TextBox txtNot;
        private Button btnGeri;
        private Button btnKaydet;
        private TextBox txtMiktar;
        private Label lblMiktar;
    }
}