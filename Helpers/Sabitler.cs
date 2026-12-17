// ===========================================================================
// SABİTLER
// "Admin", "Beklemede" gibi metinleri kodun her yerine elle yazarsak bir
// yerde yazım hatası yapınca (örn. "Admın") program hata vermez ama yanlış
// çalışır. Bu yüzden hepsini tek bir yerde sabit olarak tanımladık.
// Bu değerler veritabanındaki Rol tablosu ve CHECK kısıtlarıyla BİREBİR aynıdır.
// ===========================================================================
namespace BarinakSistemi.Helpers;

public static class Roller
{
    public const string Admin = "Admin";
    public const string Barinak = "Barinak";
    public const string Kullanici = "Kullanici";

    // Veritabanındaki Rol tablosunun Id'leri (SQL scriptindeki ekleme sırası)
    public const int BarinakRolId = 2;
    public const int KullaniciRolId = 3;
}

public static class HayvanDurum
{
    public const string Sahiplendirilebilir = "Sahiplendirilebilir";
    public const string Sahiplendirildi = "Sahiplendirildi";
}

public static class BasvuruDurum
{
    public const string Beklemede = "Beklemede";
    public const string Onaylandi = "Onaylandi";
    public const string Reddedildi = "Reddedildi";
}
