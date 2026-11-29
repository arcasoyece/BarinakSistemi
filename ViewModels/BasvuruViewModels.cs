using System.ComponentModel.DataAnnotations;

namespace BarinakSistemi.ViewModels;

// Kullanıcının hayvan detay sayfasındaki pencereden (modal) gönderdiği başvuru formu.
// AJAX ile gönderilir.
public class BasvuruFormViewModel
{
    [Required]
    public int HayvanId { get; set; }

    [Required(ErrorMessage = "Lütfen kendinizden kısaca bahsedin.")]
    [StringLength(500, MinimumLength = 20, ErrorMessage = "Mesaj 20 ile 500 karakter arasında olmalı.")]
    public string Mesaj { get; set; } = "";
}
