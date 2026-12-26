using System.ComponentModel.DataAnnotations;

namespace KampusPortali.ViewModels
{
    public class ProfilViewModel
    {
        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ad {2}-{1} karakter arasında olmalıdır.")]
        [RegularExpression(@"^[a-zA-ZçÇğĞıİöÖşŞüÜ ]+$", ErrorMessage = "Ad yalnızca harf içerebilir.")]
        [Display(Name = "Ad")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Soyad {2}-{1} karakter arasında olmalıdır.")]
        [RegularExpression(@"^[a-zA-ZçÇğĞıİöÖşŞüÜ ]+$", ErrorMessage = "Soyad yalnızca harf içerebilir.")]
        [Display(Name = "Soyad")]
        public string Soyad { get; set; } = string.Empty;

        [RegularExpression(@"^\d{8,11}$", ErrorMessage = "Öğrenci numarası 8-11 haneli rakamlardan oluşmalıdır.")]
        [Display(Name = "Öğrenci No (personel boş bırakabilir)")]
        public string? OgrenciNo { get; set; }
    }
}
