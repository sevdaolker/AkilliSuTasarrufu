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
    public partial class FrmKullanicilar : Form
    {
        public FrmKullanicilar()
        {
            InitializeComponent();
        }

        private void lblSayfaBaslik_Click(object sender, EventArgs e)
        {

        }

        private void FrmKullanicilar_Load(object sender, EventArgs e)
        {
            dgvKullanicilar.Rows.Clear();
            foreach (Kisi k in Veri.Kisiler)
            {
                dgvKullanicilar.Rows.Add(k.Id, k.AdSoyad, k.KullaniciAdi, k.Rol);
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.CurrentRow == null)
            {
                MessageBox.Show("Önce listeden bir kullanıcı seçin.", "Uyarı");
                return;
            }

            int id = Convert.ToInt32(dgvKullanicilar.CurrentRow.Cells[0].Value);

            if (id == Veri.AktifKisi.Id)
            {
                MessageBox.Show("Kendi hesabınızı silemezsiniz.", "Uyarı");
                return;
            }

            if (MessageBox.Show("Seçilen kullanıcı silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            Veri.Kisiler.RemoveAll(k => k.Id == id);
            Veri.Kayitlar.RemoveAll(k => k.KullaniciId == id);

            dgvKullanicilar.Rows.Clear();
            foreach (Kisi k in Veri.Kisiler)
                dgvKullanicilar.Rows.Add(k.Id, k.AdSoyad, k.KullaniciAdi, k.Rol);
        }
    }
}
