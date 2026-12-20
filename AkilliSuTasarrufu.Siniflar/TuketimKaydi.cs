using System;

namespace AkilliSuTasarrufu.Siniflar
{
    public class TuketimKaydi
    {
        // Gizli alanlar (dışarıdan erişilemez)
        private int id;
        private int kullaniciId;
        private DateTime tarih;
        private double miktar;
        private string aciklama;

        // Kurucu metot 1: parametresiz
        public TuketimKaydi()
        {
            tarih = DateTime.Today;
            aciklama = "";
        }

        // Kurucu metot 2: parametreli
        public TuketimKaydi(int kullaniciId, DateTime tarih, double miktar, string aciklama)
        {
            KullaniciId = kullaniciId;
            Tarih = tarih;
            Miktar = miktar;
            Aciklama = aciklama;
        }
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public int KullaniciId
        {
            get { return kullaniciId; }
            set
            {
                if (value > 0)
                    kullaniciId = value;
            }
        }

        public DateTime Tarih
        {
            get { return tarih; }
            set
            {
                if (value.Date <= DateTime.Today)
                    tarih = value;
            }
        }

        public double Miktar
        {
            get { return miktar; }
            set
            {
                if (value > 0)
                    miktar = value;
            }
        }

        public string Aciklama
        {
            get { return aciklama; }
            set
            {
                // Not boş olabilir, ama null olmasın
                aciklama = value ?? "";
            }
        }
    }
}