// ===========================================================================
// PANEL CONTROLLER - Admin'in ana sayfası (istatistikler) - SADECE ADMIN
// Sayfa önce boş kartlarla açılır, sonra jQuery AJAX ile /Panel/Istatistik
// adresinden sayıları çekip kartların içine yazar.
// ===========================================================================
using BarinakSistemi.Data;
using BarinakSistemi.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BarinakSistemi.Controllers;

[Authorize(Roles = Roller.Admin)]
public class PanelController : Controller
{
    private readonly BarinakDbContext _context;

    public PanelController(BarinakDbContext context)
    {
        _context = context;
    }

    // GET /Panel
    public IActionResult Index()
    {
        return View();
    }

    // AJAX: GET /Panel/Istatistik -> JSON
    [HttpGet]
    public async Task<IActionResult> Istatistik()
    {
        var sonuc = new
        {
            toplamHayvan = await _context.Hayvans.CountAsync(),
            sahiplendirilen = await _context.Hayvans.CountAsync(h => h.Durum == HayvanDurum.Sahiplendirildi),
            bekleyenBasvuru = await _context.Basvurus.CountAsync(b => b.Durum == BasvuruDurum.Beklemede),
            onayBekleyenBarinak = await _context.Kullanicis.CountAsync(k => k.Rol.RolAdi == Roller.Barinak && !k.Onayli),
            toplamKullanici = await _context.Kullanicis.CountAsync(k => k.Rol.RolAdi == Roller.Kullanici),

            // Türlere göre hayvan sayısı (GROUP BY)
            turDagilimi = await _context.Turs
                .Select(t => new { tur = t.TurAdi, adet = t.Hayvans.Count })
                .OrderByDescending(x => x.adet)
                .ToListAsync()
        };
        return Json(sonuc);
    }
}
