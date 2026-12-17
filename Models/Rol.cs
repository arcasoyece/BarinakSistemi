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

public partial class Rol
{
    public int RolId { get; set; }

    public string RolAdi { get; set; } = null!;

    // Bir role ait kullanıcılar (Rol 1 --- * Kullanici)
    public virtual ICollection<Kullanici> Kullanicis { get; set; } = new List<Kullanici>();
}
