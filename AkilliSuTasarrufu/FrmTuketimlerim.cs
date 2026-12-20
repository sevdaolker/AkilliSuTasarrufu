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
    public partial class FrmTuketimlerim : Form
    {
        public FrmTuketimlerim()
        {
            InitializeComponent();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmTuketimlerim_Load(object sender, EventArgs e)
        {
            dgvTuketimler.Rows.Clear();
            foreach (TuketimKaydi k in Veri.Kayitlar)
            {
                if (k.KullaniciId == Veri.AktifKisi.Id)
                    dgvTuketimler.Rows.Add(k.Tarih.ToShortDateString(), k.Miktar, k.Aciklama);
            }
        }
    }
}
