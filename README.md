# Mailora | E-Posta Yönetim Sistemi

ASP.NET Core MVC, ASP.NET Core Identity, Entity Framework Core ve SQL Server kullanılarak geliştirilen, kullanıcıya özel çalışan, güvenli ve veritabanı destekli e-posta yönetim uygulamasıdır.

M&Y Yazılım Eğitim Akademi 12. Dönem Bootcamp kapsamında geliştirilmiştir.

**Mailora**, kullanıcıların e-posta hesaplarını yönetebildiği, mesaj gönderebildiği, gelen ve gönderilen mesajlarını düzenleyebildiği, modern bir arayüz üzerinden iletişim süreçlerini gerçekleştirebildiği kapsamlı bir web uygulamasıdır.

---

## Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Backend geliştirme |
| ASP.NET Core MVC | Web uygulaması mimarisi |
| ASP.NET Core Identity | Kullanıcı kimlik doğrulama ve yetkilendirme |
| Entity Framework Core | Veritabanı işlemleri |
| SQL Server | Veritabanı yönetimi |
| MailKit | SMTP üzerinden e-posta gönderimi |
| HtmlSanitizer | HTML içeriklerinin temizlenmesi |
| Chart.js | Dashboard grafikleri |
| Bootstrap 5 | Responsive arayüz |
| JavaScript | Dinamik kullanıcı etkileşimleri |

---

## Proje Özellikleri

### 1. Üyelik ve Güvenlik

- Kullanıcı kayıt, giriş ve çıkış işlemleri.
- ASP.NET Core Identity ile kimlik doğrulama.
- 6 haneli e-posta doğrulama kodu.
- Doğrulama kodu için 10 dakika geçerlilik süresi.
- 5 hatalı denemede kodun iptal edilmesi.
- 60 saniye bekleme süresiyle yeniden kod gönderimi.
- Şifremi Unuttum: Tek kullanımlık ve 30 dakika geçerli bağlantı.
- Giriş yapmış kullanıcılar için şifre değiştirme.
- Kullanıcılar arası mesaj erişimini engelleyen sahiplik kontrolü.
- Anti-forgery token ile CSRF koruması.
- HtmlSanitizer ile XSS saldırılarına karşı içerik temizleme.
- Dosya yüklemelerinde uzantı, boyut ve içerik imzası kontrolü.
- Özel 401, 403 ve 404 hata sayfaları.

### 2. E-Posta ve Mesaj Yönetimi

- Gelen Kutusu ve Gönderilenler.
- Yıldızlı mesajlar.
- Taslaklar.
- Çöp Kutusu.
- Mesaj arama ve kategori filtreleme.
- Tarihe göre sıralama.
- Okundu / okunmadı durumunu yönetme.
- Mesajları yıldızlama.
- Toplu mesaj işlemleri.
- Taslak oluşturma, düzenleme ve gönderme.
- Mesaj yanıtlama ve iletme.
- Silinen mesajları geri yükleme veya kalıcı olarak silme.
- Gönderen ve alıcı tarafında bağımsız çöp kutusu yönetimi.
- Kayıtlı kullanıcılar arasında uygulama içi mesajlaşma.
- Kayıtsız e-posta adreslerine SMTP üzerinden gerçek e-posta gönderimi.

### 3. Dashboard ve Kullanıcı Arayüzü

- İstatistik kartlarıyla genel durum takibi.
- Mesaj trafiği grafiği.
- Kategori dağılım grafiği.
- Kullanıcı profil bilgilerini düzenleme.
- Profil fotoğrafı yükleme.
- Hakkımda alanı.
- Şifre değiştirme kartı.
- Açık, koyu ve sistem teması.
- Gerçek verilerle çalışan bildirimler.
- Responsive tasarım.

---

## Proje Ekran Görüntüleri

### Kullanıcı İşlemleri

| Kayıt Ol | Giriş Yap |
|---|---|
| ![Kayıt](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/01-register.png) | ![Giriş](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/02-login.png) |

