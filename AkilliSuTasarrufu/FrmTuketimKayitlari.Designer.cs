namespace AkilliSuTasarrufu
{
    partial class FrmTuketimKayitlari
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
            dgvKayitlar = new DataGridView();
            colKullanici = new DataGridViewTextBoxColumn();
            colTarih = new DataGridViewTextBoxColumn();
            colMiktar = new DataGridViewTextBoxColumn();
            btnGeri = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKayitlar).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.BackColor = Color.DeepSkyBlue;
            lblBaslik.Location = new Point(252, 9);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(313, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "AKILLI SU TASARRUFU VE TAKİP SİSTEMİ";
            // 
            // lblSayfaBaslik
            // 
            lblSayfaBaslik.AutoSize = true;
            lblSayfaBaslik.BackColor = Color.DeepSkyBlue;
            lblSayfaBaslik.Location = new Point(313, 47);
            lblSayfaBaslik.Name = "lblSayfaBaslik";
            lblSayfaBaslik.Size = new Size(141, 20);
            lblSayfaBaslik.TabIndex = 1;
            lblSayfaBaslik.Text = "TÜKETİM KAYITLARI";
            // 
            // dgvKayitlar
            // 
            dgvKayitlar.AllowUserToAddRows = false;
            dgvKayitlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKayitlar.BackgroundColor = Color.LightSkyBlue;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvKayitlar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvKayitlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKayitlar.Columns.AddRange(new DataGridViewColumn[] { colKullanici, colTarih, colMiktar });
            dgvKayitlar.EnableHeadersVisualStyles = false;
            dgvKayitlar.Location = new Point(204, 109);
            dgvKayitlar.Name = "dgvKayitlar";
            dgvKayitlar.ReadOnly = true;
            dgvKayitlar.RowHeadersWidth = 51;
            dgvKayitlar.Size = new Size(377, 188);
            dgvKayitlar.TabIndex = 2;
            // 
            // colKullanici
            // 
            colKullanici.HeaderText = "Kullanıcı";
            colKullanici.MinimumWidth = 6;
            colKullanici.Name = "colKullanici";
            colKullanici.ReadOnly = true;
            // 
            // colTarih
            // 
            colTarih.HeaderText = "Tarih";
            colTarih.MinimumWidth = 6;
            colTarih.Name = "colTarih";
            colTarih.ReadOnly = true;
            // 
            // colMiktar
            // 
            colMiktar.HeaderText = "Miktar (L)";
            colMiktar.MinimumWidth = 6;
            colMiktar.Name = "colMiktar";
            colMiktar.ReadOnly = true;
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.Red;
            btnGeri.FlatStyle = FlatStyle.Flat;
            btnGeri.Location = new Point(330, 339);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(124, 53);
            btnGeri.TabIndex = 3;
            btnGeri.Text = "GERİ";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // FrmTuketimKayitlari
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeri);
            Controls.Add(dgvKayitlar);
            Controls.Add(lblSayfaBaslik);
            Controls.Add(lblBaslik);
            Name = "FrmTuketimKayitlari";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tüketim Kayıtları";
            Load += FrmTuketimKayitlari_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKayitlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblSayfaBaslik;
        private DataGridView dgvKayitlar;
        private DataGridViewTextBoxColumn colKullanici;
        private DataGridViewTextBoxColumn colTarih;
        private DataGridViewTextBoxColumn colMiktar;
        private Button btnGeri;
    }
}