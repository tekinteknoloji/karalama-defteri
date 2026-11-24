# Google Play yükleme öncesi kontrol

Hazırlık tarihi 20.11.2026.

## Uygulama kimliği

- Uygulama adı Karalama Defteri
- Paket adı com.tekinteknoloji.karalamadefteri
- Aday sürüm 0.6.3, versionCode 72
- Dil Türkçe
- Tür Uygulama
- Kategori için öneri Verimlilik
- Dağıtım Ücretsiz

## Teknik yayın koşulları

- [x] Play kanalı .NET 10 ile API 36 hedefliyor.
- [x] Play otomatik koruma koşulu için minimum API 24 (Android 7.0) olarak ayarlandı.
- [x] 24 adet 64 bit yerel kütüphanenin tamamı 16 KB ELF LOAD hizalaması kontrolünden geçti. 16 KB cihazdaki çalışma testi ayrıca bekliyor.
- [x] AAB imzası ve bundletool yapısal kontrolü geçti. APK kurma izni manifestte yok.
- [ ] Son AAB’yi Google Play dahili teste yükle ve Play’in paket kontrollerini geçir.
- [ ] Play’den indirilen uygulamada kurulum, açılış, not kaydı, resim ve şifreli veriyi test et.
- [ ] Play Console uygulama imzalama sertifikasının SHA-1 değerini al.
- [ ] Aynı Google Cloud projesinde paket adı ve Play imzalama SHA-1 değeri için Android OAuth istemcisi ekle.
- [ ] Play’den kurulan sürümde canlı Google Drive girişi ve eşitlemesini doğrula.
- [ ] G-069 Google Authenticator gerçek içe aktarma kabulünü tamamla.

Google Play uygulama imzalama anahtarı ile yerel APK imzası farklı seçilirse, mevcut GitHub APK’sından Play kurulumuna yerinde geçişin imza uyumluluğu ayrıca değerlendirilmelidir.

## Mağaza sayfası

- [x] Türkçe ad, kısa açıklama ve tam açıklama taslağı hazır.
- [x] Sürüm notları hazır.
- [x] 512 × 512 mağaza ikonu magaza/ikon-512.png altında mevcut marka kaynağından üretildi.
- [x] 1024 × 500 tanıtım görseli magaza/tanitim-1024x500.png altında hazırlandı ve görsel olarak kontrol edildi.
- [x] Gerçek 0.6.3 uygulamasının Android emülatöründe sentetik notlarla 1080×1920 ana ekran, editör ve grup ekranları magaza/telefon altında hazırlandı.
- [ ] Destek e-posta adresini geliştirici tarafından doğrulat ve mağazaya gir.
- [ ] Gizlilik politikasını Android saklama, kamera, biyometri ve Play güncelleme davranışıyla güncelle ve web’de yayımla.

## Play Console beyanları

- Reklam mevcut kodda yoktur.
- Kamera QR tarama ve nota fotoğraf ekleme içindir.
- Biyometri cihazın Android doğrulamasıyla yürütülür.
- Veri güvenliği formu yerel saklama, isteğe bağlı Drive aktarımı ve Google servislerinin davranışı birlikte incelenerek doldurulmalıdır.
- Uygulama erişimi bölümünde inceleme ekibine şifreleme ve isteğe bağlı Google bağlantısı olmadan temel not kullanımını anlat.
- İçerik derecelendirmesi ve hedef kitle anketlerini gerçek özelliklere göre doldur.
- Kişisel geliştirici hesabına uygulanıyorsa en az 12 kişiyle kesintisiz 14 günlük kapalı testi tamamla ve üretim erişimine başvur.

## Kaynaklar

- [Hedef API koşulu](https://developer.android.com/google/play/requirements/target-sdk)
- [16 KB sayfa boyutu](https://developer.android.com/guide/practices/page-sizes)
- [APK kurma izni ve güncelleme politikası](https://support.google.com/googleplay/android-developer/answer/12085295)
- [Kişisel hesap test koşulları](https://support.google.com/googleplay/android-developer/answer/14151465)

Paketin üretilmesi ve imza doğrulaması Play kabulüyle birlikte değerlendirilmelidir. Aday paketin API ve yerel kütüphane sonuçları artifacts klasöründeki raporda tutulur.
