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
    public partial class FrmAylikTuketim : Form
    {
        public FrmAylikTuketim()
        {
            InitializeComponent();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbAy_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ay = cmbAy.SelectedIndex + 1;
            double toplam = 0;

            foreach (TuketimKaydi k in Veri.Kayitlar)
            {
                if (k.KullaniciId == Veri.AktifKisi.Id &&
                    k.Tarih.Month == ay &&
                    k.Tarih.Year == DateTime.Today.Year)
                    toplam += k.Miktar;
            }

            txtToplam.Text = toplam + " Litre";
        }
    }
}
