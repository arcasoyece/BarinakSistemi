// ===========================================================================
// HAYVAN CONTROLLER - Sadece hayvan ilanlarıyla ilgili işlemler
//   Herkes          : Index (liste + AJAX filtre), Detay
//   Barınak         : Hayvanlarim, Ekle, Duzenle, Sil  (CRUD)
//   Admin           : Denetim (tüm ilanlar), Sil (uygunsuz ilanı kaldırma)
//
// YETKİLENDİRME NASIL YAPILIYOR?
//   [Authorize(Roles = "Barinak")] -> Bu metoda sadece Barınak rolündekiler girebilir.
//   Giriş yapmamışsa giriş sayfasına, rolü uymuyorsa "Erişim Engellendi" sayfasına gider.
//   AYRICA: Rol kontrolü yetmez! Bir barınak, adres çubuğuna /Hayvan/Duzenle/5 yazarak
//   BAŞKA bir barınağın hayvanını düzenlemeye çalışabilir. Bu yüzden her düzenleme/silmede
//   "bu hayvan gerçekten senin mi?" (sahiplik) kontrolü yapıyoruz.
// ===========================================================================
using BarinakSistemi.Data;
using BarinakSistemi.Helpers;
using BarinakSistemi.Models;
using BarinakSistemi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BarinakSistemi.Controllers;

public class HayvanController : Controller
{
    private readonly BarinakDbContext _context;

    public HayvanController(BarinakDbContext context)
    {
        _context = context;
    }

    // =======================================================================
    // HERKESE AÇIK SAYFALAR
    // =======================================================================

    // GET /Hayvan -> Sahiplendirilebilir hayvanlar + filtre alanları
    public async Task<IActionResult> Index()
    {
        // Filtre açılır listelerini doldur
        ViewBag.Turler = new SelectList(await _context.Turs.OrderBy(t => t.TurAdi).ToListAsync(), "TurId", "TurAdi");
        ViewBag.Sehirler = await _context.Hayvans
            .Where(h => h.Durum == HayvanDurum.Sahiplendirilebilir)
            .Select(h => h.Sehir).Distinct().OrderBy(s => s).ToListAsync();

        // Sayfa ilk açıldığında filtresiz liste gösterilir
        var kartlar = await KartlariGetir(null, null, null, null);
        return View(kartlar);
    }

    // -----------------------------------------------------------------------
    // AJAX: FİLTRELEME
    // Kullanıcı tür/şehir/cinsiyet seçtikçe veya arama kutusuna yazdıkça jQuery
    // bu adrese istek atar: /Hayvan/Filtrele?turId=1&sehir=İstanbul
    // Tüm sayfayı değil, sadece kartların HTML'ini (PartialView) döndürüyoruz.
    // jQuery bu HTML'i sayfadaki #hayvanListesi kutusunun içine koyar.
    // -----------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Filtrele(int? turId, string? sehir, string? cinsiyet, string? arama)
    {
        var kartlar = await KartlariGetir(turId, sehir, cinsiyet, arama);
        return PartialView("_HayvanKartlari", kartlar);
    }

    // Index ve Filtrele aynı sorguyu kullandığı için ortak metoda çıkardık (kod tekrarı olmasın).
    private async Task<List<HayvanKartViewModel>> KartlariGetir(int? turId, string? sehir, string? cinsiyet, string? arama)
    {
        // IQueryable: Sorgu henüz veritabanına GİTMEDİ; koşulları adım adım ekliyoruz.
        IQueryable<Hayvan> sorgu = _context.Hayvans
            .Include(h => h.Tur)
            .Include(h => h.Barinak)
            .Where(h => h.Durum == HayvanDurum.Sahiplendirilebilir);

        if (turId.HasValue)
            sorgu = sorgu.Where(h => h.TurId == turId.Value);
        if (!string.IsNullOrWhiteSpace(sehir))
            sorgu = sorgu.Where(h => h.Sehir == sehir);
        if (!string.IsNullOrWhiteSpace(cinsiyet))
            sorgu = sorgu.Where(h => h.Cinsiyet == cinsiyet);
        if (!string.IsNullOrWhiteSpace(arama))
            sorgu = sorgu.Where(h => h.Ad.Contains(arama) || (h.Aciklama != null && h.Aciklama.Contains(arama)));

        // ToListAsync() çağrıldığı AN tek bir SQL sorgusu oluşup çalışır.
        var hayvanlar = await sorgu.OrderByDescending(h => h.EklenmeTarihi).ToListAsync();

        var favoriIdleri = await FavoriIdleriniGetir();

        return hayvanlar.Select(h => new HayvanKartViewModel
        {
            Hayvan = h,
            FavorideMi = favoriIdleri.Contains(h.HayvanId)
        }).ToList();
    }

