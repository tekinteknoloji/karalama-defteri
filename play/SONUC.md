# Google Play hazırlık sonucu

20.11.2026

## Yüklenecek dosya

`D:\Chatgpt\CW\play\artifacts\0.6.3\KaralamaDefteri-0.6.3-Signed.aab`

Paket com.tekinteknoloji.karalamadefteri, sürüm 0.6.3, sürüm kodu 72, hedef Android API 36.

## Geçen kontroller

- Mevcut yayın anahtarıyla imza ve jarsigner doğrulaması.
- bundletool ile AAB yapısal doğrulaması.
- APK kurma izninin kaldırılması.
- 24 adet 64 bit yerel kütüphanenin 16 KB ELF LOAD hizalaması.
- 84 otomatik test.
- Normal .NET 8 Android APK Debug derlemesi.
- 512×512 ikon ve 1024×500 tanıtım görselinin görsel kontrolü.

İlk .NET 8/API 34 denemesi bu gereksinimleri karşılamadı. Son paket proje içindeki .NET 10.0.404 ile üretildi. İlk test çalıştırması sandbox testhost bağlantısında zaman aşımına uğradı. Normal yerel süreç bağlantısıyla tekrar çalıştırılan 84 test geçti.

## Sonraki adımlar

Play Console’daki Yükle düğmesiyle AAB’yi seçin. tr-TR sürüm notları magaza/tr-TR/surum-notlari.txt içindedir. Mağaza açıklamaları aynı klasörde, ikon ve tanıtım görseli magaza altında.

Play Console kabulü, Google Play’den fiziksel cihaza kurulum, gerçek telefon ekran görüntüleri, Play imzalama sertifikasıyla Google OAuth yapılandırması ve Drive testi bekliyor. 16 KB cihazdaki çalışma testi de ayrıca yapılmalıdır. Yerel ELF kontrolü cihazda çalışma kabulünü tamamlamaz.

Gizlilik taslağındaki destek adresi ve Play Console beyanları geliştirici tarafından tamamlanmalıdır. Ayrıntılı liste YAYIN-KONTROL.md dosyasındadır.
