namespace ImageClassifier.Siniflandirma
{
    /// <summary>
    /// Modele verilen tek bir satır: görüntünün dosya yolu ve (eğitimde) etiketi.
    /// Tahmin sırasında Label boş bırakılır.
    /// </summary>
    public class GoruntuGirdisi
    {
        public string ImagePath { get; set; } = "";
        public string Label { get; set; } = "";
    }
}
