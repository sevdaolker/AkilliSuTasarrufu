namespace AkilliSuTasarrufu.Siniflar
{
    public class Yonetici : Kisi
    {
        public Yonetici() : base()
        {
        }

        public Yonetici(string adSoyad, string kullaniciAdi, string sifre)
            : base(adSoyad, kullaniciAdi, sifre)
        {
        }

        public override string Rol
        {
            get { return "Yönetici"; }
        }

        // ABSTRACT metodun doldurulması (zorunlu)
        public override string YetkiBilgisi()
        {
            return "Tüm kullanıcıları ve tüm tüketim kayıtlarını yönetebilir.";
        }

        // VIRTUAL metodun değiştirilmesi (isteğe bağlı)
        public override string GirisMesaji()
        {
            return "Yönetici paneline hoş geldiniz, " + AdSoyad;
        }

        public override string BilgiGetir()
        {
            return base.BilgiGetir() + " - Rol: " + Rol;
        }
    }
}