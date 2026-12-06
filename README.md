# YMH219-ImageClassifier — ML.NET ile Görüntü Sınıflandırma

Bir çiçek fotoğrafının hangi türe ait olduğunu tahmin eden **Windows Forms** uygulaması.
Model **ML.NET ile kodla** eğitilir: önceden eğitilmiş **MobileNetV2** ağı üzerinde transfer learning yapılır
(`ImageClassificationTrainer`). Eğitilen model (`model.zip`) uygulamadan yüklenir ve seçilen görüntü için
tahmin edilen kategori ile güven skoru gösterilir.

> Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

## Kullanılan teknolojiler / NuGet paketleri

| Paket | Sürüm | Kullanım |
|---|---|---|
| **Microsoft.ML** | 4.0.2 | ML.NET çekirdeği: `MLContext`, veri işlem hattı, model kaydetme/yükleme, `PredictionEngine` |
| **Microsoft.ML.ImageAnalytics** | 4.0.2 | `LoadRawImageBytes`: görüntü dosyasını modele byte dizisi olarak verme |
| **Microsoft.ML.Vision** | 4.0.2 | `ImageClassificationTrainer`: MobileNetV2 ile transfer learning |
| **SciSharp.TensorFlow.Redist** | 2.3.1 | Eğiticinin kullandığı TensorFlow CPU kütüphanesi |

C# / .NET 10 (`net10.0-windows`, x64), Windows Forms.

## Veri seti ve eğitim ortamı

