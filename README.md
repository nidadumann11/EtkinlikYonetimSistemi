# 📅 Etkinlik Yönetim Uygulaması

Bu proje, kullanıcıların planlanan etkinlikleri takip edebilmelerini, takvim üzerinde görüntüleyebilmelerini ve yönetim paneli üzerinden etkinlik/profil kayıtlarını yönetebilmelerini sağlayan bir **ASP.NET Core MVC** web uygulamasıdır[cite: 1].

---

## 🚀 Kullanılan Teknolojiler ve Mimari

* **Framework:** .NET 8 (ASP.NET Core MVC Razor)[cite: 1]
* **Veritabanı & ORM:** Microsoft SQL Server (LocalDB) & Entity Framework Core[cite: 1]
* **Mimari:** N-Katmanlı Mimari (N-Tier Architecture)[cite: 1]
  * `EtkinlikYonetim.Core` (Entities & Interfaces)
  * `EtkinlikYonetim.DataAccess` (DbContext & Migrations)
  * `EtkinlikYonetim.Business` (Services & Business Logic)
  * `EtkinlikYonetim.UI` (Controllers, Views, wwwroot)
* **Kullanıcı Yönetimi:** Hazır kütüphane (IdentityServer vb.) kullanılmadan sıfırdan tasarlanan Session tabanlı oturum yönetimi[cite: 1]
* **Güvenlik:** Belirlenen anahtar metne göre şifrelenebilen ve geri çözülebilen (Decrypt) parola saklama yapısı[cite: 1]
* **Arayüz:** Bootstrap 5, Glassmorphism CSS, SweetAlert2, FullCalendar[cite: 1]

---

## 📌 Proje Bileşenleri ve Özellikler

### 1. Kullanıcı Arayüzü (Public)
* **Etkinlik Listesi:** Yalnızca aktif ve ileri tarihli etkinliklerin kayıt zamanına göre listelenmesi[cite: 1].
* **Etkinlik Detay:** Etkinlik görseli, tarih/saat, HTML formatlı uzun açıklama ve yaklaşan son 5 etkinliğin yer aldığı yan panel[cite: 1].
* **Takvim Sayfası:** FullCalendar ile aylık takvim görünümü ve etkinlik detayına hızlı erişim[cite: 1].

### 2. Yönetim Paneli (Admin)
* **Kullanıcı Kayıt & Giriş:** E-posta regex doğrulaması, benzersiz e-posta kontrolü, en az 8 karakterli (büyük-küçük harf, rakam) parola kuralları, doğum tarihi seçici ve parola göster/gizle desteği[cite: 1].
* **Profil Yönetimi:** E-posta çakışma ve eski şifre kontrolü ile kullanıcı bilgisi güncelleme[cite: 1].
* **Etkinlik Yönetimi:** Tek bir form üzerinden yeni kayıt ekleme, düzenleme, onay pencereli silme ve aynı başlıkla mükerrer kayıt engeli[cite: 1].
* **Medya & Validasyon:** Maksimum 2 MB boyutunda resim yükleme (JPG, JPEG, PNG), başlık için 255 ve kısa açıklama için 512 karakter sınırları[cite: 1].

---

## 🛠️ Kurulum ve Çalıştırma

### Gereksinimler
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* SQL Server LocalDB veya MSSQL Instance[cite: 1]

### Adımlar

1. **Repoyu Klonlayın:**
   ```bash
   git clone [https://github.com/nidadumann11/EtkinlikYonetimSistemi.git](https://github.com/nidadumann11/EtkinlikYonetimSistemi.git)
   cd EtkinlikYonetimSistemi
