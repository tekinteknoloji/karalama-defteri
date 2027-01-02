# Karalama Defteri değişiklik günlüğü

## Android 0.8.0 (76) — 02.01.2027 · GitHub APK ve otomatik güncelleme · Google Play Alpha incelemesine gönderildi

- Şifre üretici, sol menünün sonunda Doğrulayıcı altına taşındı.
- Doğrulayıcıda QR ile içe aktarma, seçim önizlemesi ve tekrar kontrolü eklendi. Sayaçlı hesaplar destekleniyor.
- Tüm gruplardan seçimle Google toplu QR veya hesap başına standart QR gösterilebilir. Ana parola gerekir ve her QR 60 saniye sonra gizlenir.

## Android 0.7.0 (75) — 02.01.2027 · Yerel test

- Gruplar menüsünden 8–64 karakterlik şifre üretme, yenileme ve kopyalama eklendi. Pano erişilebilirse 30 saniye sonra yalnızca oluşturulan kopya temizlenir.
- Grup menüsündeki boşluklar ve kaydırma çubuğu inceltildi. Seçili yol ve açık dallar vurgulandı. Eksi düğmesi diğer dalları kapatır.

## Windows 2.7.1 — 26.12.2026

- GitHub paketi yerel Google Drive yapılandırması olmadan hazırlandı. Drive için mevcut Veri/google-oauth.json dosyası gerekir.

## Windows 2.7.0 — 26.12.2026 · Yerel test

- Sol menüde Şifre üretici ile 8–64 karakterlik şifre oluşturma, karakter türlerini seçme ve kopyalama eklendi.
- Grup satırları sıklaştırıldı, kaydırma çubuğu inceltildi. Açık dallar ve seçili yol vurgulandı.

## Android 0.6.5 — 12.12.2026

- Play paketindeki R8 kuralları güvenli depolama ve Drive oturumu için gereken AndroidX ve Tink sınıflarını koruyor.

## Windows 2.6.4 — 12.12.2026

- Sol kenar çubuğu sağ kenarından sürüklenerek boyutlandırılabilir. Tercih uygulama yeniden açıldığında korunur.
- Grup ağacında dallar kılavuz çizgileriyle gösterilir ve grup simgeleri aynı hizada durur. Gruplar başlığındaki düğme, seçili grubun yolu dışındaki dalları kapatır.

## Android 0.6.4 — 28.11.2026

- Google Play Release paketinde Android DEX kodu için R8 etkinleştirildi. Sürüm kodu 73.
- Play paketindeki Android SQLCipher kitaplığı 16 KB bellek sayfası uyumluluğu için yenilendi.
- Şifreli veritabanının anahtarı ilk SQL işlemi yapılmadan uygulanıyor. Bu değişiklik mevcut şifreli notların güncel SQLCipher ile açılmasını sağlıyor.
- Android 15 ve sonraki sürümlerde sistem çubukları ve ekran çentiği için güvenli boşluklar uygulandı, Material bağımlılığı güncellendi.

## Windows 2.6.3 — 24.11.2026

- Mevcut gruplar notları, resimleri ve alt gruplarıyla başka grubun altına taşınabilir.
- Grup sağ tık menüsüne Grubu taşı ve Ana gruplara seçenekleri eklendi. Grubun orta kısmına bırakmak alt grup yapar, kenarına bırakmak kardeş sırasını değiştirir.
- Kendisinin veya alt grubunun içine taşıma engellenir. Üst grup değişikliği senkron metadatasını günceller.

## Windows 2.6.2 — 24.11.2026

- Sürüm göstergesi, Hakkında ve tepsi ipucunda SemVer derleme metadatası gizlenir. Sürüm ve derleme tarihi kısa biçimde gösterilir.

## Android 0.6.3 — 24.11.2026

- Not editöründe sistem bağlantı rengi açık ve koyu tema için okunaklı bakır tonlarına bağlandı.
- Sürüm kodu 72 olarak artırıldı.

