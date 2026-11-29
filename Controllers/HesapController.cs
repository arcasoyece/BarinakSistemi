// ===========================================================================
// HESAP CONTROLLER - Giriş, Kayıt, Çıkış
// Bu controller SADECE hesap işlemleriyle ilgilenir (hocanın kuralı:
// her controller tek bir konuyla ilgili olmalı).
//
// CONTROLLER NEDİR? (MVC'nin "C"si)
// Tarayıcıdan gelen isteği karşılar, gerekirse veritabanından veriyi alır
// (Model), sonra hangi sayfanın (View) gösterileceğine karar verir.
// İçindeki her public metoda "Action" denir. Adres: /Hesap/Giris -> Giris()
// ===========================================================================
using System.Security.Claims;
using BarinakSistemi.Data;
using BarinakSistemi.Helpers;
using BarinakSistemi.Models;
using BarinakSistemi.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BarinakSistemi.Controllers;

public class HesapController : Controller
{
    private readonly BarinakDbContext _context;

    // PasswordHasher: ASP.NET Core'un hazır şifre özetleme sınıfı.
    // Şifreyi tuz (salt) ekleyerek binlerce kez özetler; aynı şifre bile her
    // seferinde farklı bir özet üretir. Özetten şifre geri elde edilemez.
    private readonly PasswordHasher<Kullanici> _sifreleyici = new();

    // Constructor: Program.cs'de kaydettiğimiz DbContext buraya otomatik gelir (Dependency Injection).
    public HesapController(BarinakDbContext context)
    {
        _context = context;
    }

    // -----------------------------------------------------------------------
    // GİRİŞ
    // -----------------------------------------------------------------------

    // GET /Hesap/Giris -> Boş giriş formunu gösterir.
    [HttpGet]
    public IActionResult Giris(string? returnUrl = null)
    {
        // Zaten giriş yapmışsa tekrar giriş sayfası göstermeye gerek yok
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new GirisViewModel { ReturnUrl = returnUrl });
    }

    // POST /Hesap/Giris -> Form gönderilince çalışır.
    [HttpPost]
    [ValidateAntiForgeryToken] // CSRF koruması: form gerçekten bizim sitemizden mi geldi?
    public async Task<IActionResult> Giris(GirisViewModel model)
    {
        // [Required] gibi kurallardan biri sağlanmadıysa formu hatalarla geri göster
        if (!ModelState.IsValid)
            return View(model);

        // E-postaya göre kullanıcıyı ve rolünü bul. Include = "JOIN" (Rol tablosunu da getir)
        var kullanici = await _context.Kullanicis
            .Include(k => k.Rol)
            .FirstOrDefaultAsync(k => k.Email == model.Email.Trim().ToLower());

        // Kullanıcı yoksa veya şifre özeti tutmuyorsa hata ver.
        // GÜVENLİK: "E-posta yok" mu "şifre yanlış" mı ayırt etmiyoruz; ayırt etseydik
        // saldırgan hangi e-postaların kayıtlı olduğunu öğrenebilirdi.
        if (kullanici == null ||
            _sifreleyici.VerifyHashedPassword(kullanici, kullanici.SifreHash, model.Sifre) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "E-posta veya şifre hatalı.");
            return View(model);
        }

        // İŞ KURALI: Admin tarafından pasif yapılan hesap giriş yapamaz
        if (!kullanici.Aktif)
        {
            ModelState.AddModelError("", "Hesabınız yönetici tarafından askıya alınmış.");
            return View(model);
        }

        // Kullanıcı hakkında çereze yazılacak bilgiler (claim)
        var claimler = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, kullanici.KullaniciId.ToString()),
            new(ClaimTypes.Name, kullanici.AdSoyad),
            new(ClaimTypes.Email, kullanici.Email),
            new(ClaimTypes.Role, kullanici.Rol.RolAdi) // [Authorize(Roles=...)] bu bilgiye bakar
        };

        var kimlik = new ClaimsIdentity(claimler, CookieAuthenticationDefaults.AuthenticationScheme);

        // Oturumu başlat: tarayıcıya şifreli kimlik çerezini gönderir
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(kimlik));

        // Kullanıcı korumalı bir sayfaya girmeye çalışıp buraya yönlendirildiyse oraya geri gönder.
        // Url.IsLocalUrl: Başka bir siteye yönlendirme saldırısını (open redirect) engeller.
        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        // Role göre ana sayfasına yönlendir
        return kullanici.Rol.RolAdi switch
        {
            Roller.Admin => RedirectToAction("Index", "Panel"),
            Roller.Barinak => RedirectToAction("Hayvanlarim", "Hayvan"),
            _ => RedirectToAction("Index", "Hayvan")
        };
    }

    // -----------------------------------------------------------------------
    // KAYIT
    // -----------------------------------------------------------------------

    [HttpGet]
    public IActionResult Kayit()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new KayitViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kayit(KayitViewModel model)
    {
        var email = model.Email.Trim().ToLower();

        // Sunucu tarafı kontrolü: JavaScript kapatılmış olsa bile e-posta tekrarını engeller.
        // (Tarayıcıdaki AJAX kontrolü sadece kullanıcıya kolaylık; asıl güvenlik burada.)
        if (await _context.Kullanicis.AnyAsync(k => k.Email == email))
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta zaten kayıtlı.");

        // GÜVENLİK: Kötü niyetli biri formu değiştirip "Admin" gönderse bile kabul etmiyoruz.
        if (model.HesapTuru != Roller.Barinak && model.HesapTuru != Roller.Kullanici)
            ModelState.AddModelError(nameof(model.HesapTuru), "Geçersiz hesap türü.");

        if (!ModelState.IsValid)
            return View(model);

        bool barinakMi = model.HesapTuru == Roller.Barinak;

        var yeni = new Kullanici
        {
            AdSoyad = model.AdSoyad.Trim(),
            Email = email,
            Telefon = model.Telefon,
            Sehir = model.Sehir,
            RolId = barinakMi ? Roller.BarinakRolId : Roller.KullaniciRolId,
            // İŞ KURALI: Barınaklar admin onayına kadar onaysız başlar; normal kullanıcılar direkt onaylı.
            Onayli = !barinakMi,
            Aktif = true,
            KayitTarihi = DateTime.Now
        };
        // Şifrenin kendisini değil, özetini kaydediyoruz
        yeni.SifreHash = _sifreleyici.HashPassword(yeni, model.Sifre);

        _context.Kullanicis.Add(yeni);     // CRUD - CREATE
        await _context.SaveChangesAsync(); // INSERT komutu burada veritabanına gider

        // TempData: Yönlendirmeden sonraki sayfada BİR KEZ gösterilecek mesaj
        TempData["Mesaj"] = barinakMi
            ? "Kaydınız alındı. Barınak hesabınız yönetici onayından sonra ilan açabilecek. Giriş yapabilirsiniz."
            : "Kaydınız başarıyla oluşturuldu. Şimdi giriş yapabilirsiniz.";

        return RedirectToAction(nameof(Giris));
    }

    // -----------------------------------------------------------------------
    // AJAX: E-POSTA KULLANILIYOR MU?
    // Kayıt formunda e-posta kutusundan çıkınca (blur) jQuery bu adrese istek atar.
    // Sayfa yenilenmez; sadece küçük bir JSON cevabı döner: { "kullaniliyor": true }
    // -----------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> EmailKontrol(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Json(new { kullaniliyor = false });

        bool kayitli = await _context.Kullanicis.AnyAsync(k => k.Email == email.Trim().ToLower());
        return Json(new { kullaniliyor = kayitli });
    }

    // -----------------------------------------------------------------------
    // ÇIKIŞ
    // POST yapıyoruz (GET değil): Böylece başka bir site <img src="/Hesap/Cikis">
    // gibi bir hileyle kullanıcıyı habersizce çıkış yaptıramaz.
    // -----------------------------------------------------------------------
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); // Çerezi siler
        return RedirectToAction("Index", "Home");
    }

    // Giriş yapmış ama yetkisi olmayan biri (örn. kullanıcı admin paneline girmeye çalışırsa) buraya düşer.
    [HttpGet]
    public IActionResult ErisimEngellendi()
    {
        return View();
    }
}
