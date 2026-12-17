/* =====================================================================
   BARINAK YÖNETİM VE SAHİPLENDİRME SİSTEMİ - VERİTABANI SCRIPTİ
   ---------------------------------------------------------------------
   NEDEN BU DOSYA VAR?
   Hoca "ÖNCE DB TASARIMI, SONRA MODEL OLUŞTURMA (Code First OLMAYACAK)"
   dedi. Bu yaklaşımın adı "Database First"tir:
     1) Önce veritabanını bu SQL dosyasıyla elle tasarlayıp oluşturuyoruz.
     2) Sonra Entity Framework Core'un "Scaffold-DbContext" komutu bu
        veritabanını okuyup C# model sınıflarını (Models klasörü) OTOMATİK
        üretiyor.
   Yani C# sınıflarını biz yazmadık; veritabanından türettik.

   NASIL ÇALIŞTIRILIR?
   SQL Server Management Studio (SSMS) veya VS Code'un "SQL Server
   (mssql)" eklentisiyle (localdb)\MSSQLLocalDB sunucusuna bağlanıp bu
   dosyanın tamamını çalıştırın (F5 / Execute).

   TABLOLAR (6 adet):
     Rol        -> Sistemdeki 3 rol (Admin, Barinak, Kullanici)
     Kullanici  -> Sisteme kayıtlı herkes (admin, barınak, normal kullanıcı)
     Tur        -> Hayvan türleri (Kedi, Köpek...)  - Admin yönetir
     Hayvan     -> Sahiplendirme ilanları             - Barınak yönetir
     Basvuru    -> Sahiplenme başvuruları             - Kullanıcı yapar, Barınak karar verir
     Favori     -> Kullanıcının beğendiği hayvanlar   - Kullanıcı yönetir
   ===================================================================== */

-- Veritabanı yoksa oluştur. (IF NOT EXISTS: script iki kez çalıştırılırsa hata vermesin diye)
IF DB_ID('BarinakDB') IS NULL
    CREATE DATABASE BarinakDB;
GO

USE BarinakDB;
GO

/* Script'i baştan çalıştırmak isterseniz tabloları ters sırayla siliyoruz.
   Sıra önemli: önce başka tabloya bağlı (FK içeren) tablolar silinir,
   yoksa SQL Server "bu tabloya bağlı kayıt var" diye hata verir. */
DROP TABLE IF EXISTS Favori;
DROP TABLE IF EXISTS Basvuru;
DROP TABLE IF EXISTS Hayvan;
DROP TABLE IF EXISTS Tur;
DROP TABLE IF EXISTS Kullanici;
DROP TABLE IF EXISTS Rol;
GO

/* ---------------------------------------------------------------------
   1) ROL TABLOSU
   Rolleri ayrı tabloda tutuyoruz (Kullanici tablosuna "Admin" yazısını
   tekrar tekrar yazmak yerine). Buna "normalizasyon" denir: aynı bilgi
   tek bir yerde durur, değişirse tek yerden değişir.
   --------------------------------------------------------------------- */
CREATE TABLE Rol (
    RolId   INT IDENTITY(1,1) PRIMARY KEY,   -- IDENTITY: numarayı SQL Server otomatik verir (1,2,3...)
    RolAdi  NVARCHAR(30) NOT NULL UNIQUE     -- UNIQUE: aynı rol adı iki kez girilemez
);
GO

/* ---------------------------------------------------------------------
   2) KULLANICI TABLOSU
   Admin, barınak ve normal kullanıcı AYNI tabloda; farkları RolId'dir.
   - SifreHash: Şifreyi ASLA düz metin saklamayız. Şifrenin geri
     çevrilemeyen özetini (hash) saklarız. Giriş yapılırken girilen şifrenin
     özeti alınıp bununla karşılaştırılır.
   - Onayli: Barınak hesapları admin onaylayana kadar ilan açamaz (iş kuralı).
   - Aktif : Admin bir hesabı pasif yaparsa o kişi giriş yapamaz.
   --------------------------------------------------------------------- */
