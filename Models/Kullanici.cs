// ---------------------------------------------------------------------------
// BU DOSYA ELLE YAZILMADI. "Scaffold-DbContext" komutuyla veritabanındaki
// tablodan OTOMATİK üretildi (Database First). Tablodaki her sütun bir
// özelliğe (property), her yabancı anahtar bir "navigation" özelliğine dönüşür.
// Not: "Hayvans", "Basvurus" gibi garip çoğullar EF Core'un İngilizce
// çoğullaştırma kuralından gelir (sonuna -s ekler). Değiştirmedik ki
// komutu tekrar çalıştırınca aynı sonuç çıksın.
// ---------------------------------------------------------------------------
using System;
using System.Collections.Generic;

namespace BarinakSistemi.Models;

public partial class Kullanici
{
    public int KullaniciId { get; set; }

    public string AdSoyad { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string SifreHash { get; set; } = null!;

    // "string?" -> soru işareti, veritabanında NULL olabileceğini gösterir
    public string? Telefon { get; set; }

    public string? Sehir { get; set; }

    public int RolId { get; set; }

    public bool Onayli { get; set; }

    public bool Aktif { get; set; }

    public DateTime KayitTarihi { get; set; }

    // Kullanıcının yaptığı başvurular
    public virtual ICollection<Basvuru> Basvurus { get; set; } = new List<Basvuru>();

    // Kullanıcının favorileri
    public virtual ICollection<Favori> Favoris { get; set; } = new List<Favori>();

    // Kullanıcı bir barınaksa, açtığı hayvan ilanları (Hayvan.BarinakId üzerinden)
    public virtual ICollection<Hayvan> Hayvans { get; set; } = new List<Hayvan>();

    // Kullanıcının rolü (Kullanici * --- 1 Rol)
    public virtual Rol Rol { get; set; } = null!;
}
