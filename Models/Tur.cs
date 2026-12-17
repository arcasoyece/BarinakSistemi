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

public partial class Tur
{
    public int TurId { get; set; }

    public string TurAdi { get; set; } = null!;

    // Bu türdeki hayvanlar (Tur 1 --- * Hayvan)
    public virtual ICollection<Hayvan> Hayvans { get; set; } = new List<Hayvan>();
}