    // Giriş yapan "Kullanıcı" rolündeyse favorilediği hayvanların Id'lerini getirir (kalp dolu görünsün diye).
    private async Task<HashSet<int>> FavoriIdleriniGetir()
    {
        if (!User.IsInRole(Roller.Kullanici))
            return new HashSet<int>();

        int kullaniciId = User.KullaniciId();
        var idler = await _context.Favoris
            .Where(f => f.KullaniciId == kullaniciId)
            .Select(f => f.HayvanId)
            .ToListAsync();
        return idler.ToHashSet();
    }

    // GET /Hayvan/Detay/5
    public async Task<IActionResult> Detay(int id)
    {
        var hayvan = await _context.Hayvans
            .Include(h => h.Tur)
            .Include(h => h.Barinak)
            .FirstOrDefaultAsync(h => h.HayvanId == id);

        if (hayvan == null)
            return NotFound(); // 404 sayfası

        int kullaniciId = User.KullaniciId();
        var model = new HayvanDetayViewModel
        {
            Hayvan = hayvan,
            FavorideMi = (await FavoriIdleriniGetir()).Contains(id),
            ZatenBasvurdu = await _context.Basvurus.AnyAsync(b => b.HayvanId == id && b.KullaniciId == kullaniciId)
        };
        return View(model);
    }

    // =======================================================================
    // BARINAK SAYFALARI (CRUD)
    // =======================================================================

    // GET /Hayvan/Hayvanlarim -> Barınağın kendi ilanları (READ)
    [Authorize(Roles = Roller.Barinak)]
    public async Task<IActionResult> Hayvanlarim()
    {
        int barinakId = User.KullaniciId();

        ViewBag.Onayli = await BarinakOnayliMi();

        var hayvanlar = await _context.Hayvans
            .Include(h => h.Tur)
            .Include(h => h.Basvurus) // Her hayvana kaç başvuru geldiğini göstermek için
            .Where(h => h.BarinakId == barinakId) // SADECE kendi hayvanları
            .OrderByDescending(h => h.EklenmeTarihi)
            .ToListAsync();

        return View(hayvanlar);
    }

    // GET /Hayvan/Ekle -> Boş form (CREATE)
    [HttpGet]
    [Authorize(Roles = Roller.Barinak)]
    public async Task<IActionResult> Ekle()
    {
        // İŞ KURALI: Onaylanmamış barınak ilan açamaz
        if (!await BarinakOnayliMi())
        {
            TempData["Hata"] = "Hesabınız henüz yönetici tarafından onaylanmadı. Onaydan sonra ilan açabilirsiniz.";
            return RedirectToAction(nameof(Hayvanlarim));
        }

        await TurListesiniHazirla();
        // Varsayılan şehir olarak barınağın şehrini öner
        var barinak = await _context.Kullanicis.FindAsync(User.KullaniciId());
        return View(new HayvanFormViewModel { Sehir = barinak?.Sehir ?? "" });
    }

