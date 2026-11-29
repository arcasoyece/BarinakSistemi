# Barınak Yönetim ve Sahiplendirme Sistemi — Proje Anlatımı

Bu doküman projeyi hiç bilmeyen birinin baştan sona anlayabilmesi ve demoda/sözlü sınavda gelen sorulara cevap verebilmesi için yazıldı. Her başlık **ne yaptık → neden yaptık → nasıl yaptık** sırasıyla ilerler.

---

## 1. Senaryo (Proje ne yapıyor?)

Barınaklardaki hayvanların yeni sahiplerine kavuşmasını kolaylaştıran bir web sistemi.

1. **Barınak** sisteme kayıt olur. Yönetici onaylayana kadar ilan açamaz.
2. **Yönetici (Admin)** barınağı onaylar.
3. Barınak sahiplendirilecek hayvanları (ad, tür, yaş, cinsiyet, şehir, açıklama, fotoğraf) ilan olarak ekler.
4. **Kullanıcı** hayvanları listeler, sayfa yenilenmeden filtreler, beğendiklerini favoriye ekler.
5. Kullanıcı bir hayvana kendini anlatan bir mesajla **sahiplenme başvurusu** yapar.
6. Barınak gelen başvuruları görür, birini **onaylar** veya **reddeder**.
7. Bir başvuru onaylanınca hayvan otomatik olarak **"Sahiplendirildi"** olur, aynı hayvana yapılan diğer bekleyen başvurular otomatik **reddedilir**.
8. Kullanıcı "Başvurularım" sayfasından sonucu görür; onaylandıysa barınağın telefonu gösterilir.

---

## 2. Hocanın gereksinimleri nerede karşılandı?

| # | Gereksinim | Projede nerede / nasıl |
|---|---|---|
| 1 | MVC tasarım kalıbı | `Models/` (veri), `Views/` (sayfalar), `Controllers/` (mantık) klasörleri. Bkz. bölüm 6. |
| 2 | MVC framework | ASP.NET Core 8 MVC |
| 3 | Template / Bootstrap | Bootstrap 5 + Bootstrap Icons, kendi renklerimiz `wwwroot/css/site.css` |
| 4 | Login, Register sayfaları | `HesapController` → `Giris`, `Kayit`, `Cikis` |
| 5 | Veritabanı + CRUD | SQL Server, 6 tablo. CRUD örnekleri bölüm 9'da tablo halinde. |
| 6 | **Önce DB tasarımı, sonra model (Code First DEĞİL)** | `Veritabani/BarinakDB.sql` ile veritabanı oluşturuldu, sonra `Scaffold-DbContext` ile `Models/` üretildi. **Projede hiç Migration yok.** |
| 7 | JavaScript DOM, jQuery, AJAX | 9 AJAX senaryosu + çok sayıda DOM işlemi. Bkz. bölüm 10. |
| 8 | SPA (isteğe bağlı) | Kullanılmadı (zorunlu değil). |
| 9 | Authentication & Authorization, yetkisiz erişim yok | Cookie tabanlı giriş + `[Authorize(Roles=...)]` + sahiplik kontrolleri. Bkz. bölüm 8. |
| Ek | En az 3 rol | Admin, Barınak, Kullanıcı |
| Ek | Her controller tek konuyla ilgili | `HayvanController` sadece hayvan, `BasvuruController` sadece başvuru, `TurController` sadece tür... Bkz. bölüm 7. |

---

## 3. Roller ve yetkileri

| İşlem | Ziyaretçi | Kullanıcı | Barınak | Admin |
|---|:-:|:-:|:-:|:-:|
| Ana sayfa, hayvan listesi, detay | ✅ | ✅ | ✅ | ✅ |
| Favoriye ekle/çıkar, Favorilerim | | ✅ | | |
| Sahiplenme başvurusu yap / iptal et | | ✅ | | |
| Hayvan ilanı ekle / düzenle (sadece **kendi** ilanı) | | | ✅ (onaylıysa) | |
| Hayvan ilanı sil | | | ✅ (kendi, sahiplendirilmemiş) | ✅ (her ilan) |
| Gelen başvuruları onayla/reddet (sadece **kendi** hayvanları) | | | ✅ | |
| İstatistik paneli | | | | ✅ |
| Barınak onaylama, hesap askıya alma | | | | ✅ |
| Tür ekle/düzenle/sil | | | | ✅ |
| Tüm ilanları denetleme | | | | ✅ |

**Adminin rolü:** Hayvanlarla doğrudan uğraşmaz; sistemi düzenler ve denetler. Barınakları onaylar (sahte barınak ilan açamasın), sorunlu hesapları askıya alır, tür listesini yönetir, uygunsuz ilanları kaldırır, istatistikleri izler.

---

## 4. İş kuralları

İş kuralı = sistemin "doğru" çalışması için uyması gereken kurallar. Her biri hem kodda hem (mümkünse) veritabanında uygulanıyor.

| # | Kural | Kodda nerede | Veritabanında |
|---|---|---|---|
| 1 | Barınak hesabı admin onayı olmadan ilan açamaz | `HayvanController.Ekle` → `BarinakOnayliMi()` | `Kullanici.Onayli` sütunu |
| 2 | Kayıt formundan Admin hesabı açılamaz | `HesapController.Kayit` | — |
| 3 | Askıya alınan (pasif) hesap giriş yapamaz | `HesapController.Giris` | `Kullanici.Aktif` |
| 4 | Barınak sadece **kendi** hayvanını düzenler/siler | `HayvanController.Duzenle/Sil` | — |
| 5 | Sahiplendirilmiş hayvanın kaydı barınak tarafından silinemez | `HayvanController.Sil` | — |
| 6 | Sadece "Sahiplendirilebilir" hayvana başvuru yapılır | `BasvuruController.Yap` | `CK_Hayvan_Durum` |
| 7 | Bir kullanıcı aynı hayvana **bir kez** başvurur | `BasvuruController.Yap` | `UQ_Basvuru_Hayvan_Kullanici` |
| 8 | Başvuru mesajı 20–500 karakter | `BasvuruFormViewModel` | `NVARCHAR(500)` |
| 9 | Kullanıcı sadece **beklemedeki kendi** başvurusunu iptal eder | `BasvuruController.IptalEt` | — |
| 10 | Barınak sadece **kendi hayvanlarına** gelen başvurulara karar verir | `BasvuruController.DurumGuncelle` | — |
| 11 | Başvuru onaylanınca hayvan "Sahiplendirildi" olur, diğer bekleyenler otomatik reddedilir | `BasvuruController.DurumGuncelle` | — |
| 12 | İçinde hayvan olan tür silinemez | `TurController.Sil` | `FK_Hayvan_Tur` (cascade yok) |
| 13 | Aynı isimde iki tür / aynı e-postayla iki hesap olamaz | `TurController`, `HesapController` | `UNIQUE` kısıtları |
| 14 | Admin kendi hesabını askıya alamaz | `KullaniciController.AktiflikDegistir` | — |
| 15 | Hayvan silinince başvuruları ve favorileri de silinir | — | `ON DELETE CASCADE` |

---

## 5. Veritabanı tasarımı

### 5.1 Tablolar

| Tablo | Amaç | Önemli sütunlar |
|---|---|---|
| **Rol** | 3 rol | RolId, RolAdi (UNIQUE) |
| **Kullanici** | Admin, barınak, kullanıcı — hepsi burada | Email (UNIQUE), SifreHash, RolId (FK), Onayli, Aktif |
| **Tur** | Kedi, Köpek, Kuş, Tavşan... | TurAdi (UNIQUE) |
| **Hayvan** | Sahiplendirme ilanları | TurId (FK), BarinakId (FK→Kullanici), Durum (CHECK), Cinsiyet (CHECK), Yas (CHECK 0–30) |
| **Basvuru** | Sahiplenme başvuruları | HayvanId (FK, cascade), KullaniciId (FK), Mesaj, Durum (CHECK), UNIQUE(HayvanId, KullaniciId) |
| **Favori** | Kullanıcının beğendikleri | KullaniciId (FK), HayvanId (FK, cascade), UNIQUE(KullaniciId, HayvanId) |

### 5.2 İlişkiler (ER Diyagramı)

Resim hali: [docs/ER_Diyagrami.png](docs/ER_Diyagrami.png) (rapora bu eklenebilir). GitHub aşağıdaki kodu da otomatik çizer.

**Nasıl okunur?** Kutular tablo, satırlar sütun. Çizgi uçlarındaki işaretler ilişkinin sayısını gösterir: `||` = tam olarak bir, `o{` = sıfır veya çok. Örneğin Rol–Kullanici çizgisi: "bir rolde sıfır veya çok kullanıcı vardır, her kullanıcının tam olarak bir rolü vardır."

```mermaid
erDiagram
    Rol ||--o{ Kullanici : "rolüdür"
    Kullanici ||--o{ Hayvan : "barınak olarak ilan açar"
    Tur ||--o{ Hayvan : "sınıflandırır"
    Kullanici ||--o{ Basvuru : "yapar"
    Hayvan ||--o{ Basvuru : "alır"
    Kullanici ||--o{ Favori : "ekler"
    Hayvan ||--o{ Favori : "eklenir"

    Rol {
        int RolId PK
        nvarchar RolAdi UK "Admin, Barinak, Kullanici"
    }
    Kullanici {
        int KullaniciId PK
        nvarchar AdSoyad
        nvarchar Email UK
        nvarchar SifreHash
        nvarchar Telefon "NULL olabilir"
        nvarchar Sehir "NULL olabilir"
        int RolId FK
        bit Onayli "barınak için admin onayı"
        bit Aktif "askıya alma"
        datetime2 KayitTarihi
    }
    Tur {
        int TurId PK
        nvarchar TurAdi UK
    }
    Hayvan {
        int HayvanId PK
        nvarchar Ad
        int TurId FK
        int BarinakId FK "Kullanici.KullaniciId"
        int Yas "0-30"
        nvarchar Cinsiyet "Dişi / Erkek"
        nvarchar Sehir
        nvarchar Aciklama "NULL olabilir"
        nvarchar FotoUrl "NULL olabilir"
        nvarchar Durum "Sahiplendirilebilir / Sahiplendirildi"
        datetime2 EklenmeTarihi
    }
    Basvuru {
        int BasvuruId PK
        int HayvanId FK "UK ile birlikte"
        int KullaniciId FK "UK ile birlikte"
        nvarchar Mesaj
        nvarchar Durum "Beklemede / Onaylandi / Reddedildi"
        datetime2 BasvuruTarihi
    }
    Favori {
        int FavoriId PK
        int KullaniciId FK "UK ile birlikte"
        int HayvanId FK "UK ile birlikte"
        datetime2 EklenmeTarihi
    }
```

- **Rol 1 — N Kullanici:** Bir rolde çok kullanıcı var, her kullanıcının bir rolü var.
- **Kullanici (Barınak) 1 — N Hayvan:** Bir barınak çok hayvan ilan eder. `Hayvan.BarinakId` ile bağlanır.
- **Tur 1 — N Hayvan**
- **Kullanici N — N Hayvan (Basvuru üzerinden):** Bir kullanıcı çok hayvana, bir hayvana çok kullanıcı başvurabilir. Çoka-çok ilişki ara tablo (Basvuru) ile kurulur; ara tablo ayrıca Mesaj, Durum, Tarih bilgisini taşır.
- **Kullanici N — N Hayvan (Favori üzerinden):** Aynı mantık.

### 5.3 Tasarım kararları ve nedenleri

- **Neden roller ayrı tabloda?** Normalizasyon: "Admin" yazısı her kullanıcıda tekrar etmesin, tek yerde dursun.
- **Neden admin, barınak ve kullanıcı aynı tabloda?** Hepsi giriş yapıyor (e-posta, şifre). Tek tablo olunca giriş kodu tek; farkı RolId belirliyor.
- **Neden şifre değil SifreHash?** Veritabanı çalınsa bile şifreler okunamasın. ASP.NET Core'un `PasswordHasher` sınıfı şifreyi rastgele bir "tuz" ile 100.000 kez özetler; geri çevrilemez.
- **Neden CHECK ve UNIQUE kısıtları?** Kod hatalı olsa bile veritabanı yanlış veri kabul etmesin (savunma iki katmanlı).
- **Neden kullanıcı silme yok, "Aktif" var?** Kullanıcının başvuruları, barınağın ilanları gibi geçmiş kayıtlar bozulmasın. Buna "soft delete" denir.
- **Neden Basvuru/Favori'de cascade var ama Tur'da yok?** Hayvan silinince başvurularının kalmasının anlamı yok → cascade. Ama bir tür silinince o türdeki tüm hayvanların silinmesi felaket olur → cascade yok, silme engellenir.

### 5.4 Database First akışı (hocanın 6. maddesi)

```
1) BarinakDB.sql yazıldı  →  2) SQL Server'da çalıştırıldı  →  3) Scaffold-DbContext komutu
   (tasarım)                    (tablolar oluştu)                  (Models/*.cs ve BarinakDbContext.cs otomatik üretildi)
```
Code First'te tersi olur: önce C# sınıfı yazılır, `Add-Migration` ile veritabanı oluşturulur. Bizim projede **Migrations klasörü yoktur**, bu Database First olduğunun kanıtıdır. Komutun kendisi README'de.

---

## 6. MVC nedir, bu projede nasıl çalışıyor?

**MVC = Model – View – Controller.** Kodu üç görev alanına ayırır, böylece her parça tek bir işle ilgilenir:

| Katman | Görevi | Projede |
|---|---|---|
| **Model** | Veri ve veritabanı | `Models/Hayvan.cs` vb. + `Data/BarinakDbContext.cs` |
| **View** | Kullanıcının gördüğü HTML | `Views/Hayvan/Index.cshtml` vb. (Razor: HTML + C#) |
| **Controller** | İsteği karşılar, Model'den veri alır, hangi View'ın gösterileceğine karar verir | `Controllers/HayvanController.cs` vb. |

### Bir isteğin yolculuğu (örnek: `/Hayvan/Detay/3`)

1. Tarayıcı `/Hayvan/Detay/3` adresini ister.
2. **Routing** (`Program.cs`'deki `{controller}/{action}/{id}` kalıbı) bunu `HayvanController` sınıfının `Detay(3)` metoduna yönlendirir.
3. **Authentication** middleware'i çerezi okur, kişinin kim olduğunu `User` nesnesine yazar.
4. Controller, `_context.Hayvans.Include(h => h.Tur)...FirstOrDefaultAsync(h => h.HayvanId == 3)` ile **Model**'den veriyi ister. EF Core bunu SQL'e çevirir:
   `SELECT ... FROM Hayvan JOIN Tur ... WHERE HayvanId = 3`
5. Controller veriyi `HayvanDetayViewModel` içine koyup `return View(model)` der.
6. **View** (`Views/Hayvan/Detay.cshtml`) bu veriyi HTML'e yerleştirir, `_Layout.cshtml` şablonunun içine oturur.
7. Hazır HTML tarayıcıya gider.

### Model ile ViewModel farkı
- **Model** = tablonun birebir karşılığı (scaffold üretti).
- **ViewModel** = bir forma/sayfaya özel sınıf. Örneğin `KayitViewModel`'de `SifreTekrar` var ama tabloda yok; `Kullanici` modelinde `Onayli` var ama formda yok.
- **Neden?** Formu doğrudan modele bağlarsak kötü niyetli biri formu değiştirip `Onayli=true` gönderebilir (**over-posting saldırısı**). ViewModel'de bu alan olmadığı için gönderse bile dikkate alınmaz.

---

## 7. Dosyalar ve görevleri

### Controller'lar (her biri tek konu)

| Controller | Konusu | Action'lar | Kim erişir |
|---|---|---|---|
| `HomeController` | Ana sayfa | Index, Hata | Herkes |
| `HesapController` | Hesap | Giris, Kayit, Cikis, EmailKontrol (AJAX), ErisimEngellendi | Herkes |
| `HayvanController` | Hayvan ilanları | Index, Filtrele (AJAX), Detay, Hayvanlarim, Ekle, Duzenle, Sil (AJAX), Denetim | Herkes / Barınak / Admin |
| `BasvuruController` | Başvurular | Yap (AJAX), Basvurularim, IptalEt (AJAX), Gelenler, DurumGuncelle (AJAX) | Kullanıcı / Barınak |
| `FavoriController` | Favoriler | Index, Degistir (AJAX), Sayi (AJAX) | Kullanıcı |
| `TurController` | Hayvan türleri | Index, Ekle, Duzenle, Sil | Admin |
| `KullaniciController` | Kullanıcı yönetimi | Index, OnayDegistir (AJAX), AktiflikDegistir (AJAX) | Admin |
| `PanelController` | Admin istatistikleri | Index, Istatistik (AJAX) | Admin |

### Diğer önemli dosyalar

| Dosya | Görevi |
|---|---|
| `Program.cs` | Uygulamanın başlangıcı: MVC, veritabanı ve cookie giriş sistemini kaydeder; istek hattını kurar |
| `appsettings.json` | Veritabanı bağlantı cümlesi |
| `Helpers/Sabitler.cs` | "Admin", "Beklemede" gibi metinler tek yerde (yazım hatasını önlemek için) |
| `Helpers/KullaniciBilgisi.cs` | `User.KullaniciId()` kısayolu: giriş yapan kişinin Id'si |
| `Helpers/Gorunum.cs` | Tür emojisi, durum rengi gibi görsel yardımcılar |
| `Views/Shared/_Layout.cshtml` | Tüm sayfaların ortak şablonu, role göre değişen menü |
| `Views/Shared/_HayvanKartlari.cshtml` | Partial view: hem ilk listede hem AJAX filtrede kullanılan kart listesi |
| `wwwroot/js/site.js` | CSRF ayarı, favori butonu, bildirim (toast), onay pencereleri |
| `wwwroot/js/*.js` | Sayfaya özel jQuery/AJAX kodları (bölüm 10) |

---

## 8. Authentication (Kimlik Doğrulama) ve Authorization (Yetkilendirme)

- **Authentication = "Sen kimsin?"**
- **Authorization = "Bunu yapmaya iznin var mı?"**

### 8.1 Giriş nasıl çalışıyor? (Cookie Authentication)
1. Kullanıcı e-posta ve şifre girer → `HesapController.Giris` (POST).
2. E-postaya göre kullanıcı bulunur, `PasswordHasher.VerifyHashedPassword` ile girilen şifrenin özeti kayıtlı özetle karşılaştırılır.
3. Doğruysa ve hesap aktifse kişinin **claim**'leri (Id, Ad, E-posta, **Rol**) hazırlanır.
4. `HttpContext.SignInAsync(...)` tarayıcıya **şifrelenmiş bir çerez** gönderir.
5. Sonraki her istekte tarayıcı çerezi otomatik gönderir; `app.UseAuthentication()` çerezi çözüp `User` nesnesini doldurur.
6. Çıkışta `SignOutAsync` çerezi siler. Çıkış güvenlik için POST ile yapılır.

**Neden ASP.NET Identity kullanmadık?** Identity kendi tablolarını (AspNetUsers vb.) Code First migration ile oluşturur. Hocanın "Code First olmayacak" şartına ve kendi tasarladığımız `Kullanici`/`Rol` tablolarına uymak için cookie authentication'ı kendi tablolarımızla kurduk. Sadece Identity'nin `PasswordHasher` sınıfını şifre özetlemek için kullandık.

### 8.2 Yetkisiz erişim nasıl engelleniyor? (3 katman)

**1. Rol kontrolü — `[Authorize(Roles = "...")]`**
```csharp
[Authorize(Roles = Roller.Admin)]
public class TurController : Controller { ... }
```
- Giriş yapmamış biri girerse → `/Hesap/Giris`'e yönlenir (giriş sonrası geri döner).
- Giriş yapmış ama rolü uymayan biri girerse → `/Hesap/ErisimEngellendi`.

**2. Sahiplik kontrolü (IDOR koruması)**
Rol kontrolü yetmez. "Pati Evi" barınağı, adres çubuğuna `/Hayvan/Duzenle/12` yazıp "Dostlar Barınağı"nın hayvanını düzenlemeye çalışabilir. Bu yüzden:
```csharp
if (hayvan.BarinakId != User.KullaniciId())
    return Forbid();   // 403 → Erişim Engellendi
```
Aynı kontrol başvurularda da var (barınak sadece kendi hayvanlarının başvurularına karar verir, kullanıcı sadece kendi başvurusunu iptal eder).

**3. Önemli değerleri formdan değil oturumdan almak**
Yeni ilan eklerken `BarinakId` formdan alınmaz, `User.KullaniciId()`'den alınır. Böylece kimse başkası adına ilan açamaz.

> **Menüdeki linkleri gizlemek güvenlik değildir.** Linki göremeyen biri adresi elle yazabilir. Asıl koruma controller'daki `[Authorize]` ve sahiplik kontrolleridir; menü gizleme sadece kullanıcı deneyimi içindir.

---

## 9. CRUD işlemleri

| Tablo | Create | Read | Update | Delete |
|---|---|---|---|---|
| **Hayvan** | Barınak: Ekle | Herkes: liste/detay, Barınak: Hayvanlarım | Barınak: Düzenle; başvuru onayında Durum | Barınak/Admin: Sil (AJAX) |
| **Basvuru** | Kullanıcı: Yap (AJAX) | Başvurularım, Gelenler | Barınak: Onayla/Reddet (AJAX) | Kullanıcı: İptal (AJAX) |
| **Favori** | Kalp butonu (AJAX) | Favorilerim | — | Kalp butonu (AJAX) |
| **Tur** | Admin: Ekle | Admin: Liste | Admin: Düzenle | Admin: Sil |
| **Kullanici** | Kayıt | Admin: Liste | Admin: Onay/Aktiflik (AJAX) | (soft delete: Aktif=false) |

EF Core'da CRUD:
```csharp
_context.Hayvans.Add(hayvan);        // Create
_context.Hayvans.Where(...).ToList() // Read
hayvan.Ad = "Yeni ad";               // Update (değişikliği EF takip eder)
_context.Hayvans.Remove(hayvan);     // Delete
await _context.SaveChangesAsync();   // Hepsini veritabanına gönderir (INSERT/UPDATE/DELETE)
```

---

## 10. JavaScript DOM, jQuery ve AJAX senaryoları

**DOM:** Tarayıcının HTML'i tuttuğu ağaç yapısı. JavaScript bu ağaçta eleman ekleyip silerek, metin ve sınıf değiştirerek sayfayı yenilemeden ekranı günceller.
**jQuery:** DOM ve AJAX işlerini kısaltan kütüphane. `$("#favoriSayac").text(3)` gibi.
**AJAX:** Sayfa yenilenmeden arka planda sunucuya istek atıp cevabı (JSON veya HTML) almak.

### AJAX senaryoları (9 adet)

| # | Senaryo | Sayfa | İstek | Cevap | Ekranda ne olur (DOM) |
|---|---|---|---|---|---|
| 1 | **Canlı filtreleme** | Hayvanlar | GET `/Hayvan/Filtrele?turId=..` | HTML (partial view) | Kart listesi yenisiyle değişir, sonuç sayısı güncellenir |
| 2 | **Favori ekle/çıkar** | Liste, Detay, Favorilerim | POST `/Favori/Degistir` | JSON | Kalp dolar/boşalır, menüdeki sayaç değişir, Favorilerim'de kart kaybolur |
| 3 | **Favori sayacı** | Her sayfa (kullanıcı) | GET `/Favori/Sayi` | JSON | Menüdeki kırmızı rozet |
| 4 | **E-posta kullanılıyor mu?** | Kayıt | GET `/Hesap/EmailKontrol` | JSON | "✔ kullanılabilir" / "✖ kayıtlı" yazısı |
| 5 | **Başvuru gönder** | Detay (modal) | POST `/Basvuru/Yap` | JSON | Modal kapanır, buton "Başvurunuz alındı" olur |
| 6 | **Başvuru iptal** | Başvurularım | POST `/Basvuru/IptalEt` | JSON | Kart kaybolur |
| 7 | **Başvuru onayla/reddet** | Gelen Başvurular | POST `/Basvuru/DurumGuncelle` | JSON | Rozet değişir, butonlar kalkar, otomatik reddedilen diğer satırlar da güncellenir |
| 8 | **İlan sil** | Hayvanlarım, İlan Denetimi | POST `/Hayvan/Sil` | JSON | Satır kırmızı olup kaybolur |
| 9 | **Admin işlemleri + istatistik** | Panel, Kullanıcılar | GET `/Panel/Istatistik`, POST `/Kullanici/OnayDegistir`, `/AktiflikDegistir` | JSON | Sayılar kartlara yazılır, tür çubukları JavaScript ile oluşturulur, buton rengi/yazısı değişir |

### Sadece DOM / jQuery (sunucuya gitmeyen) örnekleri
- Giriş sayfasında **şifreyi göster/gizle** (input type'ını değiştirme)
- Kayıt sayfasında **şifre gücü çubuğu** ve hesap türüne göre **etiket metninin değişmesi**
- Başvuru penceresinde **karakter sayacı**, 20 karakterden azsa gönder butonunun kapalı olması
- İlan formunda **canlı fotoğraf önizleme**
- İlan Denetimi'nde **anlık tablo arama**, Gelen Başvurular'da **durum filtresi** (satır gizle/göster)
- Silmeden önce **onay penceresi** (`confirm`)
- **Toast bildirimleri**: HTML elemanını JavaScript ile sıfırdan oluşturup sayfaya ekleme
- jQuery Validation ile formların tarayıcıda anında doğrulanması

### Örnek: Favori butonu adım adım (`site.js`)
```javascript
$(document).on("click", ".btn-favori", function () {      // 1) Kalbe tıklanınca
    const hayvanId = $(this).data("hayvan-id");            // 2) data-hayvan-id="5" değerini oku
    $.post("/Favori/Degistir", { hayvanId: hayvanId })     // 3) Sunucuya AJAX POST
        .done(function (cevap) {                           // 4) Cevap: {favoride:true, toplam:3}
            buton.find("i").toggleClass("bi-heart-fill", cevap.favoride); // 5) Kalbi doldur (DOM)
            $("#favoriSayac").text(cevap.toplam);          // 6) Menü sayacını güncelle (DOM)
        });
});
```
Sunucu tarafı (`FavoriController.Degistir`): kayıt varsa siler, yoksa ekler, `Json(new { favoride, toplam })` döndürür.

**Neden `$(document).on(...)`?** AJAX filtrelemeyle kartlar sonradan sayfaya ekleniyor. `$(".btn-favori").click(...)` sadece o an sayfada olan butonlara bağlanır; `document` üzerinden dinlemek (event delegation) sonradan gelen butonları da kapsar.

---

## 11. Güvenlik önlemleri (özet)

| Tehdit | Önlem |
|---|---|
| Şifrelerin çalınması | Şifreler `PasswordHasher` ile tuzlu hash olarak saklanır |
| Yetkisiz sayfa erişimi | `[Authorize(Roles=...)]` |
| Başkasının verisine erişim (IDOR) | Her düzenleme/silme/kararda sahiplik kontrolü |
| CSRF (sahte istek) | Tüm POST'larda `[ValidateAntiForgeryToken]`; AJAX'ta token header'da gönderilir |
| Over-posting | ViewModel ve `[Bind]` kullanımı |
| SQL Injection | EF Core parametreli sorgu üretir, elle SQL birleştirme yok |
| XSS | Razor çıktıyı otomatik HTML-encode eder; JS'te kullanıcı verisi `.text()` ile yazılır |
| Açık yönlendirme | Giriş sonrası `Url.IsLocalUrl(returnUrl)` kontrolü |
| Kullanıcı keşfi | Girişte "e-posta yok" ile "şifre yanlış" ayırt edilmez |
| Admin hesabı açma | Kayıtta sadece Barınak/Kullanıcı kabul edilir |

---

## 12. Demo senaryosu (önerilen sıra, ~7 dakika)

1. **Ziyaretçi:** Ana sayfa → "Hayvanları İncele". Tür/şehir seç, arama kutusuna yaz → *liste sayfa yenilenmeden değişiyor (AJAX)*.
2. Bir hayvanın detayına gir → "Başvurmak için giriş yapın" butonu. Adres çubuğuna `/Panel` yaz → giriş sayfasına yönleniyor (*yetkisiz erişim yok*).
3. **Kayıt:** Kayıt sayfasında `ayse@mail.com` yaz, kutudan çık → "*bu e-posta kayıtlı*" (AJAX). "Barınağım" seç → etiket "Barınak Adı" oluyor (DOM).
4. **Onaysız barınak** (`dostlar@barinak.com`): "Yönetici onayı bekliyor" uyarısı, Yeni İlan butonu yok. `/Hayvan/Ekle` yazınca geri atılıyor.
5. **Admin** (`admin@barinak.com`): Panel'de istatistikler AJAX ile yükleniyor. Kullanıcılar → Dostlar Barınağı'nı "Onayla" (AJAX). Türler → yeni tür ekle (CRUD). İlan Denetimi.
6. **Dostlar ile tekrar giriş:** Artık "Yeni İlan" var → hayvan ekle, fotoğraf URL'si yazınca önizleme (DOM).
7. **Kullanıcı** (`ayse@mail.com`): Kalp butonları → menüdeki sayaç değişiyor. Bir hayvana başvuru yap (modal, karakter sayacı, AJAX). Aynı hayvana tekrar başvurulamıyor.
8. **Barınak** (`pati@barinak.com`): Gelen Başvurular → Pamuk'a gelen bir başvuruyu onayla → *diğer başvuru otomatik reddedildi*, Pamuk artık "Sahiplendirildi".
9. **Yetkisiz erişim kanıtı:** Pati ile `/Tur` veya `/Kullanici` yaz → "Erişim Engellendi".
10. Kodda göster: `Veritabani/BarinakDB.sql` → scaffold komutu → `Models/` (Database First), bir controller'daki `[Authorize]` ve sahiplik kontrolü.

---

## 13. Hocanın sorabileceği sorular ve cevapları

**S: Database First ile Code First farkı ne? Sizinki hangisi, nasıl kanıtlarsınız?**
C: Code First'te önce C# sınıfı yazılır, migration ile tablo oluşturulur. Database First'te önce veritabanı tasarlanır, sınıflar ondan üretilir. Bizimki Database First: önce `BarinakDB.sql` çalıştırıldı, sonra `Scaffold-DbContext` ile `Models/` üretildi. Projede Migrations klasörü yok.

**S: DbContext nedir?**
C: Uygulama ile veritabanı arasındaki köprü. Her `DbSet` bir tabloyu temsil eder. LINQ sorgularımızı SQL'e çevirir, `SaveChangesAsync` ile değişiklikleri veritabanına yazar.

**S: `Include` ne işe yarıyor?**
C: İlişkili tabloyu da getirir (SQL'deki JOIN). `Include(h => h.Tur)` olmadan `hayvan.Tur` boş gelir.

**S: Authentication ile Authorization farkı?**
C: Authentication kimlik doğrulama (kimsin?), Authorization yetki kontrolü (izin var mı?). Biz cookie ile kimlik doğruluyoruz, `[Authorize(Roles=...)]` ve sahiplik kontrolleriyle yetkilendiriyoruz.

**S: Barınak A, adres çubuğuna barınak B'nin hayvanının düzenleme adresini yazarsa ne olur?**
C: Rol kontrolünden geçer (o da barınak) ama `hayvan.BarinakId != User.KullaniciId()` kontrolüne takılır, `Forbid()` ile Erişim Engellendi sayfasına gider.

**S: Şifreleri nasıl saklıyorsunuz?**
C: Düz metin değil, `PasswordHasher` ile tuzlanmış hash olarak. Aynı şifre bile her seferinde farklı hash üretir, geri çevrilemez. Girişte girilen şifre aynı yöntemle doğrulanır.

**S: AJAX isteğinde CSRF korumasını nasıl yaptınız?**
C: Layout'ta `@Html.AntiForgeryToken()` ile gizli token var. `site.js`'te `$.ajaxSetup` ile her AJAX isteğinin `RequestVerificationToken` header'ına ekleniyor. `Program.cs`'de bu header adını tanımladık, action'larda `[ValidateAntiForgeryToken]` var. Token'sız istek 400 hatası alır.

**S: Filtrelemede neden JSON değil HTML döndürüyorsunuz?**
C: Kart tasarımı zaten Razor partial view'da (`_HayvanKartlari`). Aynı partial'ı hem ilk sayfa yüklemesinde hem AJAX'ta kullanınca HTML tek yerde kalıyor, JS'te kart HTML'ini tekrar yazmamız gerekmiyor. Diğer AJAX işlemlerinde (favori, başvuru) küçük veri gerektiği için JSON döndürüyoruz.

**S: ViewModel neden kullandınız?**
C: Formda olmaması gereken alanların (Onayli, RolId, BarinakId) formdan değiştirilmesini (over-posting) engellemek ve forma özel doğrulama kuralları (SifreTekrar, karakter sınırları) koymak için.

**S: Bir başvuru onaylanınca ne oluyor?**
C: Başvuru "Onaylandi", hayvan "Sahiplendirildi" yapılır, aynı hayvanın diğer bekleyen başvuruları "Reddedildi" yapılır. Hepsi tek `SaveChangesAsync` ile kaydedildiği için EF Core bunları tek transaction'da yapar; ya hepsi olur ya hiçbiri.

**S: Neden bazı silmeler AJAX, bazıları normal form?**
C: Hayvan silme, başvuru iptali gibi listede sık yapılan işlemlerde sayfayı yenilememek daha iyi deneyim, bu yüzden AJAX. Tür silme admin'in nadir yaptığı bir işlem; klasik POST + yönlendirme + TempData mesajı örneği olarak bıraktık. İkisini de göstermiş oluyoruz.

**S: `async` / `await` neden kullandınız?**
C: Veritabanı cevabını beklerken sunucu iş parçacığını (thread) boşa bekletmemek için. Sunucu aynı anda daha çok isteğe cevap verebilir.

**S: Dependency Injection nedir, nerede kullandınız?**
C: Bir sınıfın ihtiyaç duyduğu nesneyi kendisinin oluşturmak yerine dışarıdan alması. `Program.cs`'de `AddDbContext` ile kaydettik; controller'lar constructor'da `BarinakDbContext` isteyince ASP.NET hazır nesneyi veriyor.

**S: TempData, ViewBag farkı?**
C: ViewBag aynı istekte Controller'dan View'a veri taşır. TempData bir yönlendirmeden (redirect) sonraki istekte bir kez okunup silinir; "Kaydedildi" gibi mesajlar için kullandık.

**S: Silinen bir hayvanın başvurularına ne oluyor?**
C: `FK_Basvuru_Hayvan` ve `FK_Favori_Hayvan` kısıtlarında `ON DELETE CASCADE` var, veritabanı onları da siler.
