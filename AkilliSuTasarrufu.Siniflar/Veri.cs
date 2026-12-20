using System;
using System.Collections.Generic;

namespace AkilliSuTasarrufu.Siniflar
{
    public static class Veri
    {
        public static List<Kisi> Kisiler = new List<Kisi>();
        public static List<TuketimKaydi> Kayitlar = new List<TuketimKaydi>();
        public static Kisi AktifKisi;   // giriş yapan kişi

        static Veri()
        {
            Kisiler.Add(new Yonetici("Yönetici", "admin", "1234") { Id = 1 });
            Kisiler.Add(new Kullanici("Ayşe Kaya", "ayse", "1234", 500) { Id = 2 });
            Kisiler.Add(new Kullanici("Ali Demir", "ali", "1234", 600) { Id = 3 });

            Kayitlar.Add(new TuketimKaydi(2, DateTime.Today.AddDays(-2), 150, "Duş") { Id = 1 });
            Kayitlar.Add(new TuketimKaydi(2, DateTime.Today.AddDays(-1), 200, "Bulaşık") { Id = 2 });
            Kayitlar.Add(new TuketimKaydi(3, DateTime.Today, 120, "Çamaşır") { Id = 3 });
        }

        public static Kisi GirisYap(string kullaniciAdi, string sifre)
        {
            foreach (Kisi k in Kisiler)
            {
                if (k.KullaniciAdi == kullaniciAdi && k.Sifre == sifre)
                    return k;
            }
            return null;
        }
    }
}