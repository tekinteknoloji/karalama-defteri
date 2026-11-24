# Google Play yayın dosyaları

Google Play’e ait paketler, derleme günlükleri, mağaza metinleri ve yayın kontrol kayıtları bu klasörde tutulur.

## Durum

20.11.2026 tarihinde Android 0.6.3 (72) imzalı AAB hazırlandı. Play kanalı proje içindeki ayrı .NET 10 SDK ile Android API 36 hedefler. İmza, bundletool yapısal doğrulaması, APK kurma izninin kaldırılması ve 24 adet 64 bit yerel kütüphanenin 16 KB ELF hizalaması kontrolleri geçti. Play Console kabulü ve Play’den cihaz kurulumu bekliyor.

## Dosyalar

- `Publish-Play.ps1` mevcut yayın anahtarını kullanarak imzalı AAB üretir.
- `Verify-Play.ps1` imza, API, manifest izinleri ve yerel kütüphane kontrollerini çalıştırır.
- `artifacts/0.6.3/` derlenmiş paketleri ve SHA256SUMS dosyasını içerir.
- `logs/` derleme günlüklerini içerir.
- `magaza/tr-TR/` mağazaya kopyalanacak Türkçe metinleri içerir.
- `YAYIN-KONTROL.md` yükleme öncesi koşulları ve bekleyen işleri içerir.
- `AndroidManifest.xml` ve `AndroidUpdatePage.cs` Play kanalının izinlerini ve mağaza üzerinden güncelleme ekranını tanımlar.

## Yeniden derleme

Proje kökünden PowerShell ile çalıştırın.

```powershell
./play/Publish-Play.ps1 -Version 0.6.3 -VersionCode 72
```

Yeni bir paket Play’e yüklendikten sonra her güncellemede VersionCode artırılmalıdır. Betik mevcut imzalama anahtarını proje kökündeki secrets klasöründen okur. İmzalama anahtarı ve parolası yayın klasörüne kopyalanmaz.

Bu makinede .NET 10.0.404 ve MAUI Android iş yükü `play/tools/dotnet` altında kuruldu. Ortak yerel Android SDK’ya API 36 ve build-tools 36.0.0 eklendi. Betik için Python 3 de gereklidir. Yeni bir derleme makinesinde aynı araçlar ve yayın anahtarları kurulmalıdır.

Play sürümünde Güncellemeler sayfası Google Play’i açar. GitHub APK indirme ve APK kurma izni bu kanalda kullanılmaz. Play otomatik koruma için minimum Android sürümü API 24 (Android 7.0) olarak ayarlanmıştır.

Tekin Teknoloji — https://tekinteknoloji.com
