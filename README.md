# 🚀 MyAcademy Portfolio Project

[![.NET Core](https://img.shields.io/badge/.NET%20Core-8.0-512BD4?style=flat&logo=dotnet)](https://dotnet.microsoft.com/)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-8.0-512BD4?style=flat&logo=dotnet)](https://learn.microsoft.com/ef/core/)
[![Tailwind CSS](https://img.shields.io/badge/Tailwind_CSS-3.0-06B6D4?style=flat&logo=tailwindcss)](https://tailwindcss.com/)
[![MSSQL](https://img.shields.io/badge/Database-MS%20SQL%20Server-CC292B?style=flat&logo=microsoftsqlserver)](https://www.microsoft.com/sql-server)

Bu proje, **ASP.NET Core 8.0 MVC** kullanılarak geliştirilmiş, tek katmanlı (**Monolithic**) mimariye sahip, dinamik ve tam kapsamlı bir kişisel portfolyo web uygulamasıdır. Proje; hem dışarıya açık modern bir ön yüz (*Single-Page UI*) hem de tüm içeriklerin yönetilebildiği güçlü bir **Admin Kontrol Paneli** (*Dashboard*) içermektedir.

---

## 🛠️ Kullanılan Teknolojiler (Tech Stack)

### Backend
* **Framework:** ASP.NET Core 8.0 MVC
* **ORM / Veritabanı Erişimi:** Entity Framework Core (Code-First)
* **Veritabanı:** MS SQL Server
* **Mimari Yaklaşım:** Monolithic (Tek Katmanlı), ViewComponent tabanlı render mimarisi
* **Güvenlik:** Cookie Authentication (Kimlik Doğrulama) & Authorization (Yetkilendirme)

### Frontend & UI
* **CSS Frameworks:** Tailwind CSS (Modern Glassmorphism tasarım dili) & Bootstrap (Admin Paneli)
* **JavaScript:** Vanilla JS, Fetch API (AJAX asenkron istekler)
* **Eklentiler:** SweetAlert2 (Kullanıcı dostu asenkron popuplar)

---

## ✨ Öne Çıkan Özellikler ve Mimarisi

### 1. Dinamik ViewComponent Mimarisi (Single-Page Frontend)
Ön yüz, statik HTML sayfalarından değil; `DefaultController` üzerinden çağrılan **ViewComponent**'lerden oluşur. Hakkımda, Beceriler, Eğitim, Deneyimler, Hizmetler ve Projeler gibi tüm bölümler ayrı birer komponent olarak geliştirilmiş ve veritabanından anlık olarak beslenmektedir.

### 2. Kapsamlı Admin Paneli ve Dashboard
Hazır bir şablon yerine tamamen özelleştirilmiş bir Admin Login ve Kontrol Paneli kurgulanmıştır.
* **Dashboard İstatistikleri:** Sistemdeki toplam proje, toplam okunan/okunmayan mesaj, yetenek ve teknoloji sayılarının anlık LINQ sorguları ile görüntülendiği istatistik modülü.
* **Tam CRUD İşlemleri:** Sisteme ait toplam **14 farklı veritabanı tablosu (Entity)** için uçtan uca Ekleme, Silme, Güncelleme ve Listeleme işlemleri.

### 3. Çoka-Çok (Many-to-Many) Veritabanı İlişkileri
Projeler (`Project`) ve Yazılım Teknolojileri (`TechStack`) tabloları arasında çoka-çok ilişki kurularak `ProjectTechStack` ara tablosu (*Junction Table*) oluşturulmuştur. 
* Her proje, geliştirilirken kullanılan birden fazla teknoloji etiketi ile (Örn: C#, ASP.NET Core, SQL) detay sayfasında listelenir.
* Projelerin birden fazla görseli olabilmesi için `ProjectImage` ilişkisi (*One-to-Many*) kurgulanmış ve özel bir **Proje Galerisi** yönetimi sağlanmıştır.

### 4. Asenkron Mesaj Yönetimi (SweetAlert2 & AJAX)
Ziyaretçilerden gelen mesajlar (`UserMessage`) Admin panelinde listelenir:
* Gelen mesajı okumak için tıklandığında sayfa yenilenmeden SweetAlert2 ile şık bir modal (popup) açılır.
* Popup açıldığı anda arka planda Fetch API (AJAX) ile Controller'a bir `[HttpGet]` isteği gönderilir ve mesaj veritabanında anında **"Okundu"** olarak işaretlenir.
* Mesajlar "Tümü", "Sadece Okunanlar" ve "Sadece Okunmayanlar" olmak üzere GET parametreleri üzerinden dinamik olarak filtrelenebilir.

### 5. Koşullu (Conditional) Render Mantığı
Kullanıcı deneyimini (UX) korumak adına, veritabanında "Canlı Site Linki" veya "Proje Görseli" bulunmayan projelerde, ilgili butonlar ve resim kapsayıcıları HTML (Razor) tarafında `if-else` bloklarıyla dinamik olarak gizlenmektedir.

---

## 🗄️ Veritabanı Tabloları (Entities)

Uygulama arka planda güçlü bir veri şemasına sahiptir:

| Tablo Name | Açıklama |
| :--- | :--- |
| **About** | Hakkımda yazısı ve ana profil görseli. |
| **Admin** | Sisteme giriş yetkisi olan kullanıcı bilgileri. |
| **Banner** | Hero (Karşılama) bölümündeki başlık ve alt metinler. |
| **ContactInfo** | Adres, e-posta, telefon ve harita koordinatları. |
| **Education & Experience** | Eğitim ve İş deneyimi kronolojisi. |
| **Project & ProjectImage** | Proje detayları (Canlı link, GitHub linki) ve galeri görselleri. |
| **TechStack & ProjectTechStack** | Teknolojiler ve projelerle olan ilişkileri. |
| **Service & Skill** | Sunulan hizmetler ve yetenek yüzdeleri. |
| **Testimonial** | Müşteri/Yönetici referansları. |
| **UserMessage** | İletişim formundan gelen ziyaretçi mesajları. |

---

## 🚀 Projeyi Yerelde Çalıştırma

1. Projeyi bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/kullanici-adiniz/proje-adi.git](https://github.com/kullanici-adiniz/proje-adi.git)
   appsettings.json içerisindeki SQL Server bağlantı dizesini (ConnectionStrings) kendi yerel veritabanınıza göre güncelleyin:

2. Veritabanı Bağlantısını Düzenleyin:
appsettings.json dosyası içerisindeki SQL Server bağlantı dizesini (ConnectionStrings) kendi yerel veritabanınıza göre güncelleyin:
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=MyAcademyPortfolioDb;Trusted_Connection=True;TrustServerCertificate=True;"
}

3. Veritabanını Oluşturun:
Visual Studio içerisinde Package Manager Console (PMC) penceresini açın ve aşağıdaki komutu çalıştırarak Code-First tablolarınızı oluşturun:
4. Update-Database
Uygulamayı Başlatın: Projeyi IIS Express veya Kestrel üzerinden derleyip çalıştırabilirsiniz (ctrl+shift+w ile de çalıştırabilirsiniz)
