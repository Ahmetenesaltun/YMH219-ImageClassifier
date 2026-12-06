using System.Text;
using ImageClassifier.Siniflandirma;

namespace ImageClassifier
{
    public partial class AnaForm : Form
    {
        private GoruntuSiniflandirici? siniflandirici;
        private readonly List<TahminSonucu> topluSonuclar = new List<TahminSonucu>();
        private bool islemSuruyor;

        private static string ModelYolu => Path.Combine(AppContext.BaseDirectory, "Model", "model.zip");

        public AnaForm()
        {
            InitializeComponent();

            lvSkorlar.Columns.Add("Kategori", 220);
            lvSkorlar.Columns.Add("Olasılık", 120);
            lvToplu.Columns.Add("Dosya", 230);
            lvToplu.Columns.Add("Tahmin", 120);
            lvToplu.Columns.Add("Güven", 90);

            // Görüntü dosyasını sürükleyip resim alanına bırakarak da tahmin yapılabilir
            picGoruntu.AllowDrop = true;
            picGoruntu.DragEnter += picGoruntu_DragEnter;
            picGoruntu.DragDrop += picGoruntu_DragDrop;
        }

        // ================= Açılış / kapanış =================

        private void AnaForm_Load(object sender, EventArgs e)
        {
            txtVeriKlasoru.Text = VarsayilanVeriKlasoru() ?? "";
            ModeliYukle(sessiz: true);
        }

        private void AnaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (islemSuruyor)
            {
                MessageBox.Show("Devam eden işlem bitmeden uygulama kapatılamaz.", "Bekleyin",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Cancel = true;
                return;
            }
            siniflandirici?.Dispose();
            picGoruntu.Image?.Dispose();
        }

        /// <summary>Model dosyasını yükler; bulunamaz veya bozuksa kullanıcıyı bilgilendirir.</summary>
        private bool ModeliYukle(bool sessiz)
        {
            try
            {
                siniflandirici?.Dispose();
                siniflandirici = new GoruntuSiniflandirici(ModelYolu);
                lblModel.Text = $"Model: {siniflandirici.Siniflar.Count} kategori ({string.Join(", ", siniflandirici.Siniflar)})";
                DurumYaz("Model yüklendi. Bir görüntü seçin.");
                return true;
            }
            catch (Exception ex) when (ex is FileNotFoundException || ex is InvalidDataException)
            {
                siniflandirici = null;
                lblModel.Text = "Model: yüklenmedi";
                DurumYaz(ex.Message);
                if (!sessiz)
                    MessageBox.Show(ex.Message, "Model Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    tabAna.SelectedTab = tabEgitim;   // model yoksa doğrudan eğitim sekmesini göster
                return false;
            }
        }

        // ================= Tek görüntü tahmini =================

        private async void btnGorselSec_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Sınıflandırılacak görüntüyü seçin",
                Filter = "Görüntü dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar (*.*)|*.*"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            await TekGoruntuTahminEtAsync(dialog.FileName);
        }

        // ================= Sürükle-bırak =================

        private void picGoruntu_DragEnter(object? sender, DragEventArgs e)
        {
            e.Effect = !islemSuruyor && BirakilanGoruntu(e) != null ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private async void picGoruntu_DragDrop(object? sender, DragEventArgs e)
        {
            string? yol = BirakilanGoruntu(e);
            if (yol != null)
                await TekGoruntuTahminEtAsync(yol);
        }

        /// <summary>Bırakılan tek bir görüntü dosyası varsa yolunu döndürür; aksi hâlde null.</summary>
        private static string? BirakilanGoruntu(DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] dosyalar &&
                dosyalar.Length == 1 && VeriSetiOkuyucu.GoruntuDosyasiMi(dosyalar[0]))
                return dosyalar[0];
            return null;
        }

        private async Task TekGoruntuTahminEtAsync(string yol)
        {
            if (!ModelHazirMi())
                return;

            if (!GoruntuyuGoster(yol))
                return;

            IslemBasladi($"Tahmin ediliyor: {Path.GetFileName(yol)}");
            try
            {
                GoruntuSiniflandirici model = siniflandirici!;
                TahminSonucu sonuc = await Task.Run(() => model.Tahminle(yol));
                SonucuGoster(sonuc);
                DurumYaz($"{Path.GetFileName(yol)} → {sonuc.Etiket} (%{sonuc.Guven * 100:0.0})");
            }
            catch (Exception ex) when (ex is FileNotFoundException || ex is InvalidDataException)
            {
                SonucuTemizle();
                MessageBox.Show(ex.Message, "Tahmin Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Tahmin yapılamadı.");
            }
            finally
            {
                IslemBitti();
            }
        }

