namespace AkilliSuTasarrufu
{
    partial class FrmKullanicilar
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            lblBaslik = new Label();
            lblSayfaBaslik = new Label();
            dgvKullanicilar = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colAd = new DataGridViewTextBoxColumn();
            colKullaniciAdi = new DataGridViewTextBoxColumn();
            colRol = new DataGridViewTextBoxColumn();
            btnSil = new Button();
            btnGeri = new Button();
            btnDuzenle = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.BackColor = Color.DeepSkyBlue;
            lblBaslik.Location = new Point(238, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(305, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "AKILLI SU TASARRUFU VE TAKİP SİSTEMİ";
            // 
            // lblSayfaBaslik
            // 
            lblSayfaBaslik.AutoSize = true;
            lblSayfaBaslik.BackColor = Color.DeepSkyBlue;
            lblSayfaBaslik.Location = new Point(271, 65);
            lblSayfaBaslik.Name = "lblSayfaBaslik";
            lblSayfaBaslik.Size = new Size(198, 20);
            lblSayfaBaslik.TabIndex = 1;
            lblSayfaBaslik.Text = "KULLANICILARI GÖRÜNTÜLE";
            lblSayfaBaslik.Click += lblSayfaBaslik_Click;
            // 
            // dgvKullanicilar
            // 
            dgvKullanicilar.AllowUserToAddRows = false;
            dgvKullanicilar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKullanicilar.BackgroundColor = Color.LightSkyBlue;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.InactiveCaption;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvKullanicilar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvKullanicilar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKullanicilar.Columns.AddRange(new DataGridViewColumn[] { colId, colAd, colKullaniciAdi, colRol });
            dgvKullanicilar.EnableHeadersVisualStyles = false;
            dgvKullanicilar.Location = new Point(147, 140);
            dgvKullanicilar.Name = "dgvKullanicilar";
            dgvKullanicilar.ReadOnly = true;
            dgvKullanicilar.RowHeadersWidth = 51;
            dgvKullanicilar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKullanicilar.Size = new Size(453, 188);
            dgvKullanicilar.TabIndex = 2;
            // 
            // colId
            // 
            colId.HeaderText = "Id";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colAd
            // 
            colAd.HeaderText = "Ad";
            colAd.MinimumWidth = 6;
            colAd.Name = "colAd";
            colAd.ReadOnly = true;
            // 
            // colKullaniciAdi
            // 
            colKullaniciAdi.HeaderText = "Kullanıcı Adı";
            colKullaniciAdi.MinimumWidth = 6;
            colKullaniciAdi.Name = "colKullaniciAdi";
            colKullaniciAdi.ReadOnly = true;
            // 
            // colRol
            // 
            colRol.HeaderText = "\tRol";
            colRol.MinimumWidth = 6;
            colRol.Name = "colRol";
            colRol.ReadOnly = true;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.Red;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Location = new Point(164, 358);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(116, 52);
            btnSil.TabIndex = 3;
            btnSil.Text = "SİL";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.Red;
            btnGeri.FlatStyle = FlatStyle.Flat;
            btnGeri.Location = new Point(484, 358);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(116, 52);
            btnGeri.TabIndex = 4;
            btnGeri.Text = "GERİ";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // btnDuzenle
            // 
            btnDuzenle.BackColor = Color.LimeGreen;
            btnDuzenle.Location = new Point(322, 358);
            btnDuzenle.Name = "btnDuzenle";
            btnDuzenle.Size = new Size(128, 56);
            btnDuzenle.TabIndex = 5;
            btnDuzenle.Text = "DÜZENLE";
            btnDuzenle.UseVisualStyleBackColor = false;
            // 
            // FrmKullanicilar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDuzenle);
            Controls.Add(btnGeri);
            Controls.Add(btnSil);
            Controls.Add(dgvKullanicilar);
            Controls.Add(lblSayfaBaslik);
            Controls.Add(lblBaslik);
            Name = "FrmKullanicilar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kullanıcıları Görüntüle";
            Load += FrmKullanicilar_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblSayfaBaslik;
        private DataGridView dgvKullanicilar;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colAd;
        private DataGridViewTextBoxColumn colKullaniciAdi;
        private DataGridViewTextBoxColumn colRol;
        private Button btnSil;
        private Button btnGeri;
        private Button btnDuzenle;
    }
}