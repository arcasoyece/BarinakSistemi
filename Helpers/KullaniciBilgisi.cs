// ===========================================================================
// GİRİŞ YAPMIŞ KULLANICININ BİLGİLERİNİ OKUMAK İÇİN YARDIMCI METOT
//
// Kullanıcı giriş yaptığında çerezine "claim" denen bilgi parçaları koyuyoruz
// (Id, ad, rol). Controller içinde "User" nesnesi bu bilgileri taşır.
// Her seferinde uzun uzun yazmamak için User.KullaniciId() şeklinde kısa bir
// "extension method" (genişletme metodu) yazdık.
// ===========================================================================
using System.Security.Claims;

namespace BarinakSistemi.Helpers;

public static class KullaniciBilgisi
{
    // Giriş yapmış kişinin veritabanındaki KullaniciId'sini döndürür.
    public static int KullaniciId(this ClaimsPrincipal user)
    {
        var deger = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(deger, out var id) ? id : 0; // Giriş yoksa 0 döner
    }
}
