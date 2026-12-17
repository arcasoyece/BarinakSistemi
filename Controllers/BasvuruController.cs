// ===========================================================================
// BAŞVURU CONTROLLER - Sadece sahiplenme başvurularıyla ilgili işlemler
//   Kullanıcı : Yap (AJAX), Basvurularim, IptalEt (AJAX)
//   Barınak   : Gelenler, DurumGuncelle (AJAX - Onayla / Reddet)
//
// İŞ KURALLARI:
//   1) Sadece "Sahiplendirilebilir" durumdaki hayvana başvuru yapılabilir.
//   2) Bir kullanıcı aynı hayvana yalnızca bir kez başvurabilir.
//   3) Kullanıcı sadece "Beklemede" olan KENDİ başvurusunu iptal edebilir.
//   4) Barınak sadece KENDİ hayvanlarına gelen başvuruları görür ve karar verir.
//   5) Bir başvuru onaylanınca: hayvan "Sahiplendirildi" olur ve aynı hayvana
//      gelen diğer bekleyen başvurular otomatik "Reddedildi" olur.
// ===========================================================================
using BarinakSistemi.Data;
using BarinakSistemi.Helpers;
using BarinakSistemi.Models;
using BarinakSistemi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BarinakSistemi.Controllers;

public class BasvuruController : Controller
{
    private readonly BarinakDbContext _context;

    public BasvuruController(BarinakDbContext context)
    {
        _context = context;
    }

    // =======================================================================
    // KULLANICI İŞLEMLERİ
    // =======================================================================

    // -----------------------------------------------------------------------
    // AJAX: BAŞVURU YAP (CREATE)
    // Hayvan detay sayfasındaki pencereden (modal) jQuery ile gönderilir.
    // -----------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Kullanici)]
    public async Task<IActionResult> Yap(BasvuruFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            // Hata mesajlarını toplayıp JSON olarak geri gönder
            var hata = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault();
            return Json(new { basarili = false, mesaj = hata ?? "Form geçersiz." });
        }

        var hayvan = await _context.Hayvans.FindAsync(model.HayvanId);
        if (hayvan == null)
            return Json(new { basarili = false, mesaj = "Hayvan bulunamadı." });

        // Kural 1
        if (hayvan.Durum != HayvanDurum.Sahiplendirilebilir)
            return Json(new { basarili = false, mesaj = "Bu hayvan artık sahiplendirilmiş." });

        int kullaniciId = User.KullaniciId();

        // Kural 2 (veritabanındaki UNIQUE kısıtı da ayrıca garanti eder)
        if (await _context.Basvurus.AnyAsync(b => b.HayvanId == model.HayvanId && b.KullaniciId == kullaniciId))
            return Json(new { basarili = false, mesaj = "Bu hayvana zaten başvurdunuz." });

        _context.Basvurus.Add(new Basvuru
        {
            HayvanId = model.HayvanId,
            KullaniciId = kullaniciId,
            Mesaj = model.Mesaj.Trim(),
            Durum = BasvuruDurum.Beklemede,
            BasvuruTarihi = DateTime.Now
        });
        await _context.SaveChangesAsync();

