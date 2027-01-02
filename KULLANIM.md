# Karalama Defteri kullanım kılavuzu

[Kurulum](KURULUM.md) · [Ayrıntılı başvuru](README.md) · [Sürüm geçmişi](CHANGELOG.md)

## İlk not ve gruplar

Windows’ta sol menüden bir grup seçip **Ctrl+N** tuşlarına basın. Android’de sol üstten **Gruplar** menüsünü açın, grubu seçip **+** düğmesine dokunun. İlk satıra kısa bir başlık yazın. Not otomatik kaydedilir. Aramada örneğin `@güven vpn` yazarak sonuçları gruba göre daraltın.

Android 0.8.0’da açık dallar ve seçili grubun yolu vurgulanır. **−** düğmesi diğer dalları kapatır.

## Şifre üretici

Windows 2.7.1’de sol menüden **Şifre üretici**’yi açın. Android 0.8.0’da **Gruplar** menüsünün en altına, **Doğrulayıcı**’nın altına gidin.

1. Uzunluğu 8–64 karakter arasında ayarlayın. Hizmetin kabul ettiği karakter türlerini seçin.
2. Telefonda başka bir seçenek için **Yeniden üret**’e, ardından **Kopyala**’ya dokunun.
3. Şifreyi kullanacağınız alana yapıştırın ve parola yöneticinize kaydedin. Android’de uygulama panoya erişebilirse 30 saniye sonra yalnızca ürettiği kopyayı temizler.

## Android 0.8.0 ile doğrulayıcı hesaplarını taşıma

**Ayarlar → Güvenlik → Şifrelemeyi aç** yoluyla ana parola belirleyin. **Ayarlar → Özellikler** altında Doğrulayıcı’yı etkinleştirin. Aktarım QR kodları hesap anahtarlarını içerir. Görüntülerini kimseyle paylaşmayın.

### Google Authenticator’dan alma

1. Kaynak cihazda **Hesapları aktar → Hesapları dışa aktar** yolunu izleyin ve hesapları seçin.
2. Karalama Defteri’nde **Doğrulayıcı → Hesap aktarımı → İçe aktar → Kamerayla tara** seçeneğini açın. Birden fazla QR varsa tüm bölümleri sırayla okutun. Güvenli bir yerel görüntü varsa **QR görseli seç** seçeneğini kullanabilirsiniz.
3. Önizlemede hesapları kontrol edin. **Tümünü seç** veya tek tek seçim yapıp **Seçilenleri içe aktar** düğmesine dokunun. Yinelenen hesaplar atlanır.

### Google Authenticator’a veya başka bir uygulamaya gönderme

1. **Doğrulayıcı → Dışa aktar** bölümünde tüm gruplardan istediğiniz hesapları seçin.
2. Google için **Google Authenticator · toplu** seçin. Bir seferde en fazla 300 hesap seçebilirsiniz. Diğer uyumlu uygulamalar veya 60 saniyelik hesaplar için **Standart QR · hesap başına** seçin.
3. Ana parolanızı girip **QR kodlarını göster**’e dokunun. Hedefte içe aktarma ekranını açın. **Sonraki QR** ile ilerleyin. Her QR 60 saniye sonra gizlenir.
4. Kaynak kayıtları silmeden önce hedefte oturum açmayı deneyin. Sayaçlı HOTP hesaplarını aktarım sonrasında tek cihazda kullanın.

## Drive eşitlemesini sınama

[Drive bağlantısını kurun](README.md#senkron). Windows’ta özel bilgi içermeyen bir deneme notu oluşturup eşitleyin. Telefonda aynı notu açıp bir satır ekleyin ve tekrar eşitleyin. Windows’ta yeni satırın geldiğini kontrol edin. Eksik kayıt varsa iki cihazdaki verileri koruyun ve bağlı Google hesaplarını karşılaştırın.
