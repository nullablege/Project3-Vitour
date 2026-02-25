Bu proje, M&Y Yazılım Eğitim Akademi Danışmanlık bünyesinde düzenlenen ve Murat Yücedağ tarafından verilen .Net Core Full Stack Bootcamp eğitiminin 3. Case çalışması olarak geliştirilmiştir.

# Vitour

Vitour, .NET 8 MVC mimarisi ile geliştirilen, MongoDB tabanlı, modüler yapıda bir tur ve seyahat rezervasyon uygulamasıdır. Projede hem son kullanıcı tarafı (landing/tour/blog sayfaları) hem de içerik ve operasyon yönetimi için kapsamlı bir admin paneli bulunmaktadır.

Bu repo GitHub'da şu adrese publish edilmek üzere hazırlanmıştır:

- https://github.com/nullablege/Project3-Vitour

## Proje Özeti

- Tur listeleme, filtreleme ve detay görüntüleme
- Tur rezervasyon akışı (kapasite kontrolü dahil)
- Yorum toplama ve moderasyon
- Blog listeleme/detay sayfaları
- Çoklu dil desteği (`tr`, `en`) ve localization altyapısı
- Gemini API ile yapay destekli toksisite analizi
- MongoDB ile esnek NoSQL veri modeli
- ViewComponent bazlı modüler ve tekrar kullanılabilir UI mimarisi
- Admin panel üzerinden içerik yönetimi (CRUD)
- İlk kurulumda otomatik seed data üretimi

## Öne Çıkan Teknik Özellikler

### 1. Çoklu Dil Desteği ve Localization

- `RequestLocalizationOptions` ile `en` ve `tr` kültürleri aktif.
- Dil seçimi `CultureController` üzerinden cookie tabanlı çalışır.
- Lokalize metinler `Resources/SharedResource.en.resx` ve `Resources/SharedResource.tr.resx` dosyalarında tutulur.
- Razor tarafında `IStringLocalizer<SharedResource>` kullanımıyla metinler merkezi şekilde yönetilir.
- Header'daki dil seçici ve `culture-switcher.js` ile kullanıcı anlık dil değiştirebilir.

### 2. Gemini ile Yapay Destekli Toksisite Analizi

- Yorum oluşturma/güncelleme akışında içerik Gemini'ye gönderilerek toksisite skoru (0-100) hesaplanır.
- Skora göre otomatik moderasyon uygulanır:
  - `0-30`: `Approved`
  - `31-100`: `Rejected`
- Gemini erişim hatası olursa sistem yorumu kaybetmez; yorum kaydedilir, moderasyon akışı güvenli şekilde devam eder.
- Bu yapı sayesinde manuel moderasyon yükü azalır ve uygunsuz içeriklerin yayına alınması engellenir.

### 3. MongoDB Tabanlı Veri Tasarımı

- Proje NoSQL yaklaşımıyla MongoDB üzerinde çalışır.
- Koleksiyon adları ve bağlantı bilgileri `DatabaseSettingKey` altında yönetilir.
- Uygulama açılışında `SeedData.SeedAsync` ile örnek veriler otomatik yüklenir.
- Tur, kategori, destinasyon, yorum, rezervasyon, blog, sosyal medya, hero slider, kampanya paketi gibi koleksiyonlar ayrı şekilde modellenmiştir.

### 4. ViewComponent ile Modüler Arayüz

Ana sayfa ve ortak alanlar küçük, bağımsız bileşenlere bölünmüştür:

- `HeroSlider`
- `SearchForm`
- `AboutUs`
- `TourPackages`
- `Activities`
- `OfferPackages`
- `CounterStats`
- `Destinations`
- `BrandLogo`
- `Adventure`
- `Testimonial`
- `BannerContact`
- `BannerBlog`
- `Header` / `Footer` / `Offcanvas`

Bu yapı sayesinde:

- Her bölüm tek sorumlulukla geliştirilebilir,
- Bakım maliyeti düşer,
- Yeniden kullanım ve test edilebilirlik artar.

## Katmanlar ve Mimari

Proje katmanları genel olarak şu şekilde kurgulanmıştır:

- **Controllers**: HTTP isteklerini karşılar, akışı yönetir.
- **Services**: İş kuralları ve veri erişimi (MongoDB işlemleri).
- **Dtos**: Veri taşıma nesneleri (Create/Update/Result gibi).
- **Entities**: MongoDB doküman modelleri.
- **ViewModels**: UI odaklı modelleme.
- **ViewComponents**: Sayfa modülleri.
- **Mapping**: AutoMapper profil tanımları.
- **Resources**: Çoklu dil metin kaynakları.
- **SeedData**: İlk veri yükleme ve legacy normalize işlemleri.

## Admin Panel Kapsamı

`AdminController` altında geniş bir içerik yönetim akışı bulunur:

- Tour yönetimi
- Destination yönetimi
- Category bağlantıları
- Blog yönetimi
- Hero slider yönetimi
- Offer package yönetimi
- Activity / Adventure yönetimi
- Review listesi ve state değişimi
- Reservation takibi
- Social media yönetimi
- Dashboard metrikleri

## Kullanılan Teknolojiler

- .NET 8 (ASP.NET Core MVC)
- C#
- MongoDB (`MongoDB.Driver`)
- AutoMapper
- Razor View Engine
- ViewComponent altyapısı
- Localization (`IStringLocalizer`, `.resx`)
- HttpClient ile Gemini API entegrasyonu

## Kurulum

### Gereksinimler

- .NET SDK 8.0+
- MongoDB (local veya remote instance)

### Konfigürasyon

`Vitour/appsettings.json` içinde MongoDB ve Gemini ayarlarını düzenleyin:

- `DatabaseSettingKey:ConnectionString`
- `DatabaseSettingKey:DatabaseName`
- `Gemini:ApiKey`

Önerilen yöntem: API key'i doğrudan dosyada tutmak yerine environment variable kullanmak.

PowerShell örneği:

```powershell
$env:GEMINI_API_KEY="your_real_gemini_api_key"
```

Alternatif olarak .NET configuration binding ile:

```powershell
$env:Gemini__ApiKey="your_real_gemini_api_key"
```

### Uygulamayı Çalıştırma

```powershell
dotnet restore
dotnet build
dotnet run --project Vitour/Vitour.csproj
```

Uygulama başlarken seed data mekanizması örnek kayıtları oluşturur.

## Örnek Proje Yapısı

```text
Vitour/
  Controllers/
  Services/
  Entities/
  Dtos/
  ViewModels/
  ViewComponents/
  Views/
  Resources/
  SeedData/
  Mapping/
  Settings/
  Program.cs
```

## Bootcamp Notu

Bu çalışma bir bootcamp case projesi olduğu için, hem temel hem de ileri seviye full-stack konseptleri tek projede birleştirilmiştir:

- CRUD ve panel yönetimi
- Çoklu dil desteği
- Harici API entegrasyonu
- Domain modelleme
- Modüler UI yaklaşımı
- Seed data ile hızlı başlangıç

## Yayın Öncesi Hazırlık Notu

Repo publish sürecinde yerel geliştirme artefaktları (`.vs`, `*.user` vb.) temizlenmiş, `.gitignore` dosyası eklenmiş ve örnek API key formatına geçilmiştir.
