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
    public partial class FrmTasarruf : Form
    {
        public FrmTasarruf()
        {
            InitializeComponent();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmTasarruf_Load(object sender, EventArgs e)
        {
            DateTime bugun = DateTime.Today;
            DateTime gecen = bugun.AddMonths(-1);
            double buAy = 0;
            double gecenAy = 0;

            foreach (TuketimKaydi k in Veri.Kayitlar)
            {
                if (k.KullaniciId != Veri.AktifKisi.Id) continue;

                if (k.Tarih.Month == bugun.Month && k.Tarih.Year == bugun.Year)
                    buAy += k.Miktar;
                else if (k.Tarih.Month == gecen.Month && k.Tarih.Year == gecen.Year)
                    gecenAy += k.Miktar;
            }

            Rapor rapor = new TasarrufRapor(bugun.ToString("MMMM"), buAy, gecenAy);

            txtBuAy.Text = buAy + " Litre";
            txtGecenAy.Text = gecenAy + " Litre";
            lblSonuc.Text = rapor.OzetGetir();
        }
    }
}
