// ===========================================================================
// KULLANICI CONTROLLER - Sadece kullanıcı yönetimi - SADECE ADMIN
//   Index             : Tüm kullanıcıları listele (rol filtresiyle)
//   OnayDegistir      : AJAX - Barınak hesabını onayla / onayı kaldır
//   AktiflikDegistir  : AJAX - Hesabı askıya al / aktifleştir
//
// NEDEN KULLANICI SİLMİYORUZ?
// Kullanıcının başvuruları, barınağın ilanları gibi bağlı kayıtları var.
// Silmek bu geçmişi bozar. Bunun yerine hesabı "pasif" yapıyoruz: kayıtlar
// durur ama kişi giriş yapamaz. Gerçek sistemlerde de böyle yapılır ("soft delete").
// ===========================================================================
using BarinakSistemi.Data;
using BarinakSistemi.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BarinakSistemi.Controllers;

[Authorize(Roles = Roller.Admin)]
public class KullaniciController : Controller
{
    private readonly BarinakDbContext _context;

    public KullaniciController(BarinakDbContext context)
    {
        _context = context;
    }

    // GET /Kullanici?rol=Barinak
    public async Task<IActionResult> Index(string? rol)
    {
        var sorgu = _context.Kullanicis.Include(k => k.Rol).AsQueryable();

        if (!string.IsNullOrEmpty(rol))
            sorgu = sorgu.Where(k => k.Rol.RolAdi == rol);

        ViewBag.SeciliRol = rol;

        var kullanicilar = await sorgu
            .OrderBy(k => k.Onayli)           // Önce onay bekleyenler (false < true)
            .ThenByDescending(k => k.KayitTarihi)
            .ToListAsync();

        return View(kullanicilar);
    }

    // -----------------------------------------------------------------------
    // AJAX: BARINAK ONAYLA / ONAYI KALDIR
    // -----------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OnayDegistir(int id)
    {
        var kullanici = await _context.Kullanicis.Include(k => k.Rol).FirstOrDefaultAsync(k => k.KullaniciId == id);
        if (kullanici == null)
            return Json(new { basarili = false, mesaj = "Kullanıcı bulunamadı." });

        // Onay mekanizması sadece barınaklar için anlamlı
        if (kullanici.Rol.RolAdi != Roller.Barinak)
            return Json(new { basarili = false, mesaj = "Sadece barınak hesapları onaylanabilir." });

        kullanici.Onayli = !kullanici.Onayli; // true ise false, false ise true yap
        await _context.SaveChangesAsync();

        return Json(new
        {
            basarili = true,
            onayli = kullanici.Onayli,
            mesaj = kullanici.Onayli ? $"{kullanici.AdSoyad} onaylandı." : $"{kullanici.AdSoyad} onayı kaldırıldı."
        });
    }

    // -----------------------------------------------------------------------
    // AJAX: HESABI AKTİF / PASİF YAP
    // -----------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AktiflikDegistir(int id)
    {
        // Admin kendi hesabını kapatırsa sisteme kimse yönetici olarak giremez
        if (id == User.KullaniciId())
            return Json(new { basarili = false, mesaj = "Kendi hesabınızı pasif yapamazsınız." });

        var kullanici = await _context.Kullanicis.FindAsync(id);
        if (kullanici == null)
            return Json(new { basarili = false, mesaj = "Kullanıcı bulunamadı." });

        kullanici.Aktif = !kullanici.Aktif;
        await _context.SaveChangesAsync();

        return Json(new
        {
            basarili = true,
            aktif = kullanici.Aktif,
            mesaj = kullanici.Aktif ? $"{kullanici.AdSoyad} aktifleştirildi." : $"{kullanici.AdSoyad} askıya alındı."
        });
    }
}