### E-Posta Doğrulama ve Dashboard

| E-Posta Doğrulama | Dashboard |
|---|---|
| ![E-posta Doğrulama](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/03-confirm.png) | ![Dashboard](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/04-dashboard.png) |

### Mesaj Yönetimi

| Gelen Kutusu | Mesaj Detayı |
|---|---|
| ![Gelen Kutusu](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/05-inbox.png) | ![Mesaj Detay](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/06-detail.png) |

### Yeni Mesaj ve Profil

| Yeni Mesaj | Profil |
|---|---|
| ![Yeni Mesaj](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/07-compose.png) | ![Profil](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/08-profile.png) |

### Diğer Ekranlar

| Taslaklar ve Çöp Kutusu | 404 Hata Sayfası |
|---|---|
| ![Taslaklar ve Çöp Kutusu](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/09-drafts-trash.png) | ![404 Sayfası](./MYAkademi_IdentityEmailProject/wwwroot/uploads/screenshots/10-404.png) |

---

## Proje Yapısı

```text
MYAkademi_IdentityEmailProject
│
├── MYAkademi_IdentityEmailProject
│   │
│   ├── Properties
│   │
│   ├── wwwroot
│   │   └── uploads
│   │       ├── profiles
│   │       └── screenshots
│   │
│   ├── BuildHost-net472
│   ├── BuildHost-netcore
│   │
│   ├── Context
│   ├── Controllers
│   ├── Entities
│   ├── Migrations
│   ├── Models
│   ├── ViewComponents
│   ├── Views
│   │
│   ├── appsettings.json
│   └── Program.cs
│
├── MYAkademi_IdentityEmailProject.slnx
├── .gitattributes
├── .gitignore
└── README.md
```

---

## Veritabanı ve Örnek Veriler

Proje SQL Server veritabanı kullanmaktadır.

İsteğe bağlı olarak `docs/sample-data.sql` dosyası üzerinden örnek kategoriler ve mesajlar eklenebilir.

Örnek verileri eklemeden önce uygulama üzerinden kullanıcı oluşturulmalı ve e-posta doğrulaması tamamlanmalıdır.

---

## Kurulum ve Çalıştırma

1. Projeyi GitHub üzerinden bilgisayarınıza indirin veya klonlayın.
2. Solution dosyasını Visual Studio ile açın.
3. `Context/EmailContext.cs` içerisindeki SQL Server bağlantı ayarlarını kendi bilgisayarınıza göre düzenleyin.
4. Visual Studio Package Manager Console üzerinden veritabanını oluşturun:

   ```powershell
   Update-Database
   ```

5. SMTP ayarlarını Visual Studio üzerinden **Manage User Secrets** bölümüne ekleyin:

   ```json
   {
     "Smtp": {
       "Username": "gonderen@gmail.com",
       "Password": "uygulama-sifresi"
     }
   }
   ```

6. Gmail kullanıyorsanız iki adımlı doğrulamayı etkinleştirerek Uygulama Şifresi oluşturun.
7. Projeyi Visual Studio üzerinden F5 ile çalıştırın.

**Uygulama sayfaları:**

- Kayıt: `/Register/SignUp`
- Giriş: `/Login/SignIn`

---

## Önemli Notlar

- E-posta doğrulama ve gerçek e-posta gönderimi için çalışan bir SMTP hesabı gereklidir.
- SMTP kullanıcı adı ve şifresi kaynak kodunda tutulmaz; User Secrets üzerinden yönetilir.
- Profil fotoğrafları `wwwroot/uploads/profiles` klasöründe saklanır.
- Dosya eki, CC/BCC ve arşiv özellikleri proje kapsamına dahil değildir.

---

## Geliştirici

**Ayşegül Arık**

- GitHub: [github.com/AysegulArik](https://github.com/AysegulArik)

**M&Y Yazılım Eğitim Akademi – 12. Dönem Bootcamp Projesi**
