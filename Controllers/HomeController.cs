// ===========================================================================
// HOME CONTROLLER - Herkese açık ana sayfa
// ===========================================================================
using System.Diagnostics;
using BarinakSistemi.Data;
using BarinakSistemi.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BarinakSistemi.Controllers;

public class HomeController : Controller
{
    private readonly BarinakDbContext _context;

    public HomeController(BarinakDbContext context)
    {
        _context = context;
    }

    // GET / -> Ana sayfa: tanıtım + son eklenen 3 hayvan
    public async Task<IActionResult> Index()
    {
        var sonHayvanlar = await _context.Hayvans
            .Include(h => h.Tur)
            .Where(h => h.Durum == HayvanDurum.Sahiplendirilebilir)
            .OrderByDescending(h => h.EklenmeTarihi)
            .Take(3)
            .ToListAsync();

        // ViewBag: Controller'dan View'a küçük ek bilgiler taşımanın kolay yolu
        ViewBag.SahiplendirilenSayisi = await _context.Hayvans.CountAsync(h => h.Durum == HayvanDurum.Sahiplendirildi);

        return View(sonHayvanlar); // Views/Home/Index.cshtml gösterilir, listeyi "Model" olarak alır
    }

    // Beklenmeyen bir hata olursa gösterilen sayfa
    public IActionResult Hata()
    {
        ViewBag.IstekId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View();
    }
}
