# Karalama Defteri gizlilik politikası taslağı

20 Kasım 2026

Bu metin Android Play sürümü için web’de yayımlanmadan önce geliştirici tarafından gözden geçirilmelidir.

## Yerel veriler

Android’de notlar, resim ekleri, ayarlar ve Doğrulayıcı kayıtları uygulamanın özel veri alanında tutulur. Windows portable sürümünde veriler uygulama yanındaki Veri klasöründe saklanır. Yerel veritabanı şifrelemesi isteğe bağlıdır. Doğrulayıcı kullanımı için yerel şifreleme gerekir.

## Kamera ve görseller

Kamera, kullanıcının başlattığı fotoğraf ekleme ve QR okuma işlemleri için kullanılır. Notlara eklenen görseller yerel veritabanında saklanır. QR’dan okunan doğrulama hesabı bilgileri Doğrulayıcı’ya eklenir. Galeri ve paylaşım yoluyla seçilen görseller kullanıcının notuna alınır.

## Biyometri

Biyometrik doğrulama Android’in sistem doğrulama ekranıyla yapılır. Parmak izi şablonları uygulamaya verilmez. Ana parola uygulama içindeki kilit ve şifreleme işlemleri için kullanılır.

## Google Drive

Google Drive bağlantısı isteğe bağlıdır. Kullanıcı Google hesabını seçip erişime izin verir. Uygulama kendi appDataFolder alanına erişir. Senkron verileri gönderilmeden önce cihazda şifrelenir. OAuth oturum bilgileri yerelde korumalı saklanır. Kullanıcı Google hesabından uygulama erişimini iptal edebilir.

## Güncellemeler ve harici bağlantılar

Google Play sürümünde güncelleme sayfası Google Play’i açar. Mağaza hizmetlerinin kendi gizlilik politikaları geçerlidir. GitHub’dan dağıtılan Android sürümü güncelleme kontrolü için GitHub’a ağ isteği gönderir.

## Reklam ve ölçüm

Uygulama reklam veya uygulamaya özel telemetri içermez. Harici Google hizmetlerinin işleyişi ayrıca kendi koşullarına tabidir.

## Silme

Android uygulamasını kaldırmak veya sistem ayarlarından uygulama verilerini temizlemek yerel kayıtları siler. Önceden oluşturulmuş dış yedekler ve bulut kayıtları ayrıca yönetilir. Notu çöp kutusuna taşımak geri yüklemeye olanak verir. Çöp kutusunu boşaltma kalıcı silme işlemidir.

## İletişim

Tekin Teknoloji — https://tekinteknoloji.com

Destek e-posta adresi geliştirici tarafından eklenmelidir.