        return Json(new { basarili = true, mesaj = "Başvurunuz barınağa iletildi. Durumunu 'Başvurularım' sayfasından takip edebilirsiniz." });
    }

    // GET /Basvuru/Basvurularim -> Kullanıcının kendi başvuruları (READ)
    [Authorize(Roles = Roller.Kullanici)]
    public async Task<IActionResult> Basvurularim()
    {
        int kullaniciId = User.KullaniciId();

        var basvurular = await _context.Basvurus
            .Include(b => b.Hayvan).ThenInclude(h => h.Tur)      // Başvuru -> Hayvan -> Tür
            .Include(b => b.Hayvan).ThenInclude(h => h.Barinak)  // Başvuru -> Hayvan -> Barınak
            .Where(b => b.KullaniciId == kullaniciId)
            .OrderByDescending(b => b.BasvuruTarihi)
            .ToListAsync();

        return View(basvurular);
    }

    // -----------------------------------------------------------------------
    // AJAX: BAŞVURU İPTAL (DELETE)
    // -----------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Kullanici)]
    public async Task<IActionResult> IptalEt(int id)
    {
        var basvuru = await _context.Basvurus.FindAsync(id);

        // Kural 3: Başvuru yoksa veya bu kullanıcıya ait değilse işlem yapma
        if (basvuru == null || basvuru.KullaniciId != User.KullaniciId())
            return Json(new { basarili = false, mesaj = "Başvuru bulunamadı." });

        if (basvuru.Durum != BasvuruDurum.Beklemede)
            return Json(new { basarili = false, mesaj = "Sonuçlanmış başvuru iptal edilemez." });

        _context.Basvurus.Remove(basvuru);
        await _context.SaveChangesAsync();

        return Json(new { basarili = true, mesaj = "Başvurunuz iptal edildi." });
    }

    // =======================================================================
    // BARINAK İŞLEMLERİ
    // =======================================================================

    // GET /Basvuru/Gelenler -> Barınağın hayvanlarına gelen başvurular
    [Authorize(Roles = Roller.Barinak)]
    public async Task<IActionResult> Gelenler()
    {
        int barinakId = User.KullaniciId();

        var basvurular = await _context.Basvurus
            .Include(b => b.Hayvan)
            .Include(b => b.Kullanici) // Başvuran kişinin adı, telefonu
            .Where(b => b.Hayvan.BarinakId == barinakId) // Kural 4
            .OrderBy(b => b.Durum == BasvuruDurum.Beklemede ? 0 : 1) // Önce bekleyenler
            .ThenByDescending(b => b.BasvuruTarihi)
            .ToListAsync();

        return View(basvurular);
    }

    // -----------------------------------------------------------------------
    // AJAX: BAŞVURUYU ONAYLA / REDDET (UPDATE)
    // Barınak "Onayla" veya "Reddet" butonuna basınca jQuery buraya POST atar.
    // Dönen JSON'a göre tablodaki satırın durumu sayfa yenilenmeden değişir.
    // -----------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Barinak)]
    public async Task<IActionResult> DurumGuncelle(int id, string durum)
    {
        // Sadece iki değer kabul edilir
        if (durum != BasvuruDurum.Onaylandi && durum != BasvuruDurum.Reddedildi)
            return Json(new { basarili = false, mesaj = "Geçersiz durum." });

        var basvuru = await _context.Basvurus
            .Include(b => b.Hayvan)
            .FirstOrDefaultAsync(b => b.BasvuruId == id);

        // Kural 4: Başvuru bu barınağın hayvanına mı?
        if (basvuru == null || basvuru.Hayvan.BarinakId != User.KullaniciId())
            return Json(new { basarili = false, mesaj = "Başvuru bulunamadı." });

        if (basvuru.Durum != BasvuruDurum.Beklemede)
            return Json(new { basarili = false, mesaj = "Bu başvuru zaten sonuçlandırılmış." });

        basvuru.Durum = durum;

        // Otomatik reddedilen başvuruların Id'leri (ekranda da güncellemek için JS'e göndereceğiz)
        var otomatikReddedilenler = new List<int>();

        if (durum == BasvuruDurum.Onaylandi)
        {
            // Kural 5
            basvuru.Hayvan.Durum = HayvanDurum.Sahiplendirildi;

            var digerleri = await _context.Basvurus
                .Where(b => b.HayvanId == basvuru.HayvanId
                         && b.BasvuruId != basvuru.BasvuruId
                         && b.Durum == BasvuruDurum.Beklemede)
                .ToListAsync();

            foreach (var b in digerleri)
            {
                b.Durum = BasvuruDurum.Reddedildi;
                otomatikReddedilenler.Add(b.BasvuruId);
            }
        }

        // Tüm değişiklikler (başvuru, hayvan, diğer başvurular) TEK SaveChanges ile kaydedilir.
        // EF Core bunu tek bir "transaction" içinde yapar: ya hepsi kaydedilir ya hiçbiri.
        await _context.SaveChangesAsync();

        return Json(new
        {
            basarili = true,
            durum,
            otomatikReddedilenler,
            mesaj = durum == BasvuruDurum.Onaylandi
                ? $"Başvuru onaylandı. {basvuru.Hayvan.Ad} artık sahiplendirildi olarak işaretlendi."
                : "Başvuru reddedildi."
        });
    }
}
