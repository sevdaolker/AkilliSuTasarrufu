namespace AkilliSuTasarrufu
{
    partial class FrmAylikTuketim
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
            lblAy = new Label();
            cmbAy = new ComboBox();
            lblToplam = new Label();
            txtToplam = new TextBox();
            btnGeri = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.BackColor = Color.DeepSkyBlue;
            lblBaslik.Location = new Point(242, 18);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(338, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "AKILLI SU TASARRUFU VE TAKİP SİSTEMİ";
            // 
            // lblSayfaBaslik
            // 
            lblSayfaBaslik.AutoSize = true;
            lblSayfaBaslik.BackColor = Color.LightSkyBlue;
            lblSayfaBaslik.Location = new Point(345, 67);
            lblSayfaBaslik.Name = "lblSayfaBaslik";
            lblSayfaBaslik.Size = new Size(110, 20);
            lblSayfaBaslik.TabIndex = 1;
            lblSayfaBaslik.Text = "AYLIK TÜKETİM";
            // 
            // lblAy
            // 
            lblAy.AutoSize = true;
            lblAy.BackColor = Color.Transparent;
            lblAy.Location = new Point(47, 128);
            lblAy.Name = "lblAy";
            lblAy.Size = new Size(76, 20);
            lblAy.TabIndex = 2;
            lblAy.Text = "Ay Seçiniz";
            // 
            // cmbAy
            // 
            cmbAy.BackColor = Color.LightSkyBlue;
            cmbAy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAy.FormattingEnabled = true;
            cmbAy.Items.AddRange(new object[] { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" });
            cmbAy.Location = new Point(47, 151);
            cmbAy.Name = "cmbAy";
            cmbAy.Size = new Size(250, 28);
            cmbAy.TabIndex = 3;
            cmbAy.SelectedIndexChanged += cmbAy_SelectedIndexChanged;
            // 
            // lblToplam
            // 
            lblToplam.AutoSize = true;
            lblToplam.BackColor = Color.Transparent;
            lblToplam.Location = new Point(47, 216);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(155, 20);
            lblToplam.TabIndex = 4;
            lblToplam.Text = "Toplam Aylık Tüketim:";
            // 
            // txtToplam
            // 
            txtToplam.BackColor = Color.LightSkyBlue;
            txtToplam.Location = new Point(47, 248);
            txtToplam.Name = "txtToplam";
            txtToplam.ReadOnly = true;
            txtToplam.Size = new Size(250, 27);
            txtToplam.TabIndex = 5;
            txtToplam.Text = "470 Litre";
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.Red;
            btnGeri.FlatStyle = FlatStyle.Flat;
            btnGeri.Location = new Point(242, 346);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(140, 58);
            btnGeri.TabIndex = 6;
            btnGeri.Text = "GERİ";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // FrmAylikTuketim
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeri);
            Controls.Add(txtToplam);
            Controls.Add(lblToplam);
            Controls.Add(cmbAy);
            Controls.Add(lblAy);
            Controls.Add(lblSayfaBaslik);
            Controls.Add(lblBaslik);
            Name = "FrmAylikTuketim";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Aylık Tüketim";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblSayfaBaslik;
        private Label lblAy;
        private ComboBox cmbAy;
        private Label lblToplam;
        private TextBox txtToplam;
        private Button btnGeri;
    }
}