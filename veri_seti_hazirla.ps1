# Eğitim ve test veri setini hazırlar (depoya dahil değildir, ~220 MB indirir).
# Kaynak: TensorFlow "flower_photos" veri seti (CC-BY 2.0, https://www.tensorflow.org/datasets/catalog/tf_flowers)
# Kullanım: PowerShell'de proje klasöründe  ->  powershell -ExecutionPolicy Bypass -File veri_seti_hazirla.ps1
$ErrorActionPreference = 'Stop'
$kok = Split-Path -Parent $MyInvocation.MyCommand.Path
$hedef = Join-Path $kok 'VeriSeti'
$arsiv = Join-Path $hedef 'flower_photos.tgz'
$egitimSayisi = 100   # her kategori için eğitim görüntüsü
$testSayisi = 8       # her kategori için modelin hiç görmediği deneme görüntüsü

# Kaynak klasör adı -> uygulamada görünecek kategori adı
$kategoriler = [ordered]@{ 'daisy' = 'Papatya'; 'sunflowers' = 'Aycicegi'; 'roses' = 'Gul' }

New-Item -ItemType Directory -Force -Path $hedef | Out-Null
if (-not (Test-Path $arsiv)) {
  Write-Host 'Veri seti indiriliyor...'
  [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
  $ProgressPreference = 'SilentlyContinue'
  Invoke-WebRequest 'https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz' -OutFile $arsiv -UseBasicParsing
}
Write-Host 'Arşiv açılıyor...'
tar -xzf $arsiv -C $hedef

foreach ($k in $kategoriler.Keys) {
  $dosyalar = Get-ChildItem (Join-Path $hedef "flower_photos\$k") -Filter *.jpg | Sort-Object Name
  $egitim = Join-Path $hedef "Egitim\$($kategoriler[$k])"
  New-Item -ItemType Directory -Force -Path $egitim | Out-Null
  $dosyalar | Select-Object -First $egitimSayisi | Copy-Item -Destination $egitim
  $test = Join-Path $hedef 'Test'
  New-Item -ItemType Directory -Force -Path $test | Out-Null
  $i = 1
  foreach ($d in ($dosyalar | Select-Object -Skip $egitimSayisi -First $testSayisi)) {
    Copy-Item $d.FullName (Join-Path $test ("{0}_{1:00}.jpg" -f $kategoriler[$k].ToLower(), $i)); $i++
  }
}
Copy-Item (Join-Path $hedef 'flower_photos\LICENSE.txt') (Join-Path $hedef 'LICENSE_flower_photos.txt') -Force
Remove-Item (Join-Path $hedef 'flower_photos') -Recurse -Force
Write-Host "Hazır: $hedef\Egitim ve $hedef\Test"
