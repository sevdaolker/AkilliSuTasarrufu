using AkilliSuTasarrufu.Siniflar;

namespace AkilliSuTasarrufu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            if (txtKullaniciAdi.Text == "" || txtSifre.Text == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş olamaz.", "Uyarı");
                return;
            }

            Kisi kisi = Veri.GirisYap(txtKullaniciAdi.Text, txtSifre.Text);

            if (kisi == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Hata");
                return;
            }

            Veri.AktifKisi = kisi;
            MessageBox.Show(kisi.GirisMesaji(), "Giriş Başarılı");

            if (kisi.Rol == "Yönetici")
            {
                FrmYoneticiPanel frm = new FrmYoneticiPanel();
                frm.Show();
            }
            else
            {
                FrmKullaniciPanel frm = new FrmKullaniciPanel();
                frm.Show();
            }
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnTest_Click(object sender, EventArgs e)
        {

        }
    }
}
