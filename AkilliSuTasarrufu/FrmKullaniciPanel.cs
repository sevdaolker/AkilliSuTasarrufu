using AkilliSuTasarrufu.Siniflar;

namespace AkilliSuTasarrufu
{
    public partial class FrmKullaniciPanel : Form
    {
        public FrmKullaniciPanel()
        {
            InitializeComponent();
        }

        private void FrmKullaniciPanel_Load(object sender, EventArgs e)
        {

        }

        private void btnTuketimEkle_Click(object sender, EventArgs e)
        {
            new FrmTuketimEkle().ShowDialog();
        }

        private void btnTuketimlerimiGor_Click(object sender, EventArgs e)
        {
            new FrmTuketimlerim().ShowDialog();
        }

        private void btnAylikTuketim_Click(object sender, EventArgs e)
        {
            new FrmAylikTuketim().ShowDialog();
        }

        private void btnTasarruf_Click(object sender, EventArgs e)
        {
            new FrmTasarruf().ShowDialog();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTuketimlerimiGor_Click_1(object sender, EventArgs e)
        {
            new FrmTuketimlerim().ShowDialog();
        }

        private void btnAylikTuketim_Click_1(object sender, EventArgs e)
        {
            new FrmAylikTuketim().ShowDialog();
        }

        private void btnTasarruf_Click_1(object sender, EventArgs e)
        {
            new FrmTasarruf().ShowDialog();
        }

        private void btnCikis_Click_1(object sender, EventArgs e)
        {
            Veri.AktifKisi = null;
            foreach (Form f in Application.OpenForms)
            {
                if (f is Form1) f.Show();
            }
            this.Close();
        }
    }
}
