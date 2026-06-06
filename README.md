# 🧶 Nergizce Tasarımlar - Web Sitesi

El yapımı örgü, bebek yeleği ve nakış ürünleri için hazırlanmış modern ASP.NET Core web sitesi.

---

## 🏗️ Proje Yapısı

```
NergizceTasarimlar/
├── NergizceTasarimlar.Core/         ← Entities, Interfaces
├── NergizceTasarimlar.Data/         ← DbContext, Repositories, Migrations
├── NergizceTasarimlar.Business/     ← Services, DTOs
└── NergizceTasarimlar.Web/          ← ASP.NET Core MVC (Ana uygulama)
```

## ⚙️ Kurulum Adımları

### 1. Bağlantı dizesini ayarla
`NergizceTasarimlar.Web/appsettings.json` dosyasını aç, `DefaultConnection` kısmını kendi SQL Server'ına göre güncelle:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=NergizceTasarimlarDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 2. NuGet paketlerini yükle
Visual Studio'da sağ tık → **Restore NuGet Packages**
veya terminalde:
```
dotnet restore
```

### 3. Migration'ları oluştur ve uygula
**Package Manager Console**'da `NergizceTasarimlar.Data` projesini seç:
```powershell
Add-Migration InitialCreate -Project NergizceTasarimlar.Data -StartupProject NergizceTasarimlar.Web
Update-Database -Project NergizceTasarimlar.Data -StartupProject NergizceTasarimlar.Web
```
veya CLI ile:
```bash
dotnet ef migrations add InitialCreate --project NergizceTasarimlar.Data --startup-project NergizceTasarimlar.Web
dotnet ef database update --project NergizceTasarimlar.Data --startup-project NergizceTasarimlar.Web
```

### 4. Projeyi çalıştır
```bash
cd NergizceTasarimlar.Web
dotnet run
```

---

## 🔐 Admin Paneli

- **URL:** `https://localhost:xxxx/Admin/Account/Login`
- **Kullanıcı:** `admin`
- **Şifre:** `Nergizce2024!`

> ⚠️ İlk girişten sonra **Site Ayarları → Admin** bölümünden şifreyi değiştirin!

---

## 📄 Sayfalar

| Sayfa | URL |
|-------|-----|
| Anasayfa | `/` |
| Ürünler | `/Products` |
| Ürün Detay | `/Products/Detail/{id}` |
| Hakkımda | `/About` |
| İletişim | `/Contact` |
| Gizlilik Pol. | `/Legal/Privacy` |
| KVKK | `/Legal/Kvkk` |
| Kullanım Koşulları | `/Legal/Terms` |
| Çerez Pol. | `/Legal/CookiePolicy` |
| Admin Panel | `/Admin/Dashboard` |

---

## 🎨 Renk Paleti

| Renk | HEX |
|------|-----|
| Ana Pembe | `#E85D8A` |
| Mor | `#9B59B6` |
| Turkuaz | `#3DBDA6` |
| Turuncu | `#F39C12` |
| Arka Plan | `#FFF9F0` |

---

## 🛠️ Kullanılan Teknolojiler

- ASP.NET Core 8 MVC
- Entity Framework Core 8 + MSSQL
- IMemoryCache (önbellekleme)
- Cookie Authentication
- Bootstrap 5.3
- Font Awesome 6.5
- Google Fonts (Nunito, Playfair Display)
- SixLabors.ImageSharp

---

## 📁 Resim Yükleme

Ürün resimleri `wwwroot/images/products/` klasörüne yüklenir.
Kategori resimleri `wwwroot/images/categories/` klasörüne yüklenir.
Site görselleri `wwwroot/images/site/` klasörüne yüklenir.

---

## ✨ Admin Panel Özellikleri

- **Dashboard:** Özet istatistikler, son mesajlar
- **Kategoriler:** Ekle / Düzenle / Sil, renk atama
- **Ürünler:** Çoklu resim yükleme, malzeme & yapılış girişi, öne çıkan işareti
- **Mesajlar:** İletişim formundan gelen mesajları oku / yanıtla
- **Hakkımda:** İçerik & profil fotoğrafı düzenleme
- **Site Ayarları:** Başlık, iletişim bilgileri, sosyal medya linkleri, WhatsApp numarası, SEO
