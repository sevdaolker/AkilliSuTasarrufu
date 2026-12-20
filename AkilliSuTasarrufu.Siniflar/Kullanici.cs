namespace AkilliSuTasarrufu.Siniflar
{
    // Kisi sınıfından miras alır
    public class Kullanici : Kisi
    {
        private double aylikHedef;   // Kullanıcıya özel alan (litre)

        // Kurucu 1: base() ile ana sınıfın boş kurucusunu çağırır
        public Kullanici() : base()
        {
            aylikHedef = 0;
        }

        // Kurucu 2: ortak bilgileri ana sınıfa gönderir
        public Kullanici(string adSoyad, string kullaniciAdi, string sifre, double aylikHedef)
            : base(adSoyad, kullaniciAdi, sifre)
        {
            AylikHedef = aylikHedef;
        }

        public double AylikHedef
        {
            get { return aylikHedef; }
            set
            {
                if (value >= 0)
                    aylikHedef = value;
            }
        }

        // Ana sınıftaki Rol'ü bu sınıfa göre değiştirir
        public override string Rol
        {
            get { return "Kullanıcı"; }
        }

        // ABSTRACT metodun doldurulması (zorunlu)
        public override string YetkiBilgisi()
        {
            return "Su tüketimi ekleyebilir, kendi kayıtlarını görüntüleyebilir.";
        }

        public override string BilgiGetir()
        {
            return base.BilgiGetir() + " - Rol: " + Rol + " - Aylık hedef: " + AylikHedef + " L";
        }
    }
}