        /// <summary>Görüntüyü PictureBox'ta gösterir. Dosya yoksa veya geçersizse false döner.</summary>
        private bool GoruntuyuGoster(string yol)
        {
            try
            {
                // Dosyayı kilitlememek için önce belleğe kopyalıyoruz
                Bitmap yeni;
                using (FileStream akis = File.OpenRead(yol))
                using (Image okunan = Image.FromStream(akis))
                    yeni = new Bitmap(okunan);

                Image? eski = picGoruntu.Image;
                picGoruntu.Image = yeni;
                eski?.Dispose();
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya açılamadı:\n" + ex.Message, "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException)
            {
                MessageBox.Show("Seçilen dosya geçerli bir görüntü değil.", "Geçersiz Dosya",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        private void SonucuGoster(TahminSonucu sonuc)
        {
            lblEtiket.Text = sonuc.Etiket;
            lblEtiket.ForeColor = sonuc.Guven >= 0.6f ? Color.ForestGreen : Color.DarkOrange;
            lblGuven.Text = $"Güven skoru: %{sonuc.Guven * 100:0.0}" + (sonuc.Guven < 0.6f ? "  (düşük güven)" : "");
            prgGuven.Value = (int)Math.Round(Math.Clamp(sonuc.Guven, 0f, 1f) * 100);

            lvSkorlar.BeginUpdate();
            lvSkorlar.Items.Clear();
            foreach (var (sinif, olasilik) in sonuc.TumSkorlar)
            {
                ListViewItem satir = new ListViewItem(sinif);
                satir.SubItems.Add($"%{olasilik * 100:0.00}");
                if (sinif == sonuc.Etiket)
                    satir.Font = new Font(lvSkorlar.Font, FontStyle.Bold);
                lvSkorlar.Items.Add(satir);
            }
            lvSkorlar.EndUpdate();
        }

        private void SonucuTemizle()
        {
            lblEtiket.Text = "—";
            lblEtiket.ForeColor = Color.DimGray;
            lblGuven.Text = "Güven skoru: -";
            prgGuven.Value = 0;
            lvSkorlar.Items.Clear();
        }

        // ================= Toplu tahmin =================

        private async void btnKlasorTahmin_Click(object sender, EventArgs e)
        {
            if (!ModelHazirMi())
                return;

            using FolderBrowserDialog dialog = new FolderBrowserDialog { Description = "Tahmin edilecek görüntülerin bulunduğu klasör" };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            List<string> dosyalar = Directory.GetFiles(dialog.SelectedPath)
                .Where(VeriSetiOkuyucu.GoruntuDosyasiMi)
                .OrderBy(d => d)
                .ToList();

            if (dosyalar.Count == 0)
            {
                MessageBox.Show("Seçilen klasörde görüntü dosyası bulunamadı.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            topluSonuclar.Clear();
            lvToplu.Items.Clear();
            IslemBasladi($"{dosyalar.Count} görüntü tahmin ediliyor...");

            GoruntuSiniflandirici model = siniflandirici!;
            int hatali = 0;
            foreach (string dosya in dosyalar)
            {
                try
                {
                    TahminSonucu sonuc = await Task.Run(() => model.Tahminle(dosya));
                    topluSonuclar.Add(sonuc);

                    ListViewItem satir = new ListViewItem(Path.GetFileName(dosya)) { Tag = sonuc };
                    satir.SubItems.Add(sonuc.Etiket);
                    satir.SubItems.Add($"%{sonuc.Guven * 100:0.0}");
                    lvToplu.Items.Add(satir);
                }
                catch (Exception ex) when (ex is FileNotFoundException || ex is InvalidDataException)
                {
                    hatali++;   // bozuk dosya tüm işlemi durdurmasın
                }
                DurumYaz($"Toplu tahmin: {topluSonuclar.Count + hatali}/{dosyalar.Count}");
            }

            IslemBitti();
            btnKaydet.Enabled = topluSonuclar.Count > 0;

            string ozet = string.Join(", ", topluSonuclar.GroupBy(s => s.Etiket).OrderBy(g => g.Key).Select(g => $"{g.Key}: {g.Count()}"));
            grpToplu.Text = $"Toplu tahmin sonuçları ({topluSonuclar.Count} görüntü — {ozet})";
            DurumYaz($"Toplu tahmin bitti. {topluSonuclar.Count} başarılı" + (hatali > 0 ? $", {hatali} dosya okunamadı." : "."));

            if (lvToplu.Items.Count > 0)
                lvToplu.Items[0].Selected = true;
        }

        private void lvToplu_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lvToplu.SelectedItems.Count == 0 || lvToplu.SelectedItems[0].Tag is not TahminSonucu sonuc)
                return;

            if (GoruntuyuGoster(sonuc.DosyaYolu))
                SonucuGoster(sonuc);
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (topluSonuclar.Count == 0 || siniflandirici == null)
                return;

            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Tahmin sonuçlarını kaydet",
                Filter = "CSV dosyası (*.csv)|*.csv",
                FileName = $"tahmin-sonuclari-{DateTime.Now:yyyyMMdd-HHmm}.csv"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Dosya;Tahmin;Guven;" + string.Join(";", siniflandirici.Siniflar));
                foreach (TahminSonucu s in topluSonuclar)
                {
                    IEnumerable<string> olasiliklar = siniflandirici.Siniflar
                        .Select(sinif => s.TumSkorlar.First(x => x.Sinif == sinif).Olasilik.ToString("0.0000"));
                    sb.AppendLine($"{Path.GetFileName(s.DosyaYolu)};{s.Etiket};{s.Guven:0.0000};{string.Join(";", olasiliklar)}");
                }
                File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));
                DurumYaz("Sonuçlar kaydedildi: " + dialog.FileName);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= Model eğitimi =================

        private void btnKlasorSec_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog dialog = new FolderBrowserDialog
            {
                Description = "Eğitim veri klasörünü seçin (her kategori ayrı bir alt klasörde)",
                SelectedPath = txtVeriKlasoru.Text
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                txtVeriKlasoru.Text = dialog.SelectedPath;
        }

        private async void btnEgit_Click(object sender, EventArgs e)
        {
            string veriKlasoru = txtVeriKlasoru.Text.Trim();
            ModelEgitici egitici = new ModelEgitici { Epoch = (int)nudEpoch.Value };
            Progress<string> gunluk = new Progress<string>(GunlugeYaz);

            txtGunluk.Clear();
            lblEgitimSonuc.Text = "";
            prgEgitim.Visible = true;
            IslemBasladi("Model eğitiliyor... Bu işlem birkaç dakika sürebilir.");

            // Eğitim sırasında model dosyası üzerine yazılacağı için mevcut modeli bırak
            siniflandirici?.Dispose();
            siniflandirici = null;

            try
            {
                EgitimSonucu sonuc = await Task.Run(() => egitici.Egit(veriKlasoru, ModelYolu, gunluk));
                lblEgitimSonuc.Text = $"Test doğruluğu: %{sonuc.Dogruluk * 100:0.0}  ({sonuc.Sure:mm\\:ss})";
                lblEgitimSonuc.ForeColor = Color.ForestGreen;
                GunlugeYaz($"Bitti: {sonuc.Siniflar.Count} kategori, {sonuc.EgitimGoruntuSayisi} eğitim + {sonuc.TestGoruntuSayisi} test görüntüsü, süre {sonuc.Sure:mm\\:ss}");
            }
            catch (Exception ex) when (ex is DirectoryNotFoundException || ex is InvalidOperationException ||
                                       ex is IOException || ex is UnauthorizedAccessException)
            {
                lblEgitimSonuc.Text = "Eğitim başarısız";
                lblEgitimSonuc.ForeColor = Color.Firebrick;
                MessageBox.Show(ex.Message, "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // ML.NET / TensorFlow kaynaklı beklenmeyen hatalar
                lblEgitimSonuc.Text = "Eğitim başarısız";
                lblEgitimSonuc.ForeColor = Color.Firebrick;
                GunlugeYaz("HATA: " + ex);
                MessageBox.Show("Eğitim sırasında beklenmeyen bir hata oluştu:\n" + ex.Message, "Eğitim Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                prgEgitim.Visible = false;
                IslemBitti();
                ModeliYukle(sessiz: false);
            }
        }

        private void GunlugeYaz(string satir)
        {
            txtGunluk.AppendText($"[{DateTime.Now:HH:mm:ss}] {satir}{Environment.NewLine}");
        }

        // ================= Yardımcılar =================

        private bool ModelHazirMi()
        {
            if (siniflandirici != null)
                return true;
            return ModeliYukle(sessiz: false);
        }

        private void IslemBasladi(string mesaj)
        {
            islemSuruyor = true;
            Cursor = Cursors.AppStarting;
            btnGorselSec.Enabled = btnKlasorTahmin.Enabled = btnEgit.Enabled = btnKaydet.Enabled = false;
            DurumYaz(mesaj);
        }

        private void IslemBitti()
        {
            islemSuruyor = false;
            Cursor = Cursors.Default;
            btnGorselSec.Enabled = btnKlasorTahmin.Enabled = btnEgit.Enabled = true;
            btnKaydet.Enabled = topluSonuclar.Count > 0;
        }

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = $"{DateTime.Now:HH:mm:ss}  {mesaj}";
        }

        /// <summary>Uygulama klasöründen yukarı doğru "VeriSeti\Egitim" klasörünü arar.</summary>
        private static string? VarsayilanVeriKlasoru()
        {
            DirectoryInfo? klasor = new DirectoryInfo(AppContext.BaseDirectory);
            while (klasor != null)
            {
                string aday = Path.Combine(klasor.FullName, "VeriSeti", "Egitim");
                if (Directory.Exists(aday))
                    return aday;
                klasor = klasor.Parent;
            }
            return null;
        }
    }
}
