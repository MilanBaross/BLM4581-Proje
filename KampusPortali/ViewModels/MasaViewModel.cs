using System.ComponentModel.DataAnnotations;

namespace KampusPortali.ViewModels
{
    public class MasaViewModel
    {
        [Required(ErrorMessage = "Masa numarası zorunludur.")]
        [StringLength(20, ErrorMessage = "Masa numarası en fazla {1} karakter olabilir.")]
        [Display(Name = "Masa No")]
        public string MasaNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kat zorunludur.")]
        [Range(-2, 10, ErrorMessage = "Kat {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Kat")]
        public int? Kat { get; set; }

        [Required(ErrorMessage = "Kapasite zorunludur.")]
        [Range(1, 12, ErrorMessage = "Kapasite {1} ile {2} arasında olmalıdır.")]
        [Display(Name = "Kapasite")]
        public int? Kapasite { get; set; } = 1;

        [Display(Name = "Priz var")]
        public bool PrizVarMi { get; set; }

        [Display(Name = "Kullanımda mı?")]
        public bool AktifMi { get; set; } = true;
    }
}
