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

public partial class Hayvan
{
    public int HayvanId { get; set; }

    public string Ad { get; set; } = null!;

    public int TurId { get; set; }

    public int BarinakId { get; set; }

    public int Yas { get; set; }

    public string Cinsiyet { get; set; } = null!;

    public string Sehir { get; set; } = null!;

    public string? Aciklama { get; set; }

    public string? FotoUrl { get; set; }

    public string Durum { get; set; } = null!;

    public DateTime EklenmeTarihi { get; set; }

    // İlanı açan barınak (BarinakId -> Kullanici.KullaniciId)
    public virtual Kullanici Barinak { get; set; } = null!;

    public virtual ICollection<Basvuru> Basvurus { get; set; } = new List<Basvuru>();

    public virtual ICollection<Favori> Favoris { get; set; } = new List<Favori>();

    public virtual Tur Tur { get; set; } = null!;
}
