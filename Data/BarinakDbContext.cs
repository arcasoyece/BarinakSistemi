// ---------------------------------------------------------------------------
// BU DOSYA DA "Scaffold-DbContext" komutuyla OTOMATİK üretildi.
//
// DbContext NEDİR?
// Uygulama ile veritabanı arasındaki "köprü"dür. SQL yazmak yerine
//    _context.Hayvans.Where(h => h.Sehir == "İstanbul").ToList()
// gibi C# kodu yazarız; Entity Framework bunu arka planda SQL'e çevirir
// (SELECT * FROM Hayvan WHERE Sehir = N'İstanbul').
//
// DbSet<T>: Her biri veritabanındaki bir tabloyu temsil eder.
// OnModelCreating: Tabloların sütun uzunlukları, ilişkileri, varsayılan
// değerleri gibi ayrıntıların C# tarafındaki karşılığıdır. EF Core bunları
// veritabanından okuyup buraya yazdı.
// ---------------------------------------------------------------------------
using System;
using System.Collections.Generic;
using BarinakSistemi.Models;
using Microsoft.EntityFrameworkCore;

namespace BarinakSistemi.Data;

public partial class BarinakDbContext : DbContext
{
    // Bağlantı ayarları (hangi sunucu, hangi veritabanı) dışarıdan,
    // Program.cs içinden "options" ile gelir. (--no-onconfiguring seçeneği sayesinde
    // bağlantı cümlesi kodun içine gömülmedi; appsettings.json'da duruyor.)
    public BarinakDbContext(DbContextOptions<BarinakDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Basvuru> Basvurus { get; set; }

    public virtual DbSet<Favori> Favoris { get; set; }

    public virtual DbSet<Hayvan> Hayvans { get; set; }

    public virtual DbSet<Kullanici> Kullanicis { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<Tur> Turs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Basvuru>(entity =>
        {
            entity.HasKey(e => e.BasvuruId).HasName("PK__Basvuru");

            entity.ToTable("Basvuru");

            entity.HasIndex(e => new { e.HayvanId, e.KullaniciId }, "UQ_Basvuru_Hayvan_Kullanici").IsUnique();

            entity.Property(e => e.BasvuruTarihi).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Durum).HasMaxLength(20);
            entity.Property(e => e.Mesaj).HasMaxLength(500);

            entity.HasOne(d => d.Hayvan).WithMany(p => p.Basvurus)
                .HasForeignKey(d => d.HayvanId)
                .HasConstraintName("FK_Basvuru_Hayvan");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.Basvurus)
                .HasForeignKey(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Basvuru_Kullanici");
        });

        modelBuilder.Entity<Favori>(entity =>
        {
            entity.HasKey(e => e.FavoriId).HasName("PK__Favori");

            entity.ToTable("Favori");

            entity.HasIndex(e => new { e.KullaniciId, e.HayvanId }, "UQ_Favori_Kullanici_Hayvan").IsUnique();

            entity.Property(e => e.EklenmeTarihi).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Hayvan).WithMany(p => p.Favoris)
                .HasForeignKey(d => d.HayvanId)
                .HasConstraintName("FK_Favori_Hayvan");

            entity.HasOne(d => d.Kullanici).WithMany(p => p.Favoris)
                .HasForeignKey(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Favori_Kullanici");
        });

        modelBuilder.Entity<Hayvan>(entity =>
        {
            entity.HasKey(e => e.HayvanId).HasName("PK__Hayvan");

            entity.ToTable("Hayvan");

            entity.Property(e => e.Aciklama).HasMaxLength(1000);
            entity.Property(e => e.Ad).HasMaxLength(50);
            entity.Property(e => e.Cinsiyet).HasMaxLength(10);
            entity.Property(e => e.Durum).HasMaxLength(30);
            entity.Property(e => e.EklenmeTarihi).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.FotoUrl).HasMaxLength(500);
            entity.Property(e => e.Sehir).HasMaxLength(50);

            entity.HasOne(d => d.Barinak).WithMany(p => p.Hayvans)
                .HasForeignKey(d => d.BarinakId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Hayvan_Kullanici");

            entity.HasOne(d => d.Tur).WithMany(p => p.Hayvans)
                .HasForeignKey(d => d.TurId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Hayvan_Tur");
        });

        modelBuilder.Entity<Kullanici>(entity =>
        {
            entity.HasKey(e => e.KullaniciId).HasName("PK__Kullanici");

            entity.ToTable("Kullanici");

            entity.HasIndex(e => e.Email, "UQ__Kullanici_Email").IsUnique();

            entity.Property(e => e.AdSoyad).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.KayitTarihi).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.Sehir).HasMaxLength(50);
            entity.Property(e => e.SifreHash).HasMaxLength(255);
            entity.Property(e => e.Telefon).HasMaxLength(20);

            entity.HasOne(d => d.Rol).WithMany(p => p.Kullanicis)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Kullanici_Rol");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.RolId).HasName("PK__Rol");

            entity.ToTable("Rol");

            entity.HasIndex(e => e.RolAdi, "UQ__Rol_RolAdi").IsUnique();

            entity.Property(e => e.RolAdi).HasMaxLength(30);
        });

        modelBuilder.Entity<Tur>(entity =>
        {
            entity.HasKey(e => e.TurId).HasName("PK__Tur");

            entity.ToTable("Tur");

            entity.HasIndex(e => e.TurAdi, "UQ__Tur_TurAdi").IsUnique();

            entity.Property(e => e.TurAdi).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
