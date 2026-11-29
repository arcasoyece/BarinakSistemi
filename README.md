# 🐾 Barınak Yönetim ve Sahiplendirme Sistemi

BLM5227 Web Programlama dersi projesi. Barınakların sahiplendirilecek hayvanları ilan ettiği, kullanıcıların bu hayvanlara sahiplenme başvurusu yaptığı ve bir yöneticinin sistemi denetlediği küçük ölçekli bir içerik yönetim sistemi.

- **Teknoloji:** ASP.NET Core 8 MVC, Entity Framework Core 8 (Database First), SQL Server LocalDB, Bootstrap 5, jQuery, AJAX
- **Roller:** Admin (Yönetici), Barınak, Kullanıcı
- **Ayrıntılı anlatım:** [ANLATIM.md](ANLATIM.md) (mimari, veritabanı, iş kuralları, demo senaryosu, olası sorular)

---

## Veritabanı ER Diyagramı

6 tablo: **Rol, Kullanici, Tur, Hayvan, Basvuru, Favori**. PK = birincil anahtar, FK = yabancı anahtar, UK = benzersiz (unique).

![ER Diyagramı](docs/ER_Diyagrami.png)

- **Rol 1–N Kullanici**, **Tur 1–N Hayvan**, **Kullanici (barınak) 1–N Hayvan**
- **Kullanici N–N Hayvan**: `Basvuru` ve `Favori` ara tabloları üzerinden (her ikisinde de aynı çift bir kez olabilir)

Ayrıntılı açıklama: [ANLATIM.md → Veritabanı tasarımı](ANLATIM.md#5-veritabanı-tasarımı)

---

## Kurulum (Windows, adım adım)

### 1. Gerekli programları kurun (bir kez)

| Program | Ne işe yarar | Nereden |
|---|---|---|
| **.NET 8 SDK** | C# kodunu derleyip çalıştırır | https://dotnet.microsoft.com/download/dotnet/8.0 → "SDK x64" |
| **SQL Server Express** (LocalDB seçeneğiyle) | Veritabanı sunucusu | https://www.microsoft.com/sql-server/sql-server-downloads → "Express" → kurulumda **Download Media → LocalDB** seçin |
| **VS Code** + eklentiler: **C# Dev Kit**, **SQL Server (mssql)** | Kod düzenleme ve SQL çalıştırma | VS Code Extensions sekmesi |

Alternatif olarak **Visual Studio 2022 Community** kurarsanız (iş yükü: *ASP.NET and web development*) LocalDB onunla birlikte gelir.

LocalDB'nin kurulduğunu kontrol etmek için PowerShell'de:
```powershell
sqllocaldb info
```
Listede `MSSQLLocalDB` görünmeli.

### 2. Veritabanını oluşturun (Database First'ün 1. adımı)

1. VS Code'da `Veritabani/BarinakDB.sql` dosyasını açın.
2. Sağ üstteki **▶ Execute Query** butonuna basın (veya `Ctrl+Shift+E`).
3. Bağlantı sorulursa: Server = `(localdb)\MSSQLLocalDB`, Authentication = **Windows Authentication**.
4. Sonunda tablo başına kayıt sayılarını gösteren bir sonuç çıkmalı (Rol 3, Kullanici 5, Tur 4, Hayvan 6, Basvuru 4, Favori 3).

> SSMS kullanıyorsanız aynı sunucuya bağlanıp dosyayı açın ve **F5**'e basın.

### 3. Uygulamayı çalıştırın

Proje klasöründe terminal açın:
```powershell
dotnet restore     # NuGet paketlerini indirir (EF Core)
dotnet run         # Uygulamayı başlatır
```
Terminalde yazan adresi (örn. `https://localhost:7xxx` veya `http://localhost:5xxx`) tarayıcıda açın.

### 4. Demo hesapları

| Rol | E-posta | Şifre |
|---|---|---|
| Yönetici | admin@barinak.com | Admin123! |
| Barınak (onaylı) | pati@barinak.com | Sifre123! |
| Barınak (onay bekliyor) | dostlar@barinak.com | Sifre123! |
| Kullanıcı | ayse@mail.com | Sifre123! |
| Kullanıcı | mehmet@mail.com | Sifre123! |

---

## Database First: Modeller nasıl üretildi?

Hocanın şartı: **önce veritabanı tasarımı, sonra EF ile model oluşturma (Code First değil).** Bu projede `Models/` ve `Data/BarinakDbContext.cs` dosyaları, veritabanı oluşturulduktan sonra şu komutla **otomatik** üretildi:

**Terminal (dotnet CLI):**
```powershell
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef dbcontext scaffold "Server=(localdb)\MSSQLLocalDB;Database=BarinakDB;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models --context-dir Data --context BarinakDbContext --no-onconfiguring --force
```

**Visual Studio (Package Manager Console):**
```powershell
Scaffold-DbContext "Server=(localdb)\MSSQLLocalDB;Database=BarinakDB;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -ContextDir Data -Context BarinakDbContext -NoOnConfiguring -Force
```

| Parametre | Anlamı |
|---|---|
| `--output-dir Models` | Tablo sınıflarını Models klasörüne yaz |
| `--context-dir Data` / `--context BarinakDbContext` | DbContext'i Data klasörüne bu isimle yaz |
| `--no-onconfiguring` | Bağlantı cümlesini koda gömme (appsettings.json'da duruyor) |
| `--force` | Var olan dosyaların üzerine yaz |

> **Not:** Veritabanında bir değişiklik yaparsanız (yeni sütun gibi) önce SQL'de değiştirip sonra bu komutu tekrar çalıştırırsınız. Komut tekrar çalıştırılırsa dosyalardaki açıklama yorumları silinir ve kısıt (constraint) isimleri SQL Server'ın verdiği adlarla değişebilir; kodun çalışmasını etkilemez.

---

## GitHub'a yükleme

```powershell
git init
git add .
git commit -m "Barınak Yönetim ve Sahiplendirme Sistemi"
git branch -M main
git remote add origin https://github.com/KULLANICI_ADINIZ/BarinakSistemi.git
git push -u origin main
```
(Önce github.com'da boş bir `BarinakSistemi` deposu oluşturun.) Link rapora eklenecek.

---

## Klasör yapısı

```
BarinakSistemi/
├── Veritabani/BarinakDB.sql   → Veritabanı tasarımı + örnek veriler (İLK BU ÇALIŞTIRILIR)
├── Models/                    → Scaffold ile üretilen tablo sınıfları (Model)
├── Data/BarinakDbContext.cs   → Veritabanı bağlantı köprüsü (scaffold ile üretildi)
├── ViewModels/                → Formlara özel veri sınıfları (doğrulama kuralları burada)
├── Controllers/               → İstekleri karşılayan sınıflar (Controller)
├── Views/                     → HTML sayfaları (View, Razor)
├── Helpers/                   → Sabitler ve küçük yardımcı metotlar
├── wwwroot/css, wwwroot/js    → Stil ve JavaScript (jQuery/AJAX) dosyaları
├── Program.cs                 → Başlangıç ayarları (veritabanı, giriş sistemi)
└── appsettings.json           → Bağlantı cümlesi
```

## Sık karşılaşılan sorunlar

| Hata | Çözüm |
|---|---|
| `Cannot open database "BarinakDB"` | 2. adımdaki SQL scripti çalıştırılmamış. |
| `A network-related or instance-specific error` | LocalDB kurulu değil veya adı farklı. `sqllocaldb info` ile kontrol edin; farklıysa `appsettings.json`'daki sunucu adını değiştirin. |
| Tarayıcı "bağlantınız gizli değil" diyor | Bir kez `dotnet dev-certs https --trust` çalıştırın. |
| Sayfa tasarımsız görünüyor | Bootstrap ve jQuery internetten (CDN) yükleniyor; internet bağlantısını kontrol edin. |