## Windows 2.6.1 — 24.11.2026

- Editörde web ve e-posta bağlantıları tema paletindeki okunaklı bakır rengi kullanır. Tema değişiminde açık editörlerin bağlantı rengi yenilenir.

## Android 0.6.2 Google Play — 20.11.2026

- Play otomatik koruma koşulu için minimum Android API seviyesi 24’e yükseltildi. Play paketi Android 7.0 ve üzerini destekler.
- Play sürüm kodu 71 oldu. Paket ön kontrolüne minimum API doğrulaması eklendi.

## Android 0.6.1 Google Play hazırlığı — 20.11.2026

- Google Play dosyaları için play klasörü ve imzalı AAB derleme betiği eklendi.
- Play kanalına özel güncelleme ekranı Google Play mağaza sayfasını açar.
- Türkçe mağaza metinleri ve yayın kontrol listesi hazırlandı.
- Play kanalı .NET 10 ile API 36 hedefler. İmzalı AAB, yapısal kontrolü ve 24 adet 64 bit yerel kütüphanenin 16 KB hizalama kontrolünü geçti.
- Google Play üzerinden kurulum ve mağaza kabulü bekliyor.

## Android 0.6.0 adayı — 18.11.2026

- Doğrulayıcı, kamera önizlemesinde QR kodunu fotoğraf çekmeden tarar.
- Google Authenticator aktarım biçimindeki QR’lar içe alınabilir. Seçili TOTP hesapları, ana parola doğrulamasından sonra bir veya daha fazla QR olarak dışa aktarılabilir.
- Z Fold’da canlı tarama ve dışa aktarım QR’ının oluşması doğrulandı. Google Authenticator’da içe aktarma ve Windows ile kod eşleşmesi bekliyor.

## Windows 2.6.0 adayı — 18.11.2026

- Doğrulayıcı hesapları hizmet, hesap, grup, kod ve süre sütunlarıyla gösterilir.
- Hesap ekleme, arama, düzenleme, kaldırma ve kod işlemleri için pencere içi kısayollar eklendi.

## Windows 2.5.1 — 18.11.2026

- Etiketler, renk filtresi ve Kart/Liste geçişi üst çubukta. Not araması geniş pencerelerde 480 birimle sınırlı.

## Android 0.5.10 — 18.11.2026

- Katlı ve açık ekrana uyarlanan arama ve filtre düzeni, aramalı etiketler ve tek satırlık küçük etiket düğmeleri.
- Doğrulayıcı’da kamera fotoğrafından TOTP QR aktarımı.
- Alt gruplar okla açılıp kapanır ve Windows ile eşitlenir.

## Windows 2.5.0 — 18.11.2026

- Açık not yokken kartlar çalışma alanının tamamını kullanır. Not açılınca editör yeniden görünür.
- Sol menüdeki Etiketler satırı, arama ve hızlı filtreleme için ayrı bir panel açar.
- Windows 2.4.x günlük sürümlerindeki alt grup ağacı, ana parola değiştirme ve kayıt yeniden deneme düzeltmelerini içerir.

## Android 0.5.5 — 17.11.2026

- Ana parola değiştirilebilir ve tek karakter olabilir. Biyometrik kilit yeni açılışta devreye girer.
- Bağlı Google hesabı görünür. Çöp kutusu boşaltılabilir ve grup işlemleri uzun basma menüsünden açılır.
- Grup görünümünden geri hareketi ana not listesine döner.

## Android 0.5.4 — 17.11.2026

- Kart ve liste görünümü, renk filtresi ve not başlığının yanında grup seçimi.
- Mobil editörde etiket ekleme ve kaldırma ile etkileşimli kontrol listesi.
- Harf duyarlılığı, tam kelime ve regex seçenekleriyle bul/değiştir.

## Windows 2.3.4 — 17.11.2026

