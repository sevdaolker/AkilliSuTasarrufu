namespace AkilliSuTasarrufu
{
    partial class FrmTasarruf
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
            lblBuAy = new Label();
            txtBuAy = new TextBox();
            lblGecenAy = new Label();
            txtGecenAy = new TextBox();
            lblSonuc = new Label();
            btnGeri = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.BackColor = Color.DeepSkyBlue;
            lblBaslik.Location = new Point(244, 19);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(332, 25);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "AKILLI SU TASARRUFU VE TAKİP SİSTEMİ";
            // 
            // lblSayfaBaslik
            // 
            lblSayfaBaslik.AutoSize = true;
            lblSayfaBaslik.BackColor = Color.DeepSkyBlue;
            lblSayfaBaslik.Location = new Point(298, 67);
            lblSayfaBaslik.Name = "lblSayfaBaslik";
            lblSayfaBaslik.Size = new Size(146, 20);
            lblSayfaBaslik.TabIndex = 1;
            lblSayfaBaslik.Text = "TASARRUF DURUMU";
            // 
            // lblBuAy
            // 
            lblBuAy.AutoSize = true;
            lblBuAy.BackColor = Color.Transparent;
            lblBuAy.Location = new Point(52, 125);
            lblBuAy.Name = "lblBuAy";
            lblBuAy.Size = new Size(47, 20);
            lblBuAy.TabIndex = 2;
            lblBuAy.Text = "Bu Ay";
            // 
            // txtBuAy
            // 
            txtBuAy.BackColor = Color.LightSkyBlue;
            txtBuAy.Location = new Point(52, 148);
            txtBuAy.Name = "txtBuAy";
            txtBuAy.ReadOnly = true;
            txtBuAy.Size = new Size(299, 27);
            txtBuAy.TabIndex = 3;
            txtBuAy.Text = "470 Litre";
            // 
            // lblGecenAy
            // 
            lblGecenAy.AutoSize = true;
            lblGecenAy.BackColor = Color.Transparent;
            lblGecenAy.Location = new Point(52, 219);
            lblGecenAy.Name = "lblGecenAy";
            lblGecenAy.Size = new Size(71, 20);
            lblGecenAy.TabIndex = 4;
            lblGecenAy.Text = "Geçen Ay";
            // 
            // txtGecenAy
            // 
            txtGecenAy.BackColor = Color.LightSkyBlue;
            txtGecenAy.Location = new Point(52, 242);
            txtGecenAy.Name = "txtGecenAy";
            txtGecenAy.ReadOnly = true;
            txtGecenAy.Size = new Size(299, 27);
            txtGecenAy.TabIndex = 5;
            txtGecenAy.Text = "520 Litre";
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSonuc.ForeColor = SystemColors.MenuHighlight;
            lblSonuc.Location = new Point(268, 305);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(176, 20);
            lblSonuc.TabIndex = 6;
            lblSonuc.Text = "50 Litre tasarruf ettiniz!";
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.Red;
            btnGeri.FlatStyle = FlatStyle.Flat;
            btnGeri.Location = new Point(288, 359);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(120, 56);
            btnGeri.TabIndex = 7;
            btnGeri.Text = "GERİ";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // FrmTasarruf
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeri);
            Controls.Add(lblSonuc);
            Controls.Add(txtGecenAy);
            Controls.Add(lblGecenAy);
            Controls.Add(txtBuAy);
            Controls.Add(lblBuAy);
            Controls.Add(lblSayfaBaslik);
            Controls.Add(lblBaslik);
            Name = "FrmTasarruf";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tasarruf Durumu";
            Load += FrmTasarruf_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblSayfaBaslik;
        private Label lblBuAy;
        private TextBox txtBuAy;
        private Label lblGecenAy;
        private TextBox txtGecenAy;
        private Label lblSonuc;
        private Button btnGeri;
    }
}