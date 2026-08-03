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
* **ORM / Veritabanı Erişimi:** Entity Framework Core (Code-First Yaklaşımı)
* **Veritabanı:** MS SQL Server
* **Mimari Yaklaşım:** Monolithic (Tek Katmanlı), ViewComponent tabanlı render mimarisi
* **Güvenlik:** Cookie Authentication (Kimlik Doğrulama) & Authorization (Yetkilendirme)

### Frontend & UI
* **CSS Frameworks:** Tailwind CSS (Modern Glassmorphism tasarım dili) & Bootstrap (Admin Paneli için)
* **JavaScript:** Vanilla JS, Fetch API (AJAX asenkron istekler)
* **Eklentiler (UI):** SweetAlert2 (Kullanıcı dostu asenkron popuplar)

---

## ✨ Öne Çıkan Özellikler ve Geliştirmeler

### 1. Dinamik ViewComponent Mimarisi (Single-Page Frontend)
Ön yüz, statik HTML sayfalarından değil; `DefaultController` üzerinden çağrılan **ViewComponent**'lerden oluşur. Hakkımda, Beceriler, Eğitim, Deneyimler, Hizmetler ve Projeler gibi tüm bölümler ayrı birer komponent olarak geliştirilmiş ve veritabanından anlık olarak beslenmektedir.

### 2. Kapsamlı Admin Paneli ve Dashboard
Hazır bir şablon yerine tamamen özelleştirilmiş bir Admin Login ve Kontrol Paneli kurgulanmıştır.
* **Dashboard İstatistikleri:** Sistemdeki toplam proje, toplam okunan/okunmayan mesaj, yetenek ve teknoloji sayılarının anlık (LINQ sorguları ile) görüntülendiği istatistik modülü.
* **Tam CRUD İşlemleri:** Sisteme ait toplam **14 farklı veritabanı tablosu (Entity)** için uçtan uca Ekleme, Silme, Güncelleme ve Listeleme işlemleri (Controller ve View mimarisi).

### 3. Çoka-Çok (Many-to-Many) Veritabanı İlişkileri
Projeler (`Project`) ve Yazılım Teknolojileri (`TechStack`) tabloları arasında çoka-çok ilişki kurularak `ProjectTechStack` ara tablosu (*Junction Table*) oluşturulmuştur. 
* Bu sayede her proje, geliştirilirken kullanılan birden fazla teknoloji etiketi ile (Örn: C#, ASP.NET Core, SQL) detay sayfasında listelenir.
* Ayrıca her projenin birden fazla görseli olabilmesi için `ProjectImage` ilişkisi (*One-to-Many*) kurgulanmış ve özel bir **Proje Galerisi** yönetimi sağlanmıştır.

### 4. Asenkron Mesaj Yönetimi (SweetAlert2 & AJAX)
Ziyaretçilerden gelen mesajlar (`UserMessage`) Admin panelinde listelenir:
* Gelen mesajı okumak için tıklandığında sayfa yenilenmeden SweetAlert2 ile şık bir modal (popup) açılır.
* Popup açıldığı saniye, arka planda Fetch API (AJAX) ile Controller'a bir `[HttpGet]` isteği fırlatılır ve mesaj veritabanında anında **"Okundu"** olarak işaretlenir.
* Sistem, mesajları "Tümü", "Sadece Okunanlar" ve "Sadece Okunmayanlar" olmak üzere GET parametreleri üzerinden dinamik filtrelemeye olanak tanır.

### 5. Koşullu (Conditional) Render Mantığı
Kullanıcı deneyimini (UX) korumak adına, veritabanında "Canlı Site Linki" veya "Proje Görseli" bulunmayan projelerde, butonların ve resim kapsayıcılarının HTML (Razor) tarafında `if-else` bloklarıyla gizlenmesi sağlanmıştır.

---

## 🗄️ Veritabanı Tabloları (Entities)

Uygulama arka planda güçlü bir veri şemasına sahiptir:

| Tablo Adı | Açıklama |
| :--- | :--- |
| **About** | Hakkımda yazısı ve ana profil görseli. |
| **Admin** | Sisteme giriş yetkisi olan kullanıcıların bilgileri. |
| **Banner** | Sitenin Hero (Karşılama) bölümündeki başlık ve alt metinler. |
| **ContactInfo** | Adres, e-posta, telefon ve harita koordinatları. |
| **Education & Experience** | Eğitim ve İş deneyimi kronolojisi. |
| **Project & ProjectImage** | Proje detayları (Canlı link, GitHub linki) ve projeye ait galeri görselleri. |
| **TechStack & ProjectTechStack** | Kullanılan teknolojiler ve bu teknolojilerin projelere bağlanması. |
| **Service & Skill** | Sunulan hizmetler ve yetenek çubukları. |
| **Testimonial** | Müşteri/Yönetici referansları. |
| **UserMessage** | İletişim formundan gelen okunmuş/okunmamış ziyaretçi mesajları. |

---

## 🚀 Projeyi Çalıştırma

1. **Projeyi klonlayın:**
   `git clone https://github.com/kullanici-adiniz/proje-adi.git`

2. **Veritabanı bağlantısını düzenleyin:**
   `appsettings.json` içerisindeki `ConnectionStrings` alanını kendi yerel SQL Server bilgilerinize göre güncelleyin.

3. **Veritabanını oluşturun:**
   Package Manager Console (PMC) üzerinden `Update-Database` komutunu çalıştırarak Code-First tablolarınızı oluşturun.

4. **Projeyi başlatın:**
   Visual Studio üzerinden `F5` tuşu ile veya IIS Express / Kestrel seçeneğiyle projeyi çalıştırın.
