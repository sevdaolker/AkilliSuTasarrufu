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
    public partial class FrmYoneticiPanel : Form
    {
        public FrmYoneticiPanel()
        {
            InitializeComponent();
        }

        private void FrmYoneticiPanel_Load(object sender, EventArgs e)
        {

        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Veri.AktifKisi = null;
            foreach (Form f in Application.OpenForms)
            {
                if (f is Form1) f.Show();
            }
            this.Close();
        }

        private void btnKullanicilariGor_Click(object sender, EventArgs e)
        {
            new FrmKullanicilar().ShowDialog();
        }

        private void btnKullaniciEkle_Click(object sender, EventArgs e)
        {
            new FrmKullaniciEkle().ShowDialog();
        }

        private void btnTuketimKayitlari_Click(object sender, EventArgs e)
        {
            new FrmTuketimKayitlari().ShowDialog();
        }

        private void btnGenelBilgi_Click(object sender, EventArgs e)
        {
            new FrmGenelBilgi().ShowDialog();
        }
    }
}
