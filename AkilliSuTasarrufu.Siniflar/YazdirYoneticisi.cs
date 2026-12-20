using System.Collections.Generic;

namespace AkilliSuTasarrufu.Siniflar
{
    public static class YazdirYoneticisi
    {
        // Polimorfizm: liste içinde Kullanici, Yonetici ve TasarrufRapor olabilir.
        // Hepsi IYazdirilabilir olduğu için aynı döngüde, aynı metotla çağrılır.
        public static string HepsiniYazdir(List<IYazdirilabilir> liste)
        {
            string sonuc = "";
            foreach (IYazdirilabilir oge in liste)
            {
                sonuc += oge.YazdirMetni() + "\n";
            }
            return sonuc;
        }
    }
}