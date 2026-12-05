namespace ImageClassifier.Siniflandirma
{
    /// <summary>Arayüzde gösterilecek, yorumlanmış tahmin sonucu.</summary>
    public class TahminSonucu
    {
        public string DosyaYolu { get; }
        public string Etiket { get; }

        /// <summary>Tahmin edilen sınıfın olasılığı (0-1).</summary>
        public float Guven { get; }

        /// <summary>Tüm sınıflar, olasılığa göre büyükten küçüğe.</summary>
        public IReadOnlyList<(string Sinif, float Olasilik)> TumSkorlar { get; }

        public TahminSonucu(string dosyaYolu, string etiket, float guven, IReadOnlyList<(string, float)> tumSkorlar)
        {
            DosyaYolu = dosyaYolu;
            Etiket = etiket;
            Guven = guven;
            TumSkorlar = tumSkorlar;
        }
    }
}