    // POST /Hayvan/Ekle
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Barinak)]
    public async Task<IActionResult> Ekle(HayvanFormViewModel model)
    {
        // Onay kontrolünü POST'ta da yapıyoruz: biri formu atlayıp doğrudan POST gönderebilir.
        if (!await BarinakOnayliMi())
            return Forbid(); // 403 -> Erişim Engellendi sayfası

        if (!ModelState.IsValid)
        {
            await TurListesiniHazirla();
            return View(model);
        }

        var hayvan = new Hayvan
        {
            Ad = model.Ad.Trim(),
            TurId = model.TurId!.Value,
            Yas = model.Yas!.Value,
            Cinsiyet = model.Cinsiyet,
            Sehir = model.Sehir.Trim(),
            Aciklama = model.Aciklama,
            FotoUrl = model.FotoUrl,
            BarinakId = User.KullaniciId(),             // Formdan DEĞİL, oturumdan alınıyor (güvenlik)
            Durum = HayvanDurum.Sahiplendirilebilir,   // Yeni ilan her zaman sahiplendirilebilir başlar
            EklenmeTarihi = DateTime.Now
        };

        _context.Hayvans.Add(hayvan);
        await _context.SaveChangesAsync(); // INSERT INTO Hayvan ...

        TempData["Mesaj"] = $"{hayvan.Ad} ilanı yayınlandı.";
        return RedirectToAction(nameof(Hayvanlarim));
    }

    // GET /Hayvan/Duzenle/5 (UPDATE)
    [HttpGet]
    [Authorize(Roles = Roller.Barinak)]
    public async Task<IActionResult> Duzenle(int id)
    {
        var hayvan = await _context.Hayvans.FindAsync(id);
        if (hayvan == null)
            return NotFound();

        // SAHİPLİK KONTROLÜ: Başka barınağın hayvanını düzenleyemez
        if (hayvan.BarinakId != User.KullaniciId())
            return Forbid();

        await TurListesiniHazirla();

        // Veritabanı modelini form modeline kopyala
        var model = new HayvanFormViewModel
        {
            HayvanId = hayvan.HayvanId,
            Ad = hayvan.Ad,
            TurId = hayvan.TurId,
            Yas = hayvan.Yas,
            Cinsiyet = hayvan.Cinsiyet,
            Sehir = hayvan.Sehir,
            Aciklama = hayvan.Aciklama,
            FotoUrl = hayvan.FotoUrl
        };
        return View(model);
    }

    // POST /Hayvan/Duzenle/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Barinak)]
    public async Task<IActionResult> Duzenle(int id, HayvanFormViewModel model)
    {
        if (id != model.HayvanId)
            return BadRequest();

        var hayvan = await _context.Hayvans.FindAsync(id);
        if (hayvan == null)
            return NotFound();
        if (hayvan.BarinakId != User.KullaniciId())
            return Forbid();

        if (!ModelState.IsValid)
        {
            await TurListesiniHazirla();
            return View(model);
        }

        // Sadece formdaki alanları güncelliyoruz; BarinakId ve Durum değişmez
        hayvan.Ad = model.Ad.Trim();
        hayvan.TurId = model.TurId!.Value;
        hayvan.Yas = model.Yas!.Value;
        hayvan.Cinsiyet = model.Cinsiyet;
        hayvan.Sehir = model.Sehir.Trim();
        hayvan.Aciklama = model.Aciklama;
        hayvan.FotoUrl = model.FotoUrl;

        // EF Core hangi alanların değiştiğini kendisi takip eder; sadece onlar için UPDATE yazar.
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = $"{hayvan.Ad} güncellendi.";
        return RedirectToAction(nameof(Hayvanlarim));
    }

    // -----------------------------------------------------------------------
    // AJAX: SİL (DELETE)
    // Barınak kendi ilanını, Admin ise herhangi bir ilanı silebilir.
    // jQuery önce "Emin misiniz?" diye sorar, sonra buraya POST atar.
    // JSON cevap döner; başarılıysa satır sayfa yenilenmeden tablodan kaldırılır.
    // -----------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roller.Barinak + "," + Roller.Admin)] // İki rolden biri yeterli
    public async Task<IActionResult> Sil(int id)
    {
        var hayvan = await _context.Hayvans.FindAsync(id);
        if (hayvan == null)
            return Json(new { basarili = false, mesaj = "İlan bulunamadı." });

        // Barınaksa sadece kendi ilanını silebilir. Admin her ilanı silebilir (denetim yetkisi).
        if (User.IsInRole(Roller.Barinak) && hayvan.BarinakId != User.KullaniciId())
            return Forbid();

        // İŞ KURALI: Sahiplendirilmiş hayvanın kaydı geçmiş için saklanır, barınak silemez.
        if (User.IsInRole(Roller.Barinak) && hayvan.Durum == HayvanDurum.Sahiplendirildi)
            return Json(new { basarili = false, mesaj = "Sahiplendirilmiş hayvanın kaydı silinemez." });

        _context.Hayvans.Remove(hayvan);
        // Veritabanındaki ON DELETE CASCADE sayesinde bu hayvana ait başvurular ve favoriler de silinir.
        await _context.SaveChangesAsync();

        return Json(new { basarili = true, mesaj = $"{hayvan.Ad} ilanı silindi." });
    }

    // =======================================================================
    // ADMİN: İLAN DENETİMİ
    // =======================================================================

    // GET /Hayvan/Denetim -> Tüm barınakların tüm ilanları
    [Authorize(Roles = Roller.Admin)]
    public async Task<IActionResult> Denetim()
    {
        var hayvanlar = await _context.Hayvans
            .Include(h => h.Tur)
            .Include(h => h.Barinak)
            .OrderByDescending(h => h.EklenmeTarihi)
            .ToListAsync();
        return View(hayvanlar);
    }

    // =======================================================================
    // YARDIMCI METOTLAR (private: dışarıdan adresle çağrılamaz)
    // =======================================================================

    // Barınağın onay durumunu HER SEFERİNDE veritabanından okuyoruz. Çereze yazmadık
    // çünkü admin onayladığında barınağın tekrar giriş yapmasına gerek kalmasın.
    private async Task<bool> BarinakOnayliMi()
    {
        int id = User.KullaniciId();
        return await _context.Kullanicis.AnyAsync(k => k.KullaniciId == id && k.Onayli);
    }

    private async Task TurListesiniHazirla()
    {
        ViewBag.Turler = new SelectList(await _context.Turs.OrderBy(t => t.TurAdi).ToListAsync(), "TurId", "TurAdi");
    }
}