- Ayarlar → Senkron, bağlı Google hesabının e-posta adresini ve kullanılan Drive alanını gösterir.

## Android 0.5.3 — 17.11.2026

- Kamera fotoğrafları JPEG olarak hazırlanır. Resim görüntüleyici mevcut ekleri Android’de açılacak biçimde hazırlar.
- Not kartına uzun basınca gruba taşıma, renk, sabitleme, arşiv ve çöp kutusu işlemleri açılır.
- Google Drive ekranında Windows ile aynı Drive alanının nasıl seçileceği açıklanır.

## Android 0.5.2 — 17.11.2026

- Google Drive için hesap seçme ve değiştirme eklendi.
- Android Drive istekleri düzeltildi. Windows ve Samsung arasında Standart alanda iki yönlü not ve resim eşitlemesi doğrulandı.

## Android 0.5.1 — 17.11.2026

- Tam genişlikte arama, sol üstten açılan grup çekmecesi ve sağ altta yüzen yeni not düğmesi.
- Boş grupta tek yeni not düğmesi. Kartlarda sağ üstte sabitleme ve renk işaretleri.
- Ekran genişliğine göre iki, üç veya dört sütun. Durum ve gezinme çubukları uygulama temasına bağlı.

## Android 0.5.0 — 17.11.2026

- Android yayın sertifikasıyla imzalanan ilk APK.
- Uygulama içinden Android sürümünü kontrol etme, APK’yı indirme ve doğrulama, Android kurulum onayıyla veri koruyan güncelleme.
- Android paketleri için ayrı GitHub sürüm etiketleri.

## Android 0.4.0 — 17.11.2026

- Android paylaşım menüsü, kamera, hızlı not widget’ı ve simge kısayolu.
- Pano, yerel şifreleme, TOTP Doğrulayıcı ve isteğe bağlı biyometrik kilit.

## Android 0.3.0 — 16.11.2026

- Windows ile ortak Google Drive veri biçimi. Canlı Android Drive kabulü bekliyor.

## Android 0.2.0 — 16.11.2026

- Not kartları, grup çekmecesi, arama, otomatik kayıtlı editör, resim görüntüleyici ve açık/koyu/sistem temaları.

## Android 0.1.0 — 16.11.2026

- Android 15 üzerinde ortak veritabanı, şifreleme ve resim işleme denemesi.

## 2.3.3 — 16.11.2026

- Dağıtım paketine Google Drive masaüstü OAuth yapılandırması eklendi. Google izniyle bağlanmak için ayrı OAuth dosyası gerekmiyor.
- Uygulama ana sayfası ve gizlilik politikası bağlantıları tekinteknoloji.com adreslerine taşındı.

## 2.3.2 — 14.11.2026

- Bulut eşitlemesi arka planda çalışıyor. Ağ kesintisinde tamamlanan kayıtlar korunuyor ve eşitleme sonraki turda devam ediyor.

## 2.3.1 — 14.11.2026

- Ayarlar kart düzeni ve güncelleme ilerlemesi iyileştirildi.
- Açık ve koyu temada metin seçimi okunur hale getirildi.
- Windows Hello anahtar oluşturma ve kilit açma WinRT üzerinden çalışıyor.

## 2.3.0 — 14.11.2026

- Ayarlar → Özellikler bölümünden modüller ayrı ayrı açılıp kapatılabilir.
- Pano, grup başına sütunlar ve fare veya klavyeyle kart sıralama sunuyor. Sütunlar ve kart sırası şifreli eşitlemeyle taşınıyor.
- Son tarih ve hatırlatma kartlara yaklaşan ve geciken tarih renklerini, tarih filtrelerini ve isteğe bağlı Windows bildirimini ekliyor.

## 2.2.5 — 14.11.2026

