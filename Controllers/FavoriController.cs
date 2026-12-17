// ===========================================================================
// FAVORİ CONTROLLER - Sadece favori işlemleri (Kullanıcı rolü)
//   Index    : Favorilerim sayfası
//   Degistir : AJAX - kalp ikonuna basınca favoriye ekler veya çıkarır
// Sınıfın üstündeki [Authorize] TÜM metotlara uygulanır.
// ===========================================================================
using BarinakSistemi.Data;
using BarinakSistemi.Helpers;
using BarinakSistemi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BarinakSistemi.Controllers;

[Authorize(Roles = Roller.Kullanici)]
public class FavoriController : Controller
{
    private readonly BarinakDbContext _context;

    public FavoriController(BarinakDbContext context)
    {
        _context = context;
    }

    // GET /Favori -> Favorilerim
    public async Task<IActionResult> Index()
    {
        int kullaniciId = User.KullaniciId();

        var favoriler = await _context.Favoris
            .Include(f => f.Hayvan).ThenInclude(h => h.Tur)
            .Where(f => f.KullaniciId == kullaniciId)
            .OrderByDescending(f => f.EklenmeTarihi)
            .ToListAsync();

        return View(favoriler);
    }

    // -----------------------------------------------------------------------
    // AJAX: FAVORİ EKLE / ÇIKAR
    // Favorideyse çıkarır (DELETE), değilse ekler (CREATE). "Toggle" mantığı.
    // Cevap: { basarili: true, favoride: true/false, toplam: 3 }
    // JavaScript bu cevaba göre kalp ikonunu doldurur/boşaltır ve menüdeki
    // favori sayacını günceller (DOM manipülasyonu).
    // -----------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Degistir(int hayvanId)
    {
        int kullaniciId = User.KullaniciId();

        if (!await _context.Hayvans.AnyAsync(h => h.HayvanId == hayvanId))
            return Json(new { basarili = false, mesaj = "Hayvan bulunamadı." });

        var mevcut = await _context.Favoris
            .FirstOrDefaultAsync(f => f.KullaniciId == kullaniciId && f.HayvanId == hayvanId);

        bool favoride;
        if (mevcut != null)
        {
            _context.Favoris.Remove(mevcut);
            favoride = false;
        }
        else
        {
            _context.Favoris.Add(new Favori
            {
                KullaniciId = kullaniciId,
                HayvanId = hayvanId,
                EklenmeTarihi = DateTime.Now
            });
            favoride = true;
        }
        await _context.SaveChangesAsync();

        int toplam = await _context.Favoris.CountAsync(f => f.KullaniciId == kullaniciId);
        return Json(new { basarili = true, favoride, toplam });
    }

    // AJAX: Menüdeki favori sayacı için (sayfa açılınca çağrılır)
    [HttpGet]
    public async Task<IActionResult> Sayi()
    {
        int kullaniciId = User.KullaniciId();
        return Json(new { toplam = await _context.Favoris.CountAsync(f => f.KullaniciId == kullaniciId) });
    }
}
