# 🌐 MYAcademy_Portfolio — Kişisel Portfolyo ve Yönetim Paneli

**MYAcademy_Portfolio**, ASP.NET Core MVC (**net9.0**) mimarisiyle geliştirilmiş, vitrin ve yönetim paneli içeriklerinin veritabanı üzerinden yönetilebildiği dinamik bir kişisel portfolyo uygulamasıdır.

M&Y Yazılım Eğitim Akademi **12. Dönem Akşam Grubu** kapsamında geliştirilen bu proje; statik bir portfolyo arayüzünü Entity Framework Core ve SQL Server destekli, modüler bir yapıya dönüştürmeyi hedefler.


## 🛠️ Kullanılan Teknolojiler

| Katman | Teknoloji |
|--------|-----------|
| Backend | C#, ASP.NET Core MVC (.NET 9) |
| Veri Erişimi | Entity Framework Core (Code First), LINQ |
| Veritabanı | Microsoft SQL Server |
| Arayüz | HTML5, CSS3, JavaScript, Bootstrap 5.3, Bootstrap Icons |
| Bildirimler | SweetAlert2, Bootstrap Modal |
| Mimari | MVC, View Component, ViewModel |

---

## ✨ Özellikler

### 🌍 Portfolyo (Kullanıcı Arayüzü)
- **Dinamik içerik:** Ad, unvan, tanıtım metni, profil görseli ve sosyal bağlantılar veritabanından gelir.
- **Bölümler:** Hakkımda, Eğitim, Deneyimler, Yetenekler, Projeler, Sertifikalar ve İletişim.
- **Zaman çizelgesi:** Eğitim ve deneyim kartları sırayla sola ve sağa dizilir. Pasif kayıtlar sitede görünmez.
- **Kategori filtresi:** Proje kategorileri veritabanından üretilir, tıklanan kategoriye göre projeler filtrelenir.
- **İletişim formu:** Gönderilen mesajlar sunucu tarafında doğrulanır ve veritabanına kaydedilir.
- **CV İndir:** Sunucudaki PDF dosyası tek tıkla indirilir.
- **Gezinme:** Menü bağlantıları ilgili bölümlere kayar, aktif bölüm menüde işaretlenir.

### 🔐 Yönetim Paneli
- **İçerik yönetimi (CRUD):** Hakkımda, Eğitim, Deneyim, Yetenek, Kategori ve Proje modülleri.
- **Aktif/Pasif durumu:** Tablolarda renkli etiketle gösterilir, tek tıkla değiştirilir.
- **Proje yönetimi:**
  - Kategoriler veritabanından gelen bir dropdown ile seçilir.
  - Kapak görseli `IFormFile` ile yüklenir (tür ve boyut kontrolü, benzersiz dosya adı, `wwwroot` altında saklama).
  - Görsel değiştirildiğinde ya da proje silindiğinde eski dosya diskten temizlenir.
  - Proje adı veya kategoriye göre arama yapılabilir.
- **Gelen kutusu:**
  - Okundu/okunmadı durumu ve okunmamış mesaj sayısı
  - Gönderen, e-posta veya konuya göre arama
  - Durum filtresi ve tarihe göre sıralama
  - Mesaj detayı Bootstrap Modal ile açılır, mesaj açılınca otomatik olarak "okundu" işaretlenir (AJAX)
  - Mesaj içeriği düzenlenemez, sadece okunabilir veya silinebilir
- **Dashboard:**
  - Proje, aktif proje, kategori, yetenek, deneyim, eğitim, mesaj ve okunmamış mesaj sayıları
  - Son 5 mesaj (tıklanınca ilgili mesajın detayı açılır)
  - Son 3 proje (düzenleme ekranına bağlantı)
  - Kategori bazında proje sayısı özeti
  - Hızlı işlem kısayolları
---

## 🧩 Uygulanan Teknikler

| Teknik | Kullanıldığı Yer |
|--------|------------------|
| Bire-çok ilişki (FK + Navigation Property) | Category ↔ Project |
| Include | Proje listeleri ve Dashboard'da kategori adının getirilmesi |
| SelectList / asp-items | Proje ekleme ve güncelleme formundaki kategori dropdown'u |
| Where, Count, OrderByDescending, Take | Arama, filtreleme, sayaçlar, son mesaj ve projeler |
| GroupBy | Dashboard'daki kategori bazında proje sayısı |
| Data Annotations | Required, StringLength, Range, EmailAddress, Url |
| ModelState.IsValid | Tüm formlarda sunucu tarafı doğrulama |
| View Component | Ana sayfa bölümleri ve admin layout parçaları |
| ViewModel | DashboardViewModel ile istatistik ve listelerin tek modelde taşınması |
| TempData | Yönlendirme sonrası işlem bildirimleri |
| IFormFile | Proje görseli ve CV yükleme |

---

## 📸 Ekran Görüntüleri

### 🌍 Portfolyo (Kullanıcı Arayüzü)
| **Anasayfa** | **Hakkımda** |
|:------------:|:------------:|
| <img src="MYAcademy_Portfolio/screenshots/Anasayfa.png" width="100%" alt="Anasayfa"> | <img src="MYAcademy_Portfolio/screenshots/Hakkimda.png" width="100%" alt="Hakkımda"> |
| *Dinamik tanıtım ve bağlantılar* | *Veritabanından gelen biyografi* |

| **Eğitim Hayatım** | **Deneyimlerim** |
|:------------------:|:----------------:|
| <img src="MYAcademy_Portfolio/screenshots/Egitim_Hayatim.png" width="100%" alt="Eğitim Hayatım"> | <img src="MYAcademy_Portfolio/screenshots/Deneyimlerim.png" width="100%" alt="Deneyimlerim"> |
| *Zaman çizelgesi eğitim kayıtları* | *Zaman çizelgesi deneyim kayıtları* |

