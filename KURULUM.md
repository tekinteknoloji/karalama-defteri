# Karalama Defteri kurulum kılavuzu

## Windows 10 ve 11 (64 bit)

1. [Windows 2.7.1](https://github.com/tekinteknoloji/karalama-defteri/releases/tag/v2.7.1) sayfasında **Assets** bölümünden EXE dosyasını indirin.
2. Yazma izniniz olan bir klasöre taşıyıp çalıştırın. Ayrı bir .NET kurulumu gerekmez. İlk açılışta uygulama EXE’nin yanında `Veri` klasörünü oluşturur.
3. Bir deneme notu yazın. Sistem tepsisinden **Çıkış**’ı seçip uygulamayı yeniden açın. Notun göründüğünü kontrol edin.

**Güncelleme ve taşıma** — Önce tepsiden çıkın ve klasörün tamamını yedekleyin. Elle güncellemede yalnızca EXE’yi değiştirin. Başka bilgisayara taşırken EXE ve Veri klasörünü birlikte kopyalayın. Şifreleme açıksa ana parolanızı hazır bulundurun.

**Google Drive** — Windows 2.7.1 GitHub paketi yerel Google istemci yapılandırmasını içermez. Kendi masaüstü OAuth dosyanızı `Veri/google-oauth.json` konumunda tutun. Bu dosyayı paylaşmayın. [Senkron ayarlarını açın](README.md#senkron).

## Android

- **Google Play kapalı testi** — Test davetini aldığınız Google hesabıyla katılım bağlantısını açın. Katıldıktan sonra [Play Store](https://play.google.com/store/apps/details?id=com.tekinteknoloji.karalamadefteri) üzerinden **Yükle** veya **Güncelle**’yi seçin. Android 7 ve üzerini hedefleyen 0.8.0 (76) Alpha incelemesine gönderildi. Dağıtım açılana kadar önceki sürümü görebilirsiniz.
- **GitHub APK** — [Android 0.8.0](https://github.com/tekinteknoloji/karalama-defteri/releases/tag/android-v0.8.0) sayfasında **Assets** bölümünden APK’yı indirin ve açın. Kurulum izni istenirse yalnızca dosyayı açtığınız uygulamaya verin. Kurulumdan sonra izni kapatabilirsiniz. Android 7 veya üzeri gerekir. Mevcut GitHub kurulumunda **Ayarlar → Güncellemeler → Şimdi kontrol et → Kur** yolunu izleyin.

Mevcut kurulumu aynı kanaldan güncelleyin. İmza uyuşmazlığı veya eski sürüm uyarısında uygulamayı kaldırmayın. Yerel notları ve doğrulayıcı hesaplarını kaybedebilirsiniz. Önce yedeklerinizi ve diğer cihazdaki kayıtları kontrol edin.

[Kullanım kılavuzuna geçin](KULLANIM.md)
