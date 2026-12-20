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
    public partial class FrmTuketimKayitlari : Form
    {
        public FrmTuketimKayitlari()
        {
            InitializeComponent();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmTuketimKayitlari_Load(object sender, EventArgs e)
        {
            dgvKayitlar.Rows.Clear();
            foreach (TuketimKaydi k in Veri.Kayitlar)
            {
                string kullanici = "";
                foreach (Kisi kisi in Veri.Kisiler)
                {
                    if (kisi.Id == k.KullaniciId) kullanici = kisi.KullaniciAdi;
                }
                dgvKayitlar.Rows.Add(kullanici, k.Tarih.ToShortDateString(), k.Miktar);
            }
        }
    }
}
