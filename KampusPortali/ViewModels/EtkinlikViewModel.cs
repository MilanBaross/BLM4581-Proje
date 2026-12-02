using System.ComponentModel.DataAnnotations;

namespace KampusPortali.ViewModels
{
    public class EtkinlikViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Başlık {2}-{1} karakter arasında olmalıdır.")]
        [Display(Name = "Başlık")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(2000, ErrorMessage = "Açıklama en fazla {1} karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; } = string.Empty;

        [Required(ErrorMessage = "Topluluk adı zorunludur.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Topluluk adı {2}-{1} karakter arasında olmalıdır.")]
        [Display(Name = "Topluluk")]
        public string ToplulukAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tarih zorunludur.")]
        [Display(Name = "Tarih")]
        public DateOnly? Tarih { get; set; }

        [Required(ErrorMessage = "Saat zorunludur.")]
        [Display(Name = "Saat")]
        public TimeOnly? Saat { get; set; }

        [StringLength(150, ErrorMessage = "Konum en fazla {1} karakter olabilir.")]
        [Display(Name = "Konum")]
        public string? Konum { get; set; }

        [Display(Name = "Harita Konumu (Bina)")]
        public int? MekanId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Bina seçildiyse konum boş bırakılabilir, kaydederken binanın adı yazılır.
            if (string.IsNullOrWhiteSpace(Konum) && MekanId == null)
            {
                yield return new ValidationResult(
                    "Konum yazın ya da haritadan bir bina seçin.",
                    new[] { nameof(Konum) });
            }
        }
    }
}
