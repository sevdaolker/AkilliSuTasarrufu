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
    public partial class FrmKullaniciEkle : Form
    {
        public FrmKullaniciEkle()
        {
            InitializeComponent();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtAdSoyad.Text.Trim() == "" || txtKullaniciAdi.Text.Trim() == "" || cmbRol.SelectedIndex < 0)
            {
                MessageBox.Show("Tüm alanları doldurun ve rol seçin.", "Uyarı");
                return;
            }

            if (txtSifre.Text.Length < 4)
            {
                MessageBox.Show("Şifre en az 4 karakter olmalı.", "Uyarı");
                return;
            }

            foreach (Kisi k in Veri.Kisiler)
            {
                if (k.KullaniciAdi == txtKullaniciAdi.Text.Trim())
                {
                    MessageBox.Show("Bu kullanıcı adı zaten var.", "Uyarı");
                    return;
                }
            }

            Kisi yeni;
            if (cmbRol.Text == "Yönetici")
                yeni = new Yonetici(txtAdSoyad.Text.Trim(), txtKullaniciAdi.Text.Trim(), txtSifre.Text);
            else
                yeni = new Kullanici(txtAdSoyad.Text.Trim(), txtKullaniciAdi.Text.Trim(), txtSifre.Text, 0);

            yeni.Id = Veri.Kisiler.Count + 1;
            Veri.Kisiler.Add(yeni);

            MessageBox.Show("Kullanıcı eklendi.", "Başarılı");
            txtAdSoyad.Clear();
            txtKullaniciAdi.Clear();
            txtSifre.Clear();
        }
    }
}
