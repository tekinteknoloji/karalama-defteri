# Google Play yayın dosyaları

Google Play’e ait paketler, derleme günlükleri, mağaza metinleri ve yayın kontrol kayıtları bu klasörde tutulur.

## Durum

0.6.3 (72) kapalı Alpha kanalında yayımlandı. Android 0.8.0 (76) Play paketi API 36 hedefler. Bu sürüm R8 karartma, 16 KB RELRO kontrolü ve Android 15+ sistem çubuğu düzenini içerir.

## Dosyalar

- `Publish-Play.ps1` mevcut yayın anahtarını kullanarak imzalı AAB üretir.
- `Verify-Play.ps1` imza, API, manifest izinleri ve yerel kütüphane kontrollerini çalıştırır.
- `artifacts/0.8.0/` derlenmiş paketleri ve SHA256SUMS dosyasını içerir.
- `logs/` derleme günlüklerini içerir.
- `magaza/tr-TR/` mağazaya kopyalanacak Türkçe metinleri içerir.
- `YAYIN-KONTROL.md` yükleme öncesi koşulları ve bekleyen işleri içerir.
- `AndroidManifest.xml` ve `AndroidUpdatePage.cs` Play kanalının izinlerini ve mağaza üzerinden güncelleme ekranını tanımlar.

## Yeniden derleme

Proje kökünden PowerShell ile çalıştırın.

```powershell
./play/Publish-Play.ps1 -Version 0.8.0 -VersionCode 76
```

Yeni bir paket Play’e yüklendikten sonra her güncellemede VersionCode artırılmalıdır. Betik mevcut imzalama anahtarını proje kökündeki secrets klasöründen okur. İmzalama anahtarı ve parolası yayın klasörüne kopyalanmaz.

Bu makinede .NET 10.0.404 ve MAUI Android iş yükü `play/tools/dotnet` altında kuruldu. R8 karartması için .NET for Android 36.1.118 veya üzeri gerekir. Bu sürüm için kurulum komutu `dotnet workload install android --version 10.0.402`. Ortak yerel Android SDK’da API 36 ve build-tools 36.0.0, ayrıca Python 3 gereklidir.

`Prepare-SqlCipher.ps1` Zetetic’in SQLCipher 4.12.0 paketini Maven Central’dan alır, SHA-256 özetini doğrular ve iki 64 bit kitaplığı Play derlemesine hazırlar. SQLitePCLRaw mevcut C API bağlantısını kullanmaya devam eder.

Play sürümünde Güncellemeler sayfası Google Play’i açar. GitHub APK indirme ve APK kurma izni bu kanalda kullanılmaz. Play otomatik koruma için minimum Android sürümü API 24 (Android 7.0) olarak ayarlanmıştır.

Tekin Teknoloji — https://tekinteknoloji.com
