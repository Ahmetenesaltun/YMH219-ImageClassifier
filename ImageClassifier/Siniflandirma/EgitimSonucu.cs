namespace ImageClassifier.Siniflandirma
{
    /// <summary>Eğitim bittikten sonra kullanıcıya gösterilecek özet.</summary>
    public class EgitimSonucu
    {
        public List<string> Siniflar { get; } = new List<string>();
        public int EgitimGoruntuSayisi { get; set; }
        public int TestGoruntuSayisi { get; set; }
        public int DogruTahmin { get; set; }
        public TimeSpan Sure { get; set; }
        public string ModelYolu { get; set; } = "";

        public double Dogruluk => TestGoruntuSayisi == 0 ? 0 : (double)DogruTahmin / TestGoruntuSayisi;
    }
}