- Google Drive ve OneDrive oturumu saklanıyor. Bağlı kopyalar yeniden açıldığında arka planda eşitleniyor.
- Bulut eşitlemesi değişiklikten sonra, saatlik veya günlük çalışabiliyor. Son yedi günlük şifreli yedek tutuluyor.
- Bulut parolası uyuşmazlığı için açıklama ve yedekli sıfırlama eklendi. İkinci kopyada çöp kutusundaki güncel notlar ve ekleri aktarılıyor.

## 2.2.4 — 14.11.2026

- Google Drive, portable klasördeki yerel masaüstü OAuth dosyasıyla etkinleştirilebilir.

## 2.2.3 — 14.11.2026

- Yeni sürüm bulunduğunda önceki güncelleme mesajı temizleniyor. Kanal değişikliğinde güncelleme durumu sıfırlanıyor ve notların Geri al bildirimi korunuyor.

## 2.2.2 — 14.11.2026

- Ayarlar bölümleri sol tarafta dikey bir listede gösteriliyor.
- Klasör ve bulut seçenekleri Senkron sayfasında birleşti. Yapılandırılmamış sağlayıcılar pasif olarak gösteriliyor.

## 2.2.1 — 14.11.2026

- Kenar çubuğu Görünümler, Gruplar ve Araçlar bölümlerine ayrıldı. Arşiv ve Çöp kutusu altta sabit kaldı. Satırlarda ok tuşlarıyla gezilebilir ve Enter ile seçim yapılabilir.
- Gruplara ayır seçeneği, üst çubuktaki Görünüm menüsüne taşındı.

## 2.2.0 — 14.11.2026

- Hakkında ve Ctrl+K paletine gönüllü destek seçenekleri eklendi. Ödeme düğmeleri yapılandırılınca görünür. 30 gün ve 100 not aşıldığında alt bilgide bir kez destek notu gösterilir.

## 2.1.1 — 14.11.2026

- Google Authenticator’ın 2. sürüm aktarım QR biçimi destekleniyor. Telefonun ürettiği QR ile içe aktarma ve görüntülenen TOTP kodu doğrulandı.

## 2.1.0 — 14.11.2026

- Yerel şifreleme açıkken kullanılabilen Doğrulayıcı eklendi. TOTP ve HOTP hesapları QR, bağlantı veya elle eklenebilir. Google Authenticator’ın çok parçalı QR aktarımı desteklenir.
- Doğrulayıcı hesapları firmaya ve nota bağlanabilir. Ctrl+K paletinde `kod:` ile aranabilir. Kopyalanan kod, hâlâ panodaysa 30 saniye sonra temizlenir.
- GitHub Releases tabanlı güncelleme, SHA-256 doğrulaması, isteğe bağlı imzalama ve başarısız ilk açılışta önceki EXE’ye dönüş eklendi.

## 2.0.0 — 14.11.2026

- Faz 2 sürümünde yerel yedekleme, not aktarımı, masaüstü notları, resim düzenleme, etiketler ve yapılacaklar listesi bir araya getirildi.
- SQLCipher yerel şifreleme, 24 kelimelik kurtarma ve şifreli yedekten geri yükleme eklendi. Windows Hello PIN testi ertelendi.
- Şifreli klasör senkronu arka planda çalışır. İki kopyada aynı not düzenlendiğinde son sürüm ve diğer düzenlemeyi içeren çakışma kopyası korunur.
- Google Drive ve OneDrive OAuth akışları sahte sunucuyla doğrulandı. iCloud için CloudKit sağlayıcı iskeleti eklendi. Üç sağlayıcının canlı testleri bekliyor.

## 2.0.0-beta — 14.11.2026

- SQLCipher ile yerel şifreleme, şifreli yedekler ve 24 kelimelik kurtarma eklendi.
- Kilit ekranı global kısayolları bekletir ve başarılı açılıştan sonra uygular.
- Windows Hello için makineye bağlı anahtarla açma seçeneği eklendi.

## 1.9.0 — 14.11.2026

