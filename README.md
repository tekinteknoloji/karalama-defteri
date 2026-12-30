# Karalama Defteri

**Windows ve Android için Türkçe not defteri.** Müşteri ve proje notlarını firmalara göre ayırın, notlara ekran görüntüsü ekleyin ve aradığınızı arama kutusundan bulun. Yazdıklarınız otomatik kaydedilir. Windows sürümü klasörüyle birlikte taşınabilir.

[Windows 2.5.1 EXE](https://github.com/tekinteknoloji/karalama-defteri/releases/tag/v2.5.1) · [Android 0.5.10 APK](https://github.com/tekinteknoloji/karalama-defteri/releases/tag/android-v0.5.10) · [Tüm sürümler](https://github.com/tekinteknoloji/karalama-defteri/releases)

Bu kılavuz yayımlanmış paketleri ve kaynak kodundaki Windows 2.6.0 ile Android 0.6.0 değişikliklerini kapsar. Adaya özel adımlar aşağıda sürüm numarasıyla belirtilmiştir.

## Kılavuz

- [Android kurulumu ve günlük kullanım](#android)
- [Windows kurulumu](#ilk-kullanım)
- [Notlar, gruplar ve arama](#notlar-gruplar-ve-arama)
- [Pano ve hatırlatmalar](#özellikler-pano-ve-hatırlatmalar)
- [Windows Hello](#windows-hello)
- [Senkron](#senkron)
- [Yedekleme, taşıma ve şifreleme](#yedekleme-taşıma-ve-şifreleme)
- [Doğrulayıcı ve Google Authenticator aktarımı](#doğrulayıcı-ve-google-authenticator-aktarımı)
- [Güncelleme ve sorun giderme](#güncelleme-ve-sorun-giderme)

## Android

1. Android sürümünün **Assets** bölümünden **KaralamaDefteri-Android.apk** dosyasını indirip açın. Android isterse APK’yı açan kaynağa kurulum izni verin. Yayın APK’sı Android 6 ve üzerini hedefler.
2. **Yeni not** ile yazmaya başlayın. **Gruplar** çekmecesinden firma seçebilir ve aramada `@grup` filtresini kullanabilirsiniz. Notlara dosya seçiciden, kameradan veya Android paylaşım menüsünden resim ekleyebilirsiniz.
3. **⋯ → Ayarlar → Özellikler** üzerinden Pano veya Doğrulayıcı’yı açın. Doğrulayıcı için önce **Güvenlik → Şifrelemeyi aç** ile ana parola belirleyin. Android 11 ve üzerinde cihaz ekran kilidiyle biyometrik kilidi de etkinleştirebilirsiniz. Şifreli veritabanı uygulama yeniden başlatıldığında ana parola ister.
4. **Ayarlar → Hızlı not widget’ı** ile ana ekrana bir kısayol ekleyebilir veya uygulama simgesine uzun basıp **Yeni not** seçebilirsiniz.
5. Yeni sürüm için **Ayarlar → Güncellemeler → Şimdi kontrol et** yolunu kullanın. APK’nın boyutu, SHA-256 özeti ve imza uyumu doğrulanır. **Kur** düğmesi Android’in kurulum onayını açar. Android isterse Karalama Defteri’ne bu kaynaktan kurulum izni verip **Kur**’a yeniden dokunun.

**Android 0.5.10:** Sol üstteki grup simgesi çekmeceyi açar. Sağ alttaki **+** ile seçili gruba not ekleyebilirsiniz. Üst çubukta arama, **Etiketler**, renk ve **Kart/Liste** seçenekleri bulunur. Katlanabilir cihazlarda dar ekranda filtreler ikinci satıra geçer. **Etiketler** düğmesinden bir etiket seçin, seçili etiketi **×** ile temizleyin.

- Kartı açıp düzenleyin. Uygulama değişiklikleri otomatik kaydeder. Editörde etiketleri düzenleyebilir, kontrol listesi öğelerini işaretleyebilir ve metin bulup değiştirebilirsiniz.
- Karta uzun basarak **Gruba taşı** ve **Sil** gibi işlemlere erişin. Bir gruba uzun basarak alt grup oluşturun. Grup okları alt dalları açar ve kapatır.
- **Resim ekle** ile galeriden seçin veya kameradan çekin. Eklenen görselleri notun **Resimler** bölümünden açın.
- **Ayarlar → Güvenlik → Ana parolayı değiştir** bölümünde mevcut parolayı ve yeni parolayı iki kez girin. Biyometri etkinse Android doğrulama isteyebilir. Açık oturumda uygulamadan kısa süre ayrılıp dönmek tekrar parmak izi istemez.
- **Çöp kutusunu boşalt** bütün çöp kutusunu ekleriyle birlikte kalıcı olarak temizler. Tek bir notu kurtarmak için önce kart menüsündeki geri yükleme seçeneğini kullanın.

Android ve Windows güncellemeleri ayrı sürüm etiketleri kullanır. Android yayın APK’sı, önceki debug imzalı Android deneme APK’larının üzerine kurulamaz. Deneme APK’sını kaldırmak telefondaki uygulama verilerini siler.

**Google Drive:** Samsung ile Windows arasında not ve resim aktarımı iki yönde doğrulandı. Kurulum için [Senkron](#senkron) bölümüne bakın.

## v2.3.0 ve v2.3.1

- **v2.3.0** ile Özellikler, Pano ve Windows hatırlatmaları eklendi. [v2.3.0 sürüm notları](https://github.com/tekinteknoloji/karalama-defteri/releases/tag/v2.3.0)
- **v2.3.1** ile Ayarlar ve güncelleme penceresi yenilendi, metin seçimi ve Windows Hello akışı düzeltildi. [v2.3.1 sürüm notları](https://github.com/tekinteknoloji/karalama-defteri/releases/tag/v2.3.1)

## İlk kullanım

1. GitHub Releases sayfasında **Assets** bölümünden **KaralamaDefteri.exe** dosyasını indirin.
2. EXE’yi yazılabilir bir klasöre koyup çift tıklayın. Windows 10/11 x64 için kurulum veya ayrı .NET yüklemesi gerekmez.
3. **Yeni not** ile başlayın. Uygulama ilk açılışta EXE’nin yanına **Veri** klasörünü oluşturur.
4. Pencerenin **X** düğmesi uygulamayı sistem tepsisine alır. Tamamen kapatmak için tepsi menüsünde **Çıkış**’ı seçin.

## Notlar, gruplar ve arama

| Yapmak istediğiniz | İzlenecek yol |
| --- | --- |
| Firmaya göre düzenlemek | Kenar çubuğunda **+ Yeni grup** ile firma ekleyin. Kartı gruba sürükleyin veya editörün grup kutusunu kullanın. |
| Konuya göre etiketlemek | Nota `#vpn` veya `#yazıcı` gibi etiketler yazın. Bir not bir firmaya bağlanabilir ve birden fazla etiket taşıyabilir. |
| Bir firmada aramak | Aramaya `@` yazıp firmayı seçin, ardından aradığınız kelimeyi girin. Örnek: `@güven vpn`. |
| Not, grup veya komut bulmak | **Ctrl+K** paletini açın. Yalnızca komutları aramak için sorguya `>` ile başlayın. |
| Görünümü düzenlemek | Kart menüsünden bir notu sabitleyin, arşivleyin veya masaüstüne iğneleyin. Silinen notlar **Çöp kutusu** bölümünden geri alınabilir. |
| Yapılacaklar listesi oluşturmak | Not menüsünde **Listeye çevir** seçeneğini kullanın. |
| Alt grup oluşturmak | Windows’ta gruba sağ tıklayın, Android’de uzun basın ve **Alt grup oluştur** seçeneğini kullanın. Grup okları alt grupları açıp kapatır. |
| Kartların alanını büyütmek | Windows’ta son not sekmesini kapatın. Kartlar editör alanını da kullanır. Üst çubuktaki **Liste/Kartlar** düğmesi görünümü değiştirir. |
| Etiketleri hızlı süzmek | Üst çubukta **Etiketler**’i açın, adını arayıp seçin. Örneğin yalnızca VPN notları için `#vpn` etiketini seçebilirsiniz. |

### Ekran görüntüsü ve editör

**Win+Shift+S** ile alıntı alın ve editörde **Ctrl+V** ile yapıştırın. Panoda hem metin hem resim varsa resmi seçmek için **Ctrl+Shift+V** kullanın. Explorer’dan resim dosyası bırakabilir veya **Resim ekle** düğmesini kullanabilirsiniz. Notta resme çift tıklayınca görüntüleyici açılır.

Editörde **Ctrl+F** ile bulabilir, **Ctrl+H** ile değiştirebilir ve **Ctrl+Shift+F** ile geçerli JSON veya XML’i biçimlendirebilirsiniz. Tema ve yazı tipi **Ayarlar → Genel** bölümündedir.

### Sık kullanılan kısayollar

| Kısayol | İşlev |
| --- | --- |
| Ctrl+N | Yeni not |
| Ctrl+K | Not, grup ve komut paleti |
| Ctrl+S | Bekleyen düzenlemeleri hemen kaydet |
| Ctrl+Alt+N | Windows genelinde yeni not |
| Ctrl+Alt+V | Pano içeriğinden yeni not |
| Ctrl+Alt+K | Windows genelinde hızlı arama |
| Ctrl+Alt+Space | Kontrol merkezini göster veya gizle |

Tam liste ve Windows genelindeki tuş atamaları **Ayarlar → Kısayollar** bölümündedir.

## Özellikler, Pano ve hatırlatmalar

**Ayarlar → Özellikler** bölümünden Pano, Son tarih ve hatırlatma, Doğrulayıcı, Masaüstüne iğneleme, Etiketler, Kontrol listesi ve Bulut senkronunu yönetebilirsiniz. Bir modülü kapatınca ilgili komutlar gizlenir ve kayıtlı veriler korunur. **Özellik seçimlerimi diğer cihazlarla eşitle** ile tercihlerinizi bağlı kopyalara taşıyabilirsiniz.

### Pano

1. **Ayarlar → Özellikler → Pano (proje takibi)** seçeneğini açın. **Görünüm → Pano** yolunu kullanın veya **Ctrl+K** ile **Pano** komutunu bulun.
2. Kenar çubuğundan bir grup veya **Tümü** seçeneğini seçin. Başlangıç sütunları **Fikir**, **Yapılacak**, **Yapılıyor** ve **Bitti**. Sütun ekleyebilir, adını ve sırasını değiştirebilirsiniz.
3. Kartları sütunlar arasında veya aynı sütun içinde sürükleyin. Kart odaktayken **Ctrl+Shift+←/→** sütunu, **Ctrl+Shift+↑/↓** sırayı değiştirir.

### Son tarih ve hatırlatma

Pano açıkken **Ayarlar → Özellikler → Son tarih ve hatırlatma** seçeneğini açın. Kartın sağ tık menüsünden **Son tarih ve hatırlatma…** ile tarih ve saat belirleyin. Windows bildirimi için karttaki bildirim seçeneğini işaretleyin. Uygulama tepside çalışırken de bildirim gelir.

Kart kenarı son 24 saatte sarıya, süre dolunca kırmızıya döner. **Yaklaşanlar** seçeneği veya `tarih:hafta` filtresi bugün dahil yedi günü gösterir. Bugün için `tarih:bugün` yazın.

## Windows Hello

1. **Ayarlar → Güvenlik** üzerinden yerel şifrelemeyi açın. 24 kelimelik kurtarma anahtarını uygulama klasöründen ayrı saklayın.
2. Windows hesabında Hello kuruluysa **Windows Hello’yu etkinleştir…** seçeneğine tıklayın. Karalama Defteri ana parolanızı girip Windows istemini tamamlayın.
3. **Şimdi kilitle** ile deneyin. Açılış ekranında **Windows Hello ile aç** seçeneğini kullanın. PIN istenirse yalnızca Windows ekranına girin.

Hello kullanılamadığında veya portable klasörü başka bir bilgisayara taşıdığınızda ana parolayla açabilirsiniz. Yeni bilgisayarda Hello bağlantısını yeniden kurabilirsiniz.

## Senkron

- **Klasör:** İki portable kopyada **Ayarlar → Senkron → Klasör** bölümünden aynı paylaşılan klasörü seçin. Aynı senkron parolasını kullanın. İki cihaz aynı notu değiştirirse diğer düzenleme çakışma kopyasında saklanır.
- **Google Drive:** Bulut senkronu modülünü açık tutun. Gömülü Google masaüstü istemcisiyle hazırlanan pakette **Ayarlar → Senkron → Google Drive ile eşitle…** seçeneğini açıp Google izin ekranını tamamlayın. Kendi istemcinizi kullanmak için masaüstü OAuth dosyanızı `Veri/google-oauth.json` konumuna koyabilirsiniz.
- **OneDrive ve iCloud:** OneDrive düğmesi yapılandırılmış OAuth istemcisiyle etkinleşir. iCloud seçeneği bu sürümde pasiftir.
- **Otomatik eşitleme:** Bulut için **Değişiklik olunca**, **Saatlik** veya **Günde bir** seçilebilir. Yerel şifreleme açıksa bağlantı kurulduktan sonra ayrı senkron parolası sorulmaz. Şifreleme kapalıysa senkron parolası ilk bağlantıda istenir. Eşitleme durumunu sol alttaki göstergeden takip edin.

### Windows ve Android’i aynı Drive alanına bağlama

1. Windows’ta **Ayarlar → Senkron** bölümünü açın. Bağlı Google hesabını ve yanında yazan Drive alanını kontrol edin.
2. Android’de Google Drive ayarını açın. **Google hesabını değiştir…** ile Windows’ta gösterilen hesabı seçin.
3. Windows’taki alanı seçin. **Standart** ve **Ayrı günlük alan**, aynı Google hesabında bağımsız iki not alanıdır. Örneğin Windows **Standart** kullanıyorsa telefon da **Standart** seçmelidir.
4. O alan ilk kurulurken kullanılan **senkron parolasını** girin. Ana parola her cihazın kendi veritabanını açar ve cihazlar arasında farklı olabilir. Senkron parolası aynı Drive alanını açan cihazlarda eşleşmelidir.
5. Google izin ekranı açılırsa erişimi onaylayın ve uygulamaya dönün. İlk eşitlemenin tamamlanmasını bekleyin. Bir not ve resim ekiyle sonucu her iki cihazda kontrol edin.

Notları göremiyorsanız önce hesabı, sonra alanı ve eşitleme durumunu kontrol edin. Senkron yavaş görünüyorsa gönderen cihazdaki eşitlemenin ve alıcı cihazdaki sonraki kontrolün tamamlanmasını bekleyin. Bir cihazın ana parolasını değiştirmeniz diğer cihazın kilit parolasını değiştirmez.

## Yedekleme, taşıma ve şifreleme

- **Yedek:** **Ayarlar → Yedek ve aktarım** bölümünden yedek alın veya mevcut bir yedeği geri yükleyin. Resimler de veritabanıyla birlikte saklanır. Aynı bölümden metin notlarını içe aktarabilirsiniz.
- **Taşıma:** Sistem tepsisinden **Çıkış**’ı seçtikten sonra EXE’yi ve yanındaki **Veri** klasörünü beraber kopyalayın. Yeni konumda EXE’yi açın. Notlar, görseller ve ayarlar `Veri\notes.db` içinde tutulur.
- **Şifreleme:** **Ayarlar → Güvenlik** bölümünden yerel şifrelemeyi açabilirsiniz. Ana parolayı ve gösterilen 24 kelimelik kurtarma anahtarını uygulama klasöründen ayrı, güvenli bir yerde saklayın.

## Doğrulayıcı ve Google Authenticator aktarımı

Önce **Ayarlar → Güvenlik** üzerinden yerel şifrelemeyi açın. Ardından **Ayarlar → Özellikler** bölümünden **Doğrulayıcı** modülünü etkinleştirin.

1. Telefonda Google Authenticator’da **Hesapları aktar → Hesapları dışa aktar** bölümünü açıp taşımak istediğiniz hesapları seçin.
2. Windows’ta kenar çubuğundan **Doğrulayıcı**’yı açın. Aktarım QR görüntüsünü panoya kopyalayın ve **QR veya bağlantı ekle** düğmesini kullanın. Dosya olarak elinizdeyse pencereye bırakabilirsiniz. Birden çok QR üretilirse hepsini aynı pencerede sırayla okutun.
3. Hesap satırındaki koda tıklayıp kopyalayın. **Ctrl+K** paletinde `kod: hesap-adı` ile de bulabilirsiniz. TOTP kodunu telefondaki kodla aynı zaman diliminde karşılaştırın.

Google Authenticator aktarım biçiminin 2. sürümü **v2.1.1** ve sonrasında desteklenir. Doğrulayıcı ayrıca tek hesap için `otpauth://` bağlantısını ve elle TOTP/HOTP girişini destekler. Aktarım QR’ı hesapların gizli anahtarlarını içerir. Gerçek hesaplara ait QR’ları paylaşmayın.

### Android 0.6.0 adayı ile canlı QR ve seçili hesapları dışa aktarma

1. **Doğrulayıcı → QR kodu tara** seçeneğini açın. Android sorarsa kamera izni verin.
2. QR’ın tamamını kamera çerçevesine alın. Uygulama önizlemeden okuyup hesabı ekler. Google Authenticator birden fazla QR üretirse bütün parçaları sırayla okutun.
3. Hesap göndermek için **Hesapları QR ile dışa aktar** bölümünden yalnızca taşınacak hesapları seçin. Ana parolanızı girip **Seçilenleri QR olarak göster**’e dokunun.
4. Hedef Google Authenticator’da **Hesapları aktar → Hesapları içe aktar** ekranından gösterilen QR’ları sırayla tarayın. Uygulamalar arası gerçek içe aktarma testi bu aday için bekliyor.

### Windows 2.6.0 adayı ile hesap tablosu

Tablo hizmeti, hesabı, grubu, kodu ve kalan süreyi ayrı sütunlarda gösterir. Kısayollar Doğrulayıcı penceresi açıkken kullanılır.

| Kısayol | İşlev |
| --- | --- |
| Ctrl+N | Hesap ekle |
| Ctrl+F | Hesap aramasına odaklan |
| Ctrl+T | Seçili hesabın kodunu kopyala |
| Ctrl+Shift+T | Seçili hesabın kodunu göster |
| Enter | Seçili hesabı düzenle |
| Delete | Seçili hesabı kaldır |

Hesap ekledikten sonra diğer cihazda göründüğünü doğrulayın. Aynı deneme hesabı iki yerde farklı kod gösterirse cihaz saatlerini otomatik ayarlayın ve iki kodu aynı 30 saniyelik aralıkta karşılaştırın. Bu adayların karşılıklı kod eşleşmesi canlı kabul sırasında doğrulanacak.

## Güncelleme ve sorun giderme

- **Güncelleme:** Sol altta **↑ v… hazır** görünürse bağlantıya, ardından **Güncelle**’ye tıklayın. Elle kontrol için **Ayarlar → Güncellemeler → Şimdi kontrol et** yolunu kullanın. Uygulama EXE’nin SHA-256 özetini kontrol eder, veritabanını yedekler ve yeniden açılır.
- **Eski kopya:** Güncellemeler sekmesi bulunmuyorsa tepsiden çıkın, portable klasörü yedekleyin ve yeni EXE’yi mevcut EXE’nin yerine koyun. **Veri** klasörünü koruyun.
- **Notlar görünmüyor:** Açtığınız EXE’nin yanında doğru **Veri\notes.db** dosyasının bulunduğunu kontrol edin. Masaüstü kısayolu eski bir kopyaya gidiyor olabilir. Sürüm bilgisi sol alttadır.
- **QR okunmuyor:** Sürümü kontrol edin. QR’ın tamamını, kenarları kesilmeden ve parlama olmadan yeniden alın. Birden çok parça varsa diğer parçaları da okutun.
- **Destek:** Sorunu bildirirken Windows sürümünü, sol alttaki Karalama Defteri sürümünü ve tekrar adımlarını ekleyin. Not içeriği, parola, kurtarma kelimeleri ve gerçek hesap QR’larını paylaşmayın.


## Derleme ve yayın

Windows’ta .NET 8 SDK ile proje kökünden çalıştırın.

```powershell
dotnet build src/KaralamaDefteri/KaralamaDefteri.csproj
dotnet test tests/KaralamaDefteri.Tests/KaralamaDefteri.Tests.csproj
dotnet publish src/KaralamaDefteri -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o dist/win-x64
```

Android için proje içindeki .NET 8 MAUI Android iş yükü, Android SDK ve JDK 17 ile `./Publish-Android.ps1` çalıştırın. Sonraki APK’ları aynı yayın anahtarıyla imzalayın. Yayın anahtarı ile Windows hesabına bağlı şifreli parola kaydı yerel `secrets` klasöründedir.

## GitHub Releases için güncelleme paketi

Google Drive destekli paket için Google Cloud masaüstü OAuth dosyasını derleme makinesinde `secrets/google-oauth.json` olarak saklayın. `Publish-Release.ps1` bu dosya varsa masaüstü yapılandırmasını EXE içine ekler. Son kullanıcı Google izin ekranıyla bağlanır. OAuth dosyasını ve derleme ara çıktılarını kaynak depoya eklemeyin. [Uygulama ana sayfası](https://tekinteknoloji.com/karalama-defteri/) · [Gizlilik politikası](https://tekinteknoloji.com/karalama-defteri/gizlilik/)

`Publish-Release.ps1` EXE, `SHA256SUMS` ve `latest.json` üretir. `-AssetUrl` ile EXE'nin sürüme özel HTTPS indirme adresini, `-Notes` ile sürüm notlarını ve gerekirse `-MinVersion` ile güncellenebilecek en eski sürümü verin. Kararlı sürümün üç dosyasını GitHub'daki kararlı sürüme ekleyin. Beta için dosyaları sürüme özel ön sürüme ekleyin ve `beta` etiketli ön sürümün `latest.json` dosyasını güncelleyin. Manifestteki EXE adresi sürüme özel kalır.

İmzalama için isteğe bağlı `-SignerScript` parametresine EXE yolunu ilk argüman olarak alan PowerShell betiğini verin. Betik geçerli Authenticode imzasını doğruladıktan sonra SHA-256 üretir. `-SignerThumbprint` ile sonraki güncellemelerde beklenen imzalayan sertifika belirtilebilir.

## Destek ol

Karalama Defteri reklamsızdır ve kişisel, ticari olmayan kullanım için ücretsizdir. Destek gönüllüdür ve tüm kullanıcılar aynı özelliklere erişir. **Hakkında → Destek ol** bölümünden GitHub’da yıldız verebilir, hata veya öneri bildirebilir ve indirme bağlantısını paylaşabilirsiniz. Ödeme düğmeleri bağlantılar yapılandırıldığında görünür.
Geliştiren **Tekin Teknoloji** · [tekinteknoloji.com](https://tekinteknoloji.com)

## Lisans

Bu sürüm [TT Lisans (Tekin Teknoloji Lisansı) 1.0](LICENSE) kapsamındadır. Kişisel ve ticari olmayan kullanım ücretsizdir. İşletme içi kullanım ve müşteri adına yapılan çalışmalar dahil ticari kullanım için önceden ücretli, yazılı lisans alınmalıdır.

[Ticari lisans talebi açın](https://github.com/tekinteknoloji/karalama-defteri/issues/new?title=Ticari%20lisans%20talebi). Talepler herkese açıktır. Kişisel veya gizli bilgi paylaşmayın.
