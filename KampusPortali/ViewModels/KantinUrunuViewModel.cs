using System.ComponentModel.DataAnnotations;
using System.Globalization;
using KampusPortali.Models;

namespace KampusPortali.ViewModels
{
    public class KantinUrunuViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Kantin seçiniz.")]
        [Display(Name = "Kantin")]
        public int? MekanId { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(80, MinimumLength = 2, ErrorMessage = "Ürün adı {2}-{1} karakter arasında olmalıdır.")]
        [Display(Name = "Ürün Adı")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori seçiniz.")]
        [Display(Name = "Kategori")]
        public UrunKategorisi? Kategori { get; set; }

        [Required(ErrorMessage = "Fiyat zorunludur.")]
        [Display(Name = "Fiyat (₺)")]
        public string Fiyat { get; set; } = string.Empty;

        [Display(Name = "Satışta")]
        public bool MevcutMu { get; set; } = true;

        public decimal? FiyatDegeri =>
            decimal.TryParse(Fiyat?.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var fiyat)
                ? fiyat
                : null;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(Fiyat))
            {
                yield break;
            }

            if (FiyatDegeri is not decimal fiyat)
            {
                yield return new ValidationResult("Fiyatı 45 ya da 42,50 biçiminde yazın.", new[] { nameof(Fiyat) });
            }
            else if (fiyat < 0 || fiyat > 10000)
            {
                yield return new ValidationResult("Fiyat 0 ile 10000 arasında olmalıdır.", new[] { nameof(Fiyat) });
            }
            else if (decimal.Round(fiyat, 2) != fiyat)
            {
                yield return new ValidationResult("Fiyatta virgülden sonra en fazla 2 basamak olabilir.", new[] { nameof(Fiyat) });
            }
        }
    }
}
