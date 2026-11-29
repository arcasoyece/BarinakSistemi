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

public partial class Basvuru
{
    public int BasvuruId { get; set; }

    public int HayvanId { get; set; }

    public int KullaniciId { get; set; }

    public string Mesaj { get; set; } = null!;

    public string Durum { get; set; } = null!;

    public DateTime BasvuruTarihi { get; set; }

    public virtual Hayvan Hayvan { get; set; } = null!;

    public virtual Kullanici Kullanici { get; set; } = null!;
}