| **Yeteneklerim** | **İletişim** |
|:----------------:|:------------:|
| <img src="MYAcademy_Portfolio/screenshots/Yeteneklerim.png" width="100%" alt="Yeteneklerim"> | <img src="MYAcademy_Portfolio/screenshots/iletisim.png" width="100%" alt="İletişim"> |
| *Gruplanmış yetenek kartları* | *İletişim Bilgileri ve Mesaj Formu* |

| **Projelerim** | **Projelerim 2** |
|:--------------:|:----------------:|
| <img src="MYAcademy_Portfolio/screenshots/Projelerim.png" width="100%" alt="Projelerim"> | <img src="MYAcademy_Portfolio/screenshots/Projelerim_2.png" width="100%" alt="Projelerim 2"> |
| *Tüm proje kartları* | *Kategori görünümü ve ek kayıtlar* |

### 🔐 Yönetim Paneli
| **Dashboard 1** | **Dashboard 2** |
|:---------------:|:---------------:|
| <img src="MYAcademy_Portfolio/screenshots/Admin_Dashboard_1.png" width="100%" alt="Admin Dashboard 1"> | <img src="MYAcademy_Portfolio/screenshots/Admin_Dashboard_2.png" width="100%" alt="Admin Dashboard 2"> |
| *İstatistik kartları* | *Grafikler ve özet görünüm* |

| **Mesajlar** | **Mesajlar Oku** |
|:------------:|:----------------:|
| <img src="MYAcademy_Portfolio/screenshots/Admin_Mesajlar.png" width="100%" alt="Admin Mesajlar"> | <img src="MYAcademy_Portfolio/screenshots/Admin_Mesajlar_Oku.png" width="100%" alt="Admin Mesajlar Oku"> |
| *Filtre ve okundu/okunmadı durumu* | *Mesaj detayı görüntüleme* |

| **Projeler** | **Yeni Projeler** |
|:------------:|:-----------------:|
| <img src="MYAcademy_Portfolio/screenshots/Admin_Projeler.png" width="100%" alt="Admin Projeler"> | <img src="MYAcademy_Portfolio/screenshots/Admin_YeniProjeler.png" width="100%" alt="Admin Yeni Projeler"> |
| *Proje listesi* | *Proje ekleme formu* |

| **Yetenekler** | **Yeni Yetenekler** |
|:--------------:|:-------------------:|
| <img src="MYAcademy_Portfolio/screenshots/Admin_Yetenekler.png" width="100%" alt="Admin Yetenekler"> | <img src="MYAcademy_Portfolio/screenshots/Admin_YeniYetenekler.png" width="100%" alt="Admin Yeni Yetenekler"> |
| *Yetenek listesi* | *Yetenek ekleme formu* |

| **Deneyimler** | **Yeni Deneyim** |
|:--------------:|:----------------:|
| <img src="MYAcademy_Portfolio/screenshots/Admin_Deneyimler.png" width="100%" alt="Admin Deneyimler"> | <img src="MYAcademy_Portfolio/screenshots/Admin_YeniDeneyimler.png" width="100%" alt="Admin Yeni Deneyim"> |
| *Deneyim listesi* | *Deneyim ekleme formu* |

| **Eğitim** | **Yeni Eğitim** |
|:----------:|:---------------:|
| <img src="MYAcademy_Portfolio/screenshots/Admin_Egitim.png" width="100%" alt="Admin Eğitim"> | <img src="MYAcademy_Portfolio/screenshots/Admin_YeniEgitim.png" width="100%" alt="Admin Yeni Eğitim"> |
| *Eğitim listesi* | *Eğitim ekleme formu* |

| **Hakkımda** |
|:------------:|
| <img src="MYAcademy_Portfolio/screenshots/Admin_Hakkimda.png" width="100%" alt="Admin Hakkımda"> |
| *Hakkımda yönetimi* |

---

## 📂 Proje Yapısı

```bash
MYAcademy_Portfolio/
├── 📁 Areas/
│   └── 📁 Admin/
│       ├── 📁 Controllers/       # Admin modül controller'ları
│       ├── 📁 Models/            # Admin ViewModel'leri
│       ├── 📁 ViewComponents/    # Panel bileşenleri
│       └── 📁 Views/
│           ├── About/
│           ├── AdminLayout/
│           ├── Category/
│           ├── Dashboard/
│           ├── Education/
│           ├── Experience/
│           ├── Message/
│           ├── Project/
│           ├── Shared/
│           └── Skill/
├── 📁 Context/                   # DbContext sınıfı
├── 📁 Controllers/               # Vitrin ve iletişim controller'ları
├── 📁 Entities/                  # Veritabanı entity modelleri
├── 📁 Migrations/                # EF Core migration dosyaları
├── 📁 Models/                    # Uygulama modelleri
├── 📁 ViewComponents/            # Ana sayfa ViewComponent'leri
├── 📁 Views/                     # Vitrin Razor view'ları
├── 📁 wwwroot/                   # Statik dosyalar ve görseller
├── 📄 Program.cs
└── 📄 appsettings.json
```

---

## 🙏 Teşekkürler

Bu süreçteki rehberliği için **Murat Yücedağ** hocama ve **M&Y Yazılım Eğitim Akademi** ekibine teşekkür ederim.

<div align="center">

**MYAcademy_Portfolio** — Ömer Can Gökkaya

GitHub: [mrcngkky](https://github.com/mrcngkky) · E-posta: mrcngkky@gmail.com

</div>