- Kontrol merkezi ve resim görüntüleyicinin araç çubukları sadeleştirildi.
- Ctrl+K paleti notları, grupları ve Türkçe komutları arıyor. Yalnızca komutları görmek için sorguyu `>` ile başlatabilirsiniz.

## 1.8.0 — 14.11.2026

- Etiketler, birleşik arama filtreleri ve işaretlenebilir not listeleri eklendi.
- Kart ve liste görünümü, otomatik arşiv ve satır içi resim boyutlandırma eklendi.

## 1.7.0 — 14.11.2026

- Yerel yedekleme, güvenlik yedeğiyle geri yükleme ve not aktarımı eklendi.
- Notlar ayrı masaüstü pencerelerine iğnelenebiliyor.
- Resim görüntüleyiciye işaretleme, kırpma ve orijinali geri yükleme eklendi.

## 1.6.1 — 14.11.2026

- Dağıtım EXE’si .NET çalışma zamanı ve uygulama dosyalarını içeren tek dosyalı paket olarak yeniden oluşturuldu.

## 1.6.0 — 14.11.2026

- Editördeki grup seçicinin iç çerçeveleri kaldırıldı.
- Renk filtresi yeniden adlandırıldı ve editöre not rengi seçici eklendi.
- Windows genel kısayolları açılıp kapatılabiliyor, yeniden atanabiliyor ve varsayılana döndürülebiliyor.

## 1.5.1 — 13.11.2026

- İkinci açılış mevcut pencerenin yanıtını bekliyor. Yanıt gelmezse pencereyi yeniden açmak için izlenecek adımları gösteriyor.

## 1.5.0 — 13.11.2026

- Ayarlar’a Windows geneli, uygulama ve editör kısayollarını açıklamalarıyla gösteren Kısayollar sekmesi eklendi.

## 1.4.1 — 13.11.2026

- Tamamen saydam pano görüntüleri eleniyor ve sonraki pano biçimi deneniyor. Saydam küçük önizlemelerde kart, orijinal resmi kullanmayı deniyor.

## 1.4.0 — 13.11.2026

- Kontrol merkezinin sol altına tıklanabilir sürüm ve derleme zamanı eklendi.
- Hakkında penceresine **Sürümü kopyala** düğmesi eklendi. Tepsi ipucu sürümü gösteriyor.

## 1.3.2

- ShareX’in **Kopyala → Dosya** seçeneğiyle panoya konan resim dosyaları editöre yapıştırılabiliyor.

## 1.3.1

- Panodan PNG ve DIB okuma eklendi. Alfa kanalı tamamen sıfır olan eski ekran görüntüleri açılırken görünür hale getiriliyor.
- Satır içi resimlere açık boyut verildi ve eklemeden sonra editör yeniden çiziliyor.

## 1.3.0

- Veri, arama, sözdizimi ve resim işleme WPF’ten bağımsız Core kütüphanesine taşındı.
- SQLite migrasyonu UUIDv7, milisaniyeli UTC güncelleme zamanı, cihaz kimliği ve 90 günlük kalıcı silme kayıtlarını ekledi.
- Renk filtresine görünür etiket eklendi.

## 1.2.0

- Açık ve koyu tema paletleri, özel kontrol şablonları ve temaya bağlı editör ve başlık çubukları eklendi.
- Tekin Teknoloji’nin site ikonu exe, pencere, tepsi ve Hakkında’da kullanılmaya başlandı.

## 1.1.0

- Taşınabilir `Veri/notes.db` düzeni ve Tekin Teknoloji marka öğeleri eklendi.
- Firma grupları, `@grup` araması ve notlara resim ekleme geldi.
- Tek dosyalık exe sıkıştırıldı.

## 1.0.0

- İlk Faz 1 yayını. Otomatik kayıt, sekmeli editör, Türkçe tam metin araması, not kartları, arşiv, çöp kutusu, tepsi ve global kısayollar.
