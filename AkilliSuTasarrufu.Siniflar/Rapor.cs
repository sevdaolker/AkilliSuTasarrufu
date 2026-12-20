namespace AkilliSuTasarrufu.Siniflar
{
    public abstract class Rapor
    {
        private string ay;

        protected Rapor()
        {
            ay = "";
        }

        protected Rapor(string ay)
        {
            Ay = ay;
        }

        public string Ay
        {
            get { return ay; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    ay = value;
            }
        }

        // VIRTUAL: hazır başlık, alt sınıf değiştirebilir
        public virtual string BaslikGetir()
        {
            return Ay + " Raporu";
        }

        // ABSTRACT: her rapor kendi özetini yazmak zorunda
        public abstract string OzetGetir();
    }
}