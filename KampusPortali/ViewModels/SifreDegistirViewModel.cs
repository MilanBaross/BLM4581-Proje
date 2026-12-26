using System.ComponentModel.DataAnnotations;

namespace KampusPortali.ViewModels
{
    public class SifreDegistirViewModel
    {
        [Required(ErrorMessage = "Mevcut şifre zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mevcut Şifre")]
        public string MevcutSifre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni şifre zorunludur.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Şifre en az {2} karakter olmalıdır.")]
        [RegularExpression(@"^(?=.*[a-zçğıöşü])(?=.*\d).+$", ErrorMessage = "Şifre en az bir küçük harf ve bir rakam içermelidir.")]
        [DataType(DataType.Password)]
        [Display(Name = "Yeni Şifre")]
        public string YeniSifre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
        [Compare(nameof(YeniSifre), ErrorMessage = "Şifreler eşleşmiyor.")]
        [DataType(DataType.Password)]
        [Display(Name = "Yeni Şifre (Tekrar)")]
        public string YeniSifreTekrar { get; set; } = string.Empty;
    }
}
