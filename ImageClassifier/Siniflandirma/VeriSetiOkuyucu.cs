namespace ImageClassifier.Siniflandirma
{
    /// <summary>
    /// Etiketli veri setini klasör yapısından okur:
    /// VeriKlasoru\Papatya\*.jpg, VeriKlasoru\Gul\*.jpg ... (alt klasör adı = etiket)
    /// </summary>
    public static class VeriSetiOkuyucu
    {
        public static readonly string[] Uzantilar = { ".jpg", ".jpeg", ".png", ".bmp" };

        public static bool GoruntuDosyasiMi(string yol)
        {
            return Uzantilar.Contains(Path.GetExtension(yol).ToLowerInvariant());
        }

        /// <summary>Klasördeki etiketli görüntüleri döndürür. Yapı uygun değilse anlaşılır hata fırlatır.</summary>
        public static List<GoruntuGirdisi> Oku(string veriKlasoru)
        {
            if (!Directory.Exists(veriKlasoru))
                throw new DirectoryNotFoundException($"Veri klasörü bulunamadı:\n{veriKlasoru}");

            List<GoruntuGirdisi> liste = new List<GoruntuGirdisi>();
            foreach (string sinifKlasoru in Directory.GetDirectories(veriKlasoru))
            {
                string etiket = Path.GetFileName(sinifKlasoru);
                foreach (string dosya in Directory.GetFiles(sinifKlasoru).Where(GoruntuDosyasiMi))
                    liste.Add(new GoruntuGirdisi { ImagePath = dosya, Label = etiket });
            }

            int sinifSayisi = liste.Select(g => g.Label).Distinct().Count();
            if (sinifSayisi < 2)
                throw new InvalidOperationException(
                    "Eğitim için en az iki kategori (alt klasör) ve her birinde görüntü bulunmalıdır.\n" +
                    "Beklenen yapı: VeriKlasoru\\KategoriAdi\\resim.jpg");

            return liste;
        }
    }
}
