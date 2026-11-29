// ===========================================================================
// VIEWMODEL NEDİR, NEDEN VAR?
// Model (Kullanici sınıfı) veritabanı tablosunun birebir karşılığıdır;
// içinde SifreHash, RolId, Onayli gibi kullanıcının formdan DOLDURMAMASI
// gereken alanlar var. Formu doğrudan Kullanici modeline bağlarsak kötü
// niyetli biri tarayıcıdan "Onayli=true" gönderip kendini onaylatabilir
// (buna "over-posting" saldırısı denir).
// Bu yüzden her form için SADECE o formdaki alanları içeren ayrı bir sınıf
// (ViewModel) yazıyoruz.
//
// [Required], [EmailAddress] gibi etiketlere "Data Annotation" denir.
// Hem sunucuda (ModelState.IsValid) hem tarayıcıda (jQuery Validation)
// otomatik doğrulama yapılmasını sağlarlar.
// ===========================================================================
using System.ComponentModel.DataAnnotations;

namespace BarinakSistemi.ViewModels;

public class GirisViewModel
{
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Sifre { get; set; } = "";

    // Giriş sonrası kullanıcıyı, girmeye çalıştığı sayfaya geri göndermek için
    public string? ReturnUrl { get; set; }
}

public class KayitViewModel
{
    [Required(ErrorMessage = "Ad soyad / barınak adı zorunludur.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "En az 3, en fazla 100 karakter olmalı.")]
    [Display(Name = "Ad Soyad / Barınak Adı")]
    public string AdSoyad { get; set; } = "";

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
    [StringLength(150)]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalı.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Sifre { get; set; } = "";

    [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
    [Compare(nameof(Sifre), ErrorMessage = "Şifreler eşleşmiyor.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre (Tekrar)")]
    public string SifreTekrar { get; set; } = "";

    [StringLength(20)]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [StringLength(50)]
    [Display(Name = "Şehir")]
    public string? Sehir { get; set; }

    // Kullanıcı yalnızca "Barinak" veya "Kullanici" seçebilir.
    // "Admin" seçeneği formda YOK ve controller'da da ayrıca engelleniyor.
    [Required(ErrorMessage = "Hesap türü seçin.")]
    [Display(Name = "Hesap Türü")]
    public string HesapTuru { get; set; } = "Kullanici";
}
