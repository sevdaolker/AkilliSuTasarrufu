namespace AkilliSuTasarrufu.Siniflar
{
    // abstract: Kisi'den doğrudan nesne üretilemez
    public abstract class Kisi : IYazdirilabilir
    {
        private int id;
        private string adSoyad;
        private string kullaniciAdi;
        private string sifre;

        // Abstract sınıfta kurucular protected olur
        protected Kisi()
        {
            adSoyad = "";
            kullaniciAdi = "";
            sifre = "";
        }

        protected Kisi(string adSoyad, string kullaniciAdi, string sifre)
        {
            AdSoyad = adSoyad;
            KullaniciAdi = kullaniciAdi;
            Sifre = sifre;
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string AdSoyad
        {
            get { return adSoyad; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    adSoyad = value;
            }
        }

        public string KullaniciAdi
        {
            get { return kullaniciAdi; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    kullaniciAdi = value;
            }
        }

        public string Sifre
        {
            get { return sifre; }
            set
            {
                if (value != null && value.Length >= 4)
                    sifre = value;
            }
        }

        // ABSTRACT: gövdesi yok, alt sınıflar doldurmak zorunda
        public abstract string Rol { get; }
        public abstract string YetkiBilgisi();

        // VIRTUAL: hazır kodu var, alt sınıf isterse değiştirir
        public virtual string BilgiGetir()
        {
            return AdSoyad + " (" + KullaniciAdi + ")";
        }

        public virtual string GirisMesaji()
        {
            return "Hoş geldiniz, " + AdSoyad;
        }

        // Interface'in zorunlu metodu
        public virtual string YazdirMetni()
        {
            return "[" + Rol + "] " + AdSoyad;
        }
    }
}