using Microsoft.ML.Data;

namespace ImageClassifier.Siniflandirma
{
    /// <summary>ML.NET'in tahmin çıktısının okunduğu sınıf.</summary>
    public class GoruntuTahmini
    {
        [ColumnName("PredictedLabel")]
        public string TahminEtiketi { get; set; } = "";

        // Her sınıf için olasılık (sıralama, modeldeki sınıf sırasıyla aynıdır)
        [ColumnName("Score")]
        public float[] Skorlar { get; set; } = Array.Empty<float>();
    }
}
