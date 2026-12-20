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
    public partial class FrmGenelBilgi : Form
    {
        public FrmGenelBilgi()
        {
            InitializeComponent();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmGenelBilgi_Load(object sender, EventArgs e)
        {
            double toplam = 0;
            int kullaniciSayisi = 0;

            foreach (TuketimKaydi k in Veri.Kayitlar)
                toplam += k.Miktar;

            string enCokKisi = "-";
            double enCokMiktar = 0;

            foreach (Kisi kisi in Veri.Kisiler)
            {
                if (kisi.Rol != "Kullanıcı") continue;
                kullaniciSayisi++;

                double kisiToplam = 0;
                foreach (TuketimKaydi k in Veri.Kayitlar)
                {
                    if (k.KullaniciId == kisi.Id) kisiToplam += k.Miktar;
                }

                if (kisiToplam > enCokMiktar)
                {
                    enCokMiktar = kisiToplam;
                    enCokKisi = kisi.AdSoyad;
                }
            }

            double ortalama = kullaniciSayisi > 0 ? toplam / kullaniciSayisi : 0;

            txtToplam.Text = toplam + " Litre";
            txtOrtalama.Text = Math.Round(ortalama, 1) + " Litre";
            txtEnCok.Text = enCokKisi;
        }
    }
}
