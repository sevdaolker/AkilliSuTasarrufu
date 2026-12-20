using AkilliSuTasarrufu.Siniflar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AkilliSuTasarrufu
{
    public partial class FrmTuketimEkle : Form
    {
        public FrmTuketimEkle()
        {
            InitializeComponent();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            double miktar;
            if (!double.TryParse(txtMiktar.Text, out miktar) || miktar <= 0)
            {
                MessageBox.Show("Miktar 0'dan büyük bir sayı olmalı.", "Uyarı");
                return;
            }

            if (dtpTarih.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Gelecek bir tarih girilemez.", "Uyarı");
                return;
            }

            TuketimKaydi kayit = new TuketimKaydi(Veri.AktifKisi.Id, dtpTarih.Value, miktar, txtNot.Text);
            kayit.Id = Veri.Kayitlar.Count + 1;
            Veri.Kayitlar.Add(kayit);

            MessageBox.Show("Kayıt eklendi.", "Başarılı");
            txtMiktar.Clear();
            txtNot.Clear();
        }
    }
}
