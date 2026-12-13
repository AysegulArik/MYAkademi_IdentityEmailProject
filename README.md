# Mailora | Identity E-Posta Yönetim Sistemi

ASP.NET Core MVC, Identity, Entity Framework Core ve SQL Server ile geliştirilmiş,
kullanıcıya özel çalışan, veritabanı destekli e-posta yönetim sistemi.
M&Y Yazılım Eğitim Akademi 12. Dönem Bootcamp proje çalışmasıdır.

![Dashboard](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/04-dashboard.png)

## Özellikler

**Üyelik ve güvenlik**
- Kayıt, giriş, çıkış (ASP.NET Core Identity)
- 6 haneli e-posta doğrulama kodu: 10 dk geçerli, 5 hatalı denemede iptal, 60 sn bekleme ile tekrar gönderme
- Şifremi unuttum: tek kullanımlık, 30 dk geçerli bağlantı
- Giriş yapmış kullanıcı için şifre değiştirme
- Başkasının mesajına URL ya da istek parametresiyle erişim engellenir (sahiplik kontrolü sorgu seviyesinde)
- Anti-forgery token, HTML temizleme (XSS), güvenli dosya yükleme (uzantı, boyut, içerik imzası)
- Özel 401 / 403 / 404 sayfaları

**Mesajlaşma**
- Gelen kutusu, gönderilenler, yıldızlılar, taslaklar, çöp kutusu
- Arama, kategori filtresi, tarihe göre sıralama, okunmamış sayacı
- Okundu/okunmadı, yıldızlama, toplu işlemler
- Taslak kaydetme, düzenleme ve gönderme
- Yanıtla / ilet
- Çöp kutusu: taşı, geri al, kalıcı sil (iki taraf bağımsız)
- Kayıtlı kullanıcıya uygulama içi, kayıtsız adrese SMTP ile gerçek e-posta

**Arayüz**
- Dashboard: istatistik kartları, mesaj trafiği grafiği, kategori dağılımı
- Profil: ad, soyad, fotoğraf, hakkımda, şifre kartı
- Açık / koyu / sistem teması
- Gerçek verilerle çalışan bildirimler

## Ekran Görüntüleri

| | |
|---|---|
| ![Kayıt](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/01-register.png) | ![Giriş](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/02-login.png) |
| ![E-posta Doğrulama](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/03-confirm.png) | ![Dashboard](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/04-dashboard.png) |
| ![Gelen Kutusu](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/05-inbox.png) | ![Mesaj Detay](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/06-detail.png) |
| ![Yeni Mesaj](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/07-compose.png) | ![Profil](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/08-profile.png) |
| ![Taslaklar / Çöp Kutusu](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/09-drafts-trash.png) | ![404 Sayfası](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/10-404.png) |

## Teknolojiler
ASP.NET Core MVC · Identity · Entity Framework Core · SQL Server · MailKit · HtmlSanitizer · Chart.js · Bootstrap 5

## Kurulum

1. Projeyi klonlayın ve Visual Studio'da açın.
2. `Context/EmailContext.cs` içindeki bağlantı cümlesinde sunucu adını kendi SQL Server'ınıza göre düzenleyin.
3. Package Manager Console'da veritabanını oluşturun:
4. **SMTP ayarları** (şifre kod içinde tutulmaz): projeye sağ tık → *Manage User Secrets* ve doldurun:
   ```json
   {
     "Smtp": {
       "Username": "gonderen@gmail.com",
       "Password": "16-karakterlik-uygulama-sifresi"
     }
   }
   ```
   Gmail için 2 adımlı doğrulamayı açıp "Uygulama şifreleri"nden şifre oluşturun (boşluksuz yazın).
5. Projeyi çalıştırın (F5). Kayıt: `/Register/SignUp`, giriş: `/Login/SignIn`.

### Örnek veri (isteğe bağlı)
`docs/sample-data.sql` dosyası kategorileri ve örnek mesajları ekler. Önce uygulamadan bir hesap
oluşturup e-postayı doğrulayın, ardından script'in ilk satırındaki `@me` değerini o hesabın
e-posta adresiyle değiştirip SSMS'te çalıştırın.

## Notlar
- Kod doğrulama mailleri için çalışan bir SMTP hesabı gerekir. SMTP yoksa kayıt tamamlanmaz.
- Profil fotoğrafları `wwwroot/uploads/profiles` altına kaydedilir.
- İsteğe bağlı maddeler (dosya eki, CC/BCC, arşiv) kapsam dışıdır.
