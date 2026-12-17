// ===========================================================================
// GÖRÜNÜM YARDIMCILARI - View'larda tekrar eden küçük görsel kararlar
// ===========================================================================
namespace BarinakSistemi.Helpers;

public static class Gorunum
{
    // Fotoğrafı olmayan hayvanlar için türüne göre bir simge (emoji) göster
    public static string TurEmoji(string? turAdi) => turAdi switch
    {
        "Kedi" => "🐈",
        "Köpek" => "🐕",
        "Kuş" => "🐦",
        "Tavşan" => "🐇",
        _ => "🐾"
    };

    // Başvuru durumuna göre Bootstrap renk sınıfı
    public static string BasvuruRenk(string durum) => durum switch
    {
        BasvuruDurum.Onaylandi => "success",
        BasvuruDurum.Reddedildi => "danger",
        _ => "warning"
    };

    // Veritabanında "Onaylandi" yazıyor (Türkçe karakter yok), ekranda düzgün göster
    public static string BasvuruMetin(string durum) => durum switch
    {
        BasvuruDurum.Onaylandi => "Onaylandı",
        BasvuruDurum.Reddedildi => "Reddedildi",
        _ => "Beklemede"
    };
}