CREATE TABLE Kullanici (
    KullaniciId  INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad      NVARCHAR(100) NOT NULL,          -- Barınaklarda barınağın adı yazılır
    Email        NVARCHAR(150) NOT NULL UNIQUE,   -- Giriş e-posta ile yapılır, bu yüzden benzersiz olmalı
    SifreHash    NVARCHAR(255) NOT NULL,
    Telefon      NVARCHAR(20)  NULL,              -- NULL: boş bırakılabilir
    Sehir        NVARCHAR(50)  NULL,
    RolId        INT NOT NULL,
    Onayli       BIT NOT NULL,                    -- BIT: 1 = evet, 0 = hayır (C# tarafında bool olur)
    Aktif        BIT NOT NULL,
    KayitTarihi  DATETIME2 NOT NULL DEFAULT SYSDATETIME(),  -- Değer verilmezse şu anki tarih yazılır

    -- FOREIGN KEY (yabancı anahtar): RolId, Rol tablosunda gerçekten var olan bir id olmak ZORUNDA.
    CONSTRAINT FK_Kullanici_Rol FOREIGN KEY (RolId) REFERENCES Rol(RolId)
);
GO

/* ---------------------------------------------------------------------
   3) TUR TABLOSU  (Kedi, Köpek, Kuş, Tavşan...)
   Türü ayrı tablo yaptık ki admin yeni tür ekleyebilsin ve filtrede
   açılır liste (dropdown) olarak kullanılabilsin.
   --------------------------------------------------------------------- */
CREATE TABLE Tur (
    TurId   INT IDENTITY(1,1) PRIMARY KEY,
    TurAdi  NVARCHAR(50) NOT NULL UNIQUE
);
GO

/* ---------------------------------------------------------------------
   4) HAYVAN TABLOSU (sahiplendirme ilanları)
   - BarinakId: İlanı açan barınak. Kullanici tablosuna bağlanır.
   - Durum    : 'Sahiplendirilebilir' veya 'Sahiplendirildi'.
     CHECK kısıtı başka bir değer yazılmasını veritabanı seviyesinde engeller.
   - ON DELETE CASCADE YOK: Türü kullanılan bir tür silinemesin istiyoruz
     (aksi halde bir türü silince o türdeki tüm hayvanlar da silinirdi).
   --------------------------------------------------------------------- */
CREATE TABLE Hayvan (
    HayvanId       INT IDENTITY(1,1) PRIMARY KEY,
    Ad             NVARCHAR(50)  NOT NULL,
    TurId          INT NOT NULL,
    BarinakId      INT NOT NULL,
    Yas            INT NOT NULL,                  -- Yıl cinsinden
    Cinsiyet       NVARCHAR(10)  NOT NULL,        -- 'Dişi' / 'Erkek'
    Sehir          NVARCHAR(50)  NOT NULL,
    Aciklama       NVARCHAR(1000) NULL,
    FotoUrl        NVARCHAR(500) NULL,            -- İnternetteki bir fotoğrafın adresi (boşsa simge gösterilir)
    Durum          NVARCHAR(30)  NOT NULL,
    EklenmeTarihi  DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Hayvan_Tur       FOREIGN KEY (TurId)     REFERENCES Tur(TurId),
    CONSTRAINT FK_Hayvan_Kullanici FOREIGN KEY (BarinakId) REFERENCES Kullanici(KullaniciId),
    CONSTRAINT CK_Hayvan_Durum     CHECK (Durum IN (N'Sahiplendirilebilir', N'Sahiplendirildi')),
    CONSTRAINT CK_Hayvan_Cinsiyet  CHECK (Cinsiyet IN (N'Dişi', N'Erkek')),
    CONSTRAINT CK_Hayvan_Yas       CHECK (Yas BETWEEN 0 AND 30)
);
GO

/* ---------------------------------------------------------------------
   5) BASVURU TABLOSU (sahiplenme başvuruları)
   Kullanıcı ile Hayvan arasında "çoka-çok" ilişki kurar:
   bir kullanıcı birçok hayvana, bir hayvana birçok kullanıcı başvurabilir.
   - UQ_Basvuru_Hayvan_Kullanici: Bir kullanıcı AYNI hayvana yalnızca
     BİR kez başvurabilir (iş kuralı, veritabanı da garanti ediyor).
   - ON DELETE CASCADE: Hayvan ilanı silinirse ona ait başvurular da silinir
     (sahipsiz başvuru kalmasın).
   --------------------------------------------------------------------- */
CREATE TABLE Basvuru (
    BasvuruId      INT IDENTITY(1,1) PRIMARY KEY,
    HayvanId       INT NOT NULL,
    KullaniciId    INT NOT NULL,
    Mesaj          NVARCHAR(500) NOT NULL,        -- Başvuranın kendini anlattığı not
    Durum          NVARCHAR(20)  NOT NULL,        -- 'Beklemede' / 'Onaylandi' / 'Reddedildi'
    BasvuruTarihi  DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Basvuru_Hayvan    FOREIGN KEY (HayvanId)    REFERENCES Hayvan(HayvanId) ON DELETE CASCADE,
    CONSTRAINT FK_Basvuru_Kullanici FOREIGN KEY (KullaniciId) REFERENCES Kullanici(KullaniciId),
    CONSTRAINT UQ_Basvuru_Hayvan_Kullanici UNIQUE (HayvanId, KullaniciId),
    CONSTRAINT CK_Basvuru_Durum CHECK (Durum IN (N'Beklemede', N'Onaylandi', N'Reddedildi'))
);
GO

/* ---------------------------------------------------------------------
   6) FAVORI TABLOSU
   Kullanıcının kalp ikonuna basarak kaydettiği hayvanlar.
   Bir kullanıcı aynı hayvanı bir kez favorileyebilir (UNIQUE).
   --------------------------------------------------------------------- */
CREATE TABLE Favori (
    FavoriId       INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciId    INT NOT NULL,
    HayvanId       INT NOT NULL,
    EklenmeTarihi  DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Favori_Kullanici FOREIGN KEY (KullaniciId) REFERENCES Kullanici(KullaniciId),
    CONSTRAINT FK_Favori_Hayvan    FOREIGN KEY (HayvanId)    REFERENCES Hayvan(HayvanId) ON DELETE CASCADE,
    CONSTRAINT UQ_Favori_Kullanici_Hayvan UNIQUE (KullaniciId, HayvanId)
);
GO

/* =====================================================================
   ÖRNEK VERİLER (demo sırasında boş bir site göstermemek için)
   ===================================================================== */

-- Roller: Id'ler sırayla 1, 2, 3 olur
INSERT INTO Rol (RolAdi) VALUES (N'Admin'), (N'Barinak'), (N'Kullanici');

/* Örnek hesaplar. SifreHash değerleri ASP.NET Core'un PasswordHasher
   sınıfıyla üretildi:
     admin@barinak.com   -> şifre: Admin123!
     diğer tüm hesaplar  -> şifre: Sifre123!
   "Dostlar Barınağı" bilerek ONAYSIZ (Onayli = 0) bırakıldı:
   demoda admin olarak onu onaylayıp yetkilendirmeyi göstereceğiz. */
INSERT INTO Kullanici (AdSoyad, Email, SifreHash, Telefon, Sehir, RolId, Onayli, Aktif) VALUES
(N'Sistem Yöneticisi', N'admin@barinak.com',
 N'AQAAAAIAAYagAAAAEG2Yf8pf4aTX0C/SdzZns6Y2LOxG64RcKi18az+djBi+gUrJlprx/zw3cM3j8ZSZGg==',
 NULL, N'İstanbul', 1, 1, 1),
(N'Pati Evi Barınağı', N'pati@barinak.com',
 N'AQAAAAIAAYagAAAAECwQbJ98avOhTeUpdGyFp5VB0ENLSQNxjtLotRDDArEwxJ09SvVQWZO0o98LCyfSdQ==',
 N'0212 555 11 22', N'İstanbul', 2, 1, 1),
(N'Dostlar Barınağı', N'dostlar@barinak.com',
 N'AQAAAAIAAYagAAAAECwQbJ98avOhTeUpdGyFp5VB0ENLSQNxjtLotRDDArEwxJ09SvVQWZO0o98LCyfSdQ==',
 N'0282 555 33 44', N'Tekirdağ', 2, 0, 1),
(N'Ayşe Yılmaz', N'ayse@mail.com',
 N'AQAAAAIAAYagAAAAECwQbJ98avOhTeUpdGyFp5VB0ENLSQNxjtLotRDDArEwxJ09SvVQWZO0o98LCyfSdQ==',
 N'0532 000 00 01', N'İstanbul', 3, 1, 1),
(N'Mehmet Demir', N'mehmet@mail.com',
 N'AQAAAAIAAYagAAAAECwQbJ98avOhTeUpdGyFp5VB0ENLSQNxjtLotRDDArEwxJ09SvVQWZO0o98LCyfSdQ==',
 N'0532 000 00 02', N'Ankara', 3, 1, 1);

INSERT INTO Tur (TurAdi) VALUES (N'Kedi'), (N'Köpek'), (N'Kuş'), (N'Tavşan');

-- Hayvanlar: hepsi Pati Evi Barınağı'na (KullaniciId = 2) ait.
-- Fotoğraflar Unsplash'tan; adres internetteki resme işaret eder (resim veritabanında saklanmaz).
INSERT INTO Hayvan (Ad, TurId, BarinakId, Yas, Cinsiyet, Sehir, Aciklama, FotoUrl, Durum) VALUES
(N'Pamuk',   1, 2, 2, N'Dişi',  N'İstanbul', N'Çok uysal, kucak seven beyaz bir kedi. Aşıları tam.',
 N'https://images.unsplash.com/photo-1759015558000-28d12632084c?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=NHwxMjA3fDA%3D&w=800&h=600&fit=crop&crop=focalpoint&fp-x=0.5&fp-y=0.3', N'Sahiplendirilebilir'),
(N'Karabaş', 2, 2, 4, N'Erkek', N'İstanbul', N'Bahçeli eve uygun, çocuklarla arası çok iyi.',
 N'https://images.unsplash.com/photo-1602941953280-ea523175bcfc?q=80&w=742&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=NHwxMjA3fDA%3D', N'Sahiplendirilebilir'),
(N'Tekir',   1, 2, 1, N'Erkek', N'İstanbul', N'Oyuncu ve meraklı. Kısırlaştırıldı.',
 N'https://images.unsplash.com/photo-1761718832428-0dc6261908b5?q=80&w=735&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=NHwxMjA3fDA%3D', N'Sahiplendirilebilir'),
(N'Maviş',   3, 2, 1, N'Dişi',  N'İstanbul', N'Muhabbet kuşu, kafesiyle birlikte verilecek.',
 N'https://images.unsplash.com/photo-1773423944436-b53d60cc6f82?q=80&w=735&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=NHwxMjA3fDA%3D', N'Sahiplendirilebilir'),
(N'Zıpzıp',  4, 2, 3, N'Erkek', N'İstanbul', N'Sakin bir tavşan, havuç bağımlısı.',
 N'https://images.unsplash.com/photo-1535241749838-299277b6305f?q=80&w=746&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=NHwxMjA3fDA%3D3fDA%3D', N'Sahiplendirilebilir'),
(N'Boncuk',  2, 2, 6, N'Dişi',  N'İstanbul', N'Yaşlı ama enerjik. Yeni yuvasını buldu.',
 N'https://images.unsplash.com/photo-1507270603269-dbbf5099b47c?q=80&w=687&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=NHwxMjA3fDA%3D', N'Sahiplendirildi');

-- Başvurular: Ayşe (4) Pamuk'a, Mehmet (5) Pamuk'a ve Karabaş'a başvurmuş
INSERT INTO Basvuru (HayvanId, KullaniciId, Mesaj, Durum) VALUES
(1, 4, N'Evde başka hayvan yok, tam zamanlı evden çalışıyorum. Pamuk''a çok iyi bakarım.', N'Beklemede'),
(1, 5, N'Daha önce 10 yıl kedi baktım, bahçeli evde yaşıyorum.',                          N'Beklemede'),
(2, 5, N'Karabaş için geniş bir bahçemiz var.',                                            N'Beklemede'),
(6, 4, N'Boncuk''u sahiplenmek istiyorum.',                                                N'Onaylandi');

INSERT INTO Favori (KullaniciId, HayvanId) VALUES (4, 2), (4, 3), (5, 1);
GO

-- Kontrol: Tablolarda kaç kayıt var?
SELECT 'Rol' AS Tablo, COUNT(*) AS Adet FROM Rol
UNION ALL SELECT 'Kullanici', COUNT(*) FROM Kullanici
UNION ALL SELECT 'Tur', COUNT(*) FROM Tur
UNION ALL SELECT 'Hayvan', COUNT(*) FROM Hayvan
UNION ALL SELECT 'Basvuru', COUNT(*) FROM Basvuru
UNION ALL SELECT 'Favori', COUNT(*) FROM Favori;
