using System.ComponentModel.DataAnnotations;
using BarinakSistemi.Models;

namespace BarinakSistemi.ViewModels;

// ---------------------------------------------------------------------------
// Barınağın hayvan eklerken / düzenlerken doldurduğu form.
// BarinakId ve Durum formda YOK: BarinakId'yi giriş yapan kişiden alıyoruz,
// böylece bir barınak başka bir barınak adına ilan açamaz.
// ---------------------------------------------------------------------------
public class HayvanFormViewModel
{
    public int HayvanId { get; set; } // Düzenlemede dolu, eklemede 0

    [Required(ErrorMessage = "Hayvanın adı zorunludur.")]
    [StringLength(50, ErrorMessage = "En fazla 50 karakter.")]
    [Display(Name = "Adı")]
    public string Ad { get; set; } = "";

    [Required(ErrorMessage = "Tür seçin.")]
    [Display(Name = "Türü")]
    public int? TurId { get; set; }

    [Required(ErrorMessage = "Yaş zorunludur.")]
    [Range(0, 30, ErrorMessage = "Yaş 0 ile 30 arasında olmalı.")]
    [Display(Name = "Yaşı")]
    public int? Yas { get; set; }

    [Required(ErrorMessage = "Cinsiyet seçin.")]
    [RegularExpression("^(Dişi|Erkek)$", ErrorMessage = "Geçersiz cinsiyet.")]
    [Display(Name = "Cinsiyeti")]
    public string Cinsiyet { get; set; } = "";

    [Required(ErrorMessage = "Şehir zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Şehir")]
    public string Sehir { get; set; } = "";

    [StringLength(1000, ErrorMessage = "En fazla 1000 karakter.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [Url(ErrorMessage = "Geçerli bir adres girin (https://...).")]
    [StringLength(500)]
    [Display(Name = "Fotoğraf Adresi (URL)")]
    public string? FotoUrl { get; set; }
}

// ---------------------------------------------------------------------------
// Hayvan kartlarını (liste) göstermek için. Favoriye eklenmiş mi bilgisini de
// taşır ki kalp ikonu dolu mu boş mu gösterilsin.
// ---------------------------------------------------------------------------
public class HayvanKartViewModel
{
    public Hayvan Hayvan { get; set; } = null!;
    public bool FavorideMi { get; set; }
}

// Hayvan detay sayfası için
public class HayvanDetayViewModel
{
    public Hayvan Hayvan { get; set; } = null!;
    public bool FavorideMi { get; set; }
    public bool ZatenBasvurdu { get; set; }   // Kullanıcı bu hayvana daha önce başvurdu mu?
}
