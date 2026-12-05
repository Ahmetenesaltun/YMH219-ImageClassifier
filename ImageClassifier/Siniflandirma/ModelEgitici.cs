using System.Diagnostics;
using Microsoft.ML;
using Microsoft.ML.Vision;

namespace ImageClassifier.Siniflandirma
{
    /// <summary>
    /// ML.NET ile görüntü sınıflandırma modelini kodla eğitir.
    /// Önceden eğitilmiş MobileNetV2 ağı üzerinde transfer learning yapılır (ImageClassificationTrainer).
    /// </summary>
    public class ModelEgitici
    {
        public int Epoch { get; set; } = 40;
        public float OgrenmeOrani { get; set; } = 0.01f;
        public double TestOrani { get; set; } = 0.2;

        /// <summary>
        /// Veri klasöründeki görüntülerle modeli eğitir, test bölümünde doğruluğu ölçer ve modeli kaydeder.
        /// Uzun sürdüğü için arka plan iş parçacığında çağrılmalıdır.
        /// </summary>
        public EgitimSonucu Egit(string veriKlasoru, string modelYolu, IProgress<string> gunluk)
        {
            Stopwatch sayac = Stopwatch.StartNew();
            EgitimSonucu sonuc = new EgitimSonucu { ModelYolu = modelYolu };

            List<GoruntuGirdisi> goruntuler = VeriSetiOkuyucu.Oku(veriKlasoru);
            sonuc.Siniflar.AddRange(goruntuler.Select(g => g.Label).Distinct().OrderBy(s => s));
            gunluk.Report($"{goruntuler.Count} görüntü bulundu. Kategoriler: {string.Join(", ", sonuc.Siniflar)}");

            MLContext ml = new MLContext(seed: 1);
            IDataView tumVeri = ml.Data.ShuffleRows(ml.Data.LoadFromEnumerable(goruntuler), seed: 1);
            DataOperationsCatalog.TrainTestData bolum = ml.Data.TrainTestSplit(tumVeri, testFraction: TestOrani, seed: 1);

            // 1) Ön işleme: etiketi sayısal anahtara çevir, görüntüyü byte dizisi olarak yükle
            var onIsleme = ml.Transforms.Conversion.MapValueToKey(outputColumnName: "LabelAsKey", inputColumnName: "Label")
                .Append(ml.Transforms.LoadRawImageBytes(outputColumnName: "Image", imageFolder: null, inputColumnName: "ImagePath"));

            IDataView dogrulamaVerisi = onIsleme.Fit(bolum.TrainSet).Transform(bolum.TestSet);

            // 2) Eğitici: MobileNetV2 tabanlı transfer learning
            ImageClassificationTrainer.Options secenekler = new ImageClassificationTrainer.Options
            {
                FeatureColumnName = "Image",
                LabelColumnName = "LabelAsKey",
                Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
                Epoch = Epoch,
                BatchSize = 10,
                LearningRate = OgrenmeOrani,
                ValidationSet = dogrulamaVerisi,
                WorkspacePath = Path.Combine(Path.GetTempPath(), "YMH219-ImageClassifier"),
                MetricsCallback = metrik => gunluk.Report(metrik.ToString())
            };

            // 3) Tahmin edilen sayısal anahtarı tekrar metin etikete çevir
            var pipeline = onIsleme
                .Append(ml.MulticlassClassification.Trainers.ImageClassification(secenekler))
                .Append(ml.Transforms.Conversion.MapKeyToValue(outputColumnName: "PredictedLabel", inputColumnName: "PredictedLabel"));

            gunluk.Report("Eğitim başladı (ilk çalıştırmada MobileNetV2 temel modeli indirilir)...");
            ITransformer model = pipeline.Fit(bolum.TrainSet);

            string? klasor = Path.GetDirectoryName(modelYolu);
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);
            ml.Model.Save(model, bolum.TrainSet.Schema, modelYolu);
            gunluk.Report($"Model kaydedildi: {modelYolu}");

            // 4) Test görüntüleriyle doğruluk ölçümü (model eğitimde bu görüntüleri görmedi)
            List<GoruntuGirdisi> testListesi = ml.Data.CreateEnumerable<GoruntuGirdisi>(bolum.TestSet, reuseRowObject: false).ToList();
            sonuc.EgitimGoruntuSayisi = goruntuler.Count - testListesi.Count;
            sonuc.TestGoruntuSayisi = testListesi.Count;

            var motor = ml.Model.CreatePredictionEngine<GoruntuGirdisi, GoruntuTahmini>(model);
            foreach (GoruntuGirdisi test in testListesi)
            {
                GoruntuTahmini tahmin = motor.Predict(new GoruntuGirdisi { ImagePath = test.ImagePath });
                if (tahmin.TahminEtiketi == test.Label)
                    sonuc.DogruTahmin++;
            }

            sonuc.Sure = sayac.Elapsed;
            gunluk.Report($"Test doğruluğu: %{sonuc.Dogruluk * 100:0.0} ({sonuc.DogruTahmin}/{sonuc.TestGoruntuSayisi})");
            return sonuc;
        }
    }
}
