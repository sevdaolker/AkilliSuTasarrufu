namespace AkilliSuTasarrufu.Siniflar
{
    public class TasarrufRapor : Rapor, IYazdirilabilir
    {
        private double buAyToplam;
        private double gecenAyToplam;

        public TasarrufRapor() : base()
        {
            buAyToplam = 0;
            gecenAyToplam = 0;
        }

        public TasarrufRapor(string ay, double buAyToplam, double gecenAyToplam)
            : base(ay)
        {
            BuAyToplam = buAyToplam;
            GecenAyToplam = gecenAyToplam;
        }

        public double BuAyToplam
        {
            get { return buAyToplam; }
            set
            {
                if (value >= 0)
                    buAyToplam = value;
            }
        }

        public double GecenAyToplam
        {
            get { return gecenAyToplam; }
            set
            {
                if (value >= 0)
                    gecenAyToplam = value;
            }
        }

        public double TasarrufMiktari
        {
            get { return gecenAyToplam - buAyToplam; }
        }

        public string Mesaj
        {
            get
            {
                if (TasarrufMiktari > 0)
                    return TasarrufMiktari + " Litre tasarruf ettiniz!";
                else if (TasarrufMiktari < 0)
                    return (-TasarrufMiktari) + " Litre fazla tükettiniz!";
                else
                    return "Geçen ayla aynı miktarda tükettiniz.";
            }
        }

        // ABSTRACT metodun doldurulması (zorunlu)
        public override string OzetGetir()
        {
            return Mesaj;
        }

        // VIRTUAL metodun değiştirilmesi
        public override string BaslikGetir()
        {
            return "Tasarruf " + base.BaslikGetir();
        }

        public string YazdirMetni()
        {
            return BaslikGetir() + ": " + Mesaj;
        }
    }
}