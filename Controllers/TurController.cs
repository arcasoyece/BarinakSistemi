// ===========================================================================
// TÜR CONTROLLER - Sadece hayvan türleri (Kedi, Köpek...) - SADECE ADMIN
// Klasik CRUD örneği: Index (Read), Ekle (Create), Duzenle (Update), Sil (Delete)
// ===========================================================================
using BarinakSistemi.Data;
using BarinakSistemi.Helpers;
using BarinakSistemi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BarinakSistemi.Controllers;

[Authorize(Roles = Roller.Admin)] // Sınıfın tamamı sadece Admin'e açık
public class TurController : Controller
{
    private readonly BarinakDbContext _context;

    public TurController(BarinakDbContext context)
    {
        _context = context;
    }

    // READ - GET /Tur
    public async Task<IActionResult> Index()
    {
        var turler = await _context.Turs
            .Include(t => t.Hayvans) // Her türde kaç hayvan olduğunu göstermek için
            .OrderBy(t => t.TurAdi)
            .ToListAsync();
        return View(turler);
    }

    // CREATE - GET /Tur/Ekle
    [HttpGet]
    public IActionResult Ekle()
    {
        return View(new Tur());
    }

    // CREATE - POST /Tur/Ekle
    // [Bind("TurAdi")]: Formdan SADECE TurAdi alanını kabul et (over-posting koruması).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle([Bind("TurAdi")] Tur tur)
    {
        tur.TurAdi = (tur.TurAdi ?? "").Trim();
        TurAdiniDogrula(tur.TurAdi);

        if (await _context.Turs.AnyAsync(t => t.TurAdi == tur.TurAdi))
            ModelState.AddModelError(nameof(Tur.TurAdi), "Bu tür zaten var.");

        if (!ModelState.IsValid)
            return View(tur);

        _context.Turs.Add(tur);
        await _context.SaveChangesAsync();
        TempData["Mesaj"] = $"'{tur.TurAdi}' türü eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // UPDATE - GET /Tur/Duzenle/2
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var tur = await _context.Turs.FindAsync(id);
        if (tur == null)
            return NotFound();
        return View(tur);
    }

    // UPDATE - POST /Tur/Duzenle/2
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, [Bind("TurId,TurAdi")] Tur form)
    {
        if (id != form.TurId)
            return BadRequest();

        var tur = await _context.Turs.FindAsync(id);
        if (tur == null)
            return NotFound();

        form.TurAdi = (form.TurAdi ?? "").Trim();
        TurAdiniDogrula(form.TurAdi);

        if (await _context.Turs.AnyAsync(t => t.TurAdi == form.TurAdi && t.TurId != id))
            ModelState.AddModelError(nameof(Tur.TurAdi), "Bu tür zaten var.");

        if (!ModelState.IsValid)
            return View(form);

        tur.TurAdi = form.TurAdi;
        await _context.SaveChangesAsync();
        TempData["Mesaj"] = "Tür güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // DELETE - POST /Tur/Sil/2
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var tur = await _context.Turs.Include(t => t.Hayvans).FirstOrDefaultAsync(t => t.TurId == id);
        if (tur == null)
            return NotFound();

        // İŞ KURALI: İçinde hayvan kayıtlı olan tür silinemez (veritabanındaki FK de buna izin vermez)
        if (tur.Hayvans.Any())
        {
            TempData["Hata"] = $"'{tur.TurAdi}' türüne kayıtlı {tur.Hayvans.Count} hayvan var, silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _context.Turs.Remove(tur);
        await _context.SaveChangesAsync();
        TempData["Mesaj"] = $"'{tur.TurAdi}' türü silindi.";
        return RedirectToAction(nameof(Index));
    }

    // Scaffold edilen Tur modelinde [Required] etiketi yok (otomatik üretilen dosyayı
    // elle değiştirmek istemedik), bu yüzden doğrulamayı burada elle yapıyoruz.
    private void TurAdiniDogrula(string turAdi)
    {
        // ASP.NET'in kendi ürettiği İngilizce "field is required" mesajını kaldırıp Türkçesini ekliyoruz
        ModelState.Remove(nameof(Tur.TurAdi));

        if (string.IsNullOrWhiteSpace(turAdi))
            ModelState.AddModelError(nameof(Tur.TurAdi), "Tür adı zorunludur.");
        else if (turAdi.Length > 50)
            ModelState.AddModelError(nameof(Tur.TurAdi), "Tür adı en fazla 50 karakter olabilir.");
    }
}