| Bilgi | Değer |
|---|---|
| Veri seti | TensorFlow **flower_photos** (CC-BY 2.0) — <https://www.tensorflow.org/datasets/catalog/tf_flowers> |
| Kategori sayısı | **3**: Papatya (daisy), Ayçiçeği (sunflowers), Gül (roses) |
| Görüntü sayısı | Kategori başına 100, toplam 300 → rastgele bölme ile 232 eğitim + 68 test; ayrıca modelin hiç görmediği 24 deneme görüntüsü (`VeriSeti\Test`) |
| Model | MobileNetV2 tabanlı transfer learning, 40 epoch, öğrenme oranı 0.01, batch 10 |
| Eğitim ortamı | **CPU** (GPU kullanılmadı), Windows 11, x64 |
| Eğitim süresi / doğruluk | ~25 saniye (CPU) / test doğruluğu **%94,1** (68 test görüntüsünün 64'ü doğru) |
| Hiç görülmemiş deneme görüntüleri | `VeriSeti\Test` içindeki 24 görüntünün **24'ü** doğru tahmin edildi (toplu tahmin ekran görüntüsü) |

Veri seti büyük olduğu için depoya eklenmemiştir; `veri_seti_hazirla.ps1` betiği indirip
`VeriSeti\Egitim\<Kategori>\*.jpg` ve `VeriSeti\Test\*.jpg` yapısını oluşturur.
Eğitilmiş model `ImageClassifier\Model\model.zip` olarak depoda bulunur; uygulama yeniden eğitim yapmadan doğrudan tahmin yapabilir.

## Kurulum ve çalıştırma

1. `git clone https://github.com/Ahmetenesaltun/YMH219-ImageClassifier.git`
2. `ImageClassifier.sln` dosyasını **Visual Studio 2022 (17.12+) / 2026** ile açın (.NET 10 SDK). NuGet paketleri otomatik yüklenir (TensorFlow kütüphanesi nedeniyle ilk geri yükleme birkaç dakika sürebilir).
3. **F5** ile çalıştırın. Depodaki hazır model otomatik yüklenir.
4. **Tahmin** sekmesinde **Görüntü Seç...** ile bir çiçek fotoğrafı seçin.

**Modeli yeniden eğitmek için (isteğe bağlı):**
1. Proje klasöründe PowerShell açıp `powershell -ExecutionPolicy Bypass -File veri_seti_hazirla.ps1` çalıştırın (~220 MB indirir).
2. Uygulamada **Model Eğitimi** sekmesinde veri klasörü otomatik dolar; **Modeli Eğit**'e basın. İlk eğitimde MobileNetV2 temel modeli internetten indirilir.

## Uygulamanın temel özellikleri

- En az iki (bu projede **üç**) kategori içeren etiketli veri setiyle **kodla model eğitimi**; eğitim günlüğü ve test doğruluğu arayüzde gösterilir
- **Görüntü seçme** ve seçilen görüntünün **PictureBox**'ta gösterilmesi; görüntü dosyası resim alanına **sürükleyip bırakılarak** da tahmin edilebilir
- **Tahmin edilen etiket** ve **güven skoru (olasılık)**; güven %60'ın altındaysa "düşük güven" uyarısı
- **Hata yönetimi:** model dosyası yok/bozuk, görüntü dosyası yok, desteklenmeyen veya bozuk görüntü, veri klasörü yok veya tek kategori içeriyor → uygulama kapanmadan anlaşılır mesaj
- Uzun işlemler (`Tahminle`, `Egit`) `Task.Run` ile arka planda çalışır; arayüz donmaz, durum çubuğunda ilerleme gösterilir
- **İsteğe bağlı geliştirmeler (hepsi yapıldı):**
  - Üç kategori
  - **Tüm sınıfların güven skorlarının** listelenmesi
  - Bir **klasördeki tüm görüntüleri toplu tahmin** etme (listeden seçince görüntü ve skorları gösterilir)
  - Tahmin sonuçlarını **.csv dosyasına kaydetme** (tüm sınıf olasılıklarıyla)

### Sınıf tasarımı

| Sınıf | Görevi |
|---|---|
| `Siniflandirma/GoruntuGirdisi` | Modele verilen satır: `ImagePath`, `Label` |
| `Siniflandirma/GoruntuTahmini` | ML.NET çıktısı: `PredictedLabel`, `Score[]` |
| `Siniflandirma/TahminSonucu` | Arayüz için yorumlanmış sonuç: etiket, güven, tüm sınıfların olasılıkları |
| `Siniflandirma/VeriSetiOkuyucu` | `Kategori\resim.jpg` klasör yapısından etiketli veri okur, yapıyı doğrular |
| `Siniflandirma/ModelEgitici` | ML.NET işlem hattı: `MapValueToKey` → `LoadRawImageBytes` → `ImageClassification` → `MapKeyToValue`; eğitir, test doğruluğunu ölçer, `model.zip` kaydeder |
| `Siniflandirma/EgitimSonucu` | Eğitim özeti: kategoriler, görüntü sayıları, doğruluk, süre |
| `Siniflandirma/GoruntuSiniflandirici` | `model.zip`'i yükler, `PredictionEngine` ile tahmin yapar, skorları sınıf adlarıyla eşleştirir |
| `AnaForm` | Arayüz; ML.NET ile ilgili tüm işleri yukarıdaki sınıflara devreder |

## Ekran görüntüleri

**Tek görüntü tahmini** (etiket, güven skoru ve tüm sınıfların olasılıkları):

![Tek görüntü tahmini](docs/screenshots/1-tek-goruntu-tahmini.png)

**Klasördeki tüm görüntülerin toplu tahmini:**

![Toplu tahmin](docs/screenshots/2-toplu-tahmin.png)

**Model eğitimi** (eğitim günlüğü ve test doğruluğu):

![Model eğitimi](docs/screenshots/3-model-egitimi.png)

## Bilinen sınırlamalar / geliştirme notları

- Model yalnızca üç çiçek türünü tanır; başka bir nesnenin fotoğrafı da bu üç sınıftan birine atanır (güven skoru genelde düşük çıkar).
- Veri seti küçüktür (kategori başına 100 görüntü); doğruluk daha fazla görüntüyle artırılabilir.
- TensorFlow yerel kütüphanesi nedeniyle uygulama yalnızca **64 bit Windows**'ta çalışır.
- Eğitim CPU'da birkaç dakika sürer; ilk eğitimde temel model için internet bağlantısı gerekir.
- Toplu tahminde görüntüler sırayla işlenir (`PredictionEngine` iş parçacığı güvenli değildir).

## Öğrenci

**Ahmet Enes Altun** — Öğrenci No: **250542020**
