using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Siniflandirma
{
    /// <summary>
    /// Eğitilmiş modeli (model.zip) yükler ve görüntüler için tahmin yapar (modelin tüketilmesi).
    /// </summary>
    public sealed class GoruntuSiniflandirici : IDisposable
    {
        private readonly PredictionEngine<GoruntuGirdisi, GoruntuTahmini> motor;
        private readonly string[] siniflar;

        public IReadOnlyList<string> Siniflar => siniflar;
        public string ModelYolu { get; }

        /// <summary>
        /// Modeli yükler. Dosya yoksa FileNotFoundException, model okunamazsa InvalidDataException fırlatır.
        /// </summary>
        public GoruntuSiniflandirici(string modelYolu)
        {
            if (!File.Exists(modelYolu))
                throw new FileNotFoundException("Model dosyası bulunamadı. Önce 'Model Eğitimi' sekmesinden modeli eğitin.", modelYolu);

            ModelYolu = modelYolu;
            MLContext ml = new MLContext();
            ITransformer model;
            DataViewSchema girdiSemasi;
            try
            {
                model = ml.Model.Load(modelYolu, out girdiSemasi);
            }
            catch (Exception ex) when (ex is not FileNotFoundException)
            {
                throw new InvalidDataException("Model dosyası okunamadı veya bozuk: " + ex.Message, ex);
            }

            motor = ml.Model.CreatePredictionEngine<GoruntuGirdisi, GoruntuTahmini>(model);

            // Skor dizisindeki sıra, etiket anahtarlarının sırasıyla aynıdır
            VBuffer<ReadOnlyMemory<char>> anahtarlar = default;
            model.GetOutputSchema(girdiSemasi)["LabelAsKey"].GetKeyValues(ref anahtarlar);
            siniflar = anahtarlar.DenseValues().Select(a => a.ToString()).ToArray();
        }

        /// <summary>Tek bir görüntünün kategorisini tahmin eder.</summary>
        public TahminSonucu Tahminle(string goruntuYolu)
        {
            if (!File.Exists(goruntuYolu))
                throw new FileNotFoundException("Görüntü dosyası bulunamadı.", goruntuYolu);
            if (!VeriSetiOkuyucu.GoruntuDosyasiMi(goruntuYolu))
                throw new InvalidDataException("Desteklenmeyen dosya türü. Desteklenenler: " + string.Join(", ", VeriSetiOkuyucu.Uzantilar));

            GoruntuTahmini tahmin;
            try
            {
                tahmin = motor.Predict(new GoruntuGirdisi { ImagePath = goruntuYolu });
            }
            catch (Exception ex) when (ex is not FileNotFoundException)
            {
                throw new InvalidDataException("Görüntü işlenemedi (dosya bozuk veya geçersiz olabilir): " + ex.Message, ex);
            }

            List<(string, float)> tumSkorlar = siniflar
                .Select((sinif, i) => (sinif, i < tahmin.Skorlar.Length ? tahmin.Skorlar[i] : 0f))
                .OrderByDescending(x => x.Item2)
                .ToList();

            float guven = tumSkorlar.FirstOrDefault(x => x.Item1 == tahmin.TahminEtiketi).Item2;
            return new TahminSonucu(goruntuYolu, tahmin.TahminEtiketi, guven, tumSkorlar);
        }

        public void Dispose()
        {
            motor.Dispose();
        }
    }
}
