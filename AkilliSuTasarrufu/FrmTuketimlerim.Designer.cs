namespace AkilliSuTasarrufu
{
    partial class FrmTuketimlerim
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
            dgvTuketimler = new DataGridView();
            colTarih = new DataGridViewTextBoxColumn();
            colMiktar = new DataGridViewTextBoxColumn();
            colNot = new DataGridViewTextBoxColumn();
            btnGeri = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTuketimler).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.BackColor = Color.DeepSkyBlue;
            lblBaslik.Location = new Point(231, 19);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(332, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "AKILLI SU TASARRUFU VE TAKİP SİSTEMİ";
            // 
            // lblSayfaBaslik
            // 
            lblSayfaBaslik.AutoSize = true;
            lblSayfaBaslik.BackColor = Color.DeepSkyBlue;
            lblSayfaBaslik.Location = new Point(332, 69);
            lblSayfaBaslik.Name = "lblSayfaBaslik";
            lblSayfaBaslik.Size = new Size(110, 20);
            lblSayfaBaslik.TabIndex = 1;
            lblSayfaBaslik.Text = "TÜKETİMLERİM";
            // 
            // dgvTuketimler
            // 
            dgvTuketimler.AllowUserToAddRows = false;
            dgvTuketimler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTuketimler.BackgroundColor = Color.LightSkyBlue;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.GradientActiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvTuketimler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTuketimler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTuketimler.Columns.AddRange(new DataGridViewColumn[] { colTarih, colMiktar, colNot });
            dgvTuketimler.EnableHeadersVisualStyles = false;
            dgvTuketimler.Location = new Point(249, 140);
            dgvTuketimler.Name = "dgvTuketimler";
            dgvTuketimler.ReadOnly = true;
            dgvTuketimler.RowHeadersWidth = 51;
            dgvTuketimler.Size = new Size(300, 188);
            dgvTuketimler.TabIndex = 2;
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
            colMiktar.HeaderText = "Miktar (Litre)";
            colMiktar.MinimumWidth = 6;
            colMiktar.Name = "colMiktar";
            colMiktar.ReadOnly = true;
            // 
            // colNot
            // 
            colNot.HeaderText = "Not";
            colNot.MinimumWidth = 6;
            colNot.Name = "colNot";
            colNot.ReadOnly = true;
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.Red;
            btnGeri.FlatStyle = FlatStyle.Flat;
            btnGeri.Location = new Point(352, 361);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(113, 58);
            btnGeri.TabIndex = 3;
            btnGeri.Text = "GERİ";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // FrmTuketimlerim
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeri);
            Controls.Add(dgvTuketimler);
            Controls.Add(lblSayfaBaslik);
            Controls.Add(lblBaslik);
            Name = "FrmTuketimlerim";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tüketimlerimi Gör";
            Load += FrmTuketimlerim_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTuketimler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblSayfaBaslik;
        private DataGridView dgvTuketimler;
        private DataGridViewTextBoxColumn colTarih;
        private DataGridViewTextBoxColumn colMiktar;
        private DataGridViewTextBoxColumn colNot;
        private Button btnGeri;
    }
}