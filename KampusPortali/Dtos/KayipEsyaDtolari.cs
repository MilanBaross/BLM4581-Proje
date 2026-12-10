using System.ComponentModel.DataAnnotations;

namespace KampusPortali.Dtos
{
    public class KayipEsyaIstegi
    {
        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Başlık {2}-{1} karakter arasında olmalıdır.")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(1000, ErrorMessage = "Açıklama en fazla {1} karakter olabilir.")]
        public string Aciklama { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bulunan yer zorunludur.")]
        [StringLength(150, ErrorMessage = "Bulunan yer en fazla {1} karakter olabilir.")]
        public string BulunanYer { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bulunma tarihi zorunludur.")]
        public DateOnly? BulunmaTarihi { get; set; }

        public bool TeslimEdildiMi { get; set; }
    }

    public record KayipEsyaBilgisi(
        int Id,
        string Baslik,
        string Aciklama,
        string BulunanYer,
        DateOnly BulunmaTarihi,
        bool TeslimEdildiMi,
        int BildirenId,
        string BildirenAdi,
        bool DuzenleyebilirMi);
}
