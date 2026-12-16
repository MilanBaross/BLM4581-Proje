using System.Security.Claims;
using KampusPortali.Models;

namespace KampusPortali.Yardimcilar
{
    // İlanı sadece ekleyen kişi ya da Yönetici değiştirebilir.
    // Sayfalar ve API aynı kuralı buradan kullanır.
    public static class KayipEsyaYetkisi
    {
        public static bool DegistirebilirMi(KayipEsya ilan, ClaimsPrincipal kullanici)
        {
            var sahibiMi = int.TryParse(kullanici.FindFirstValue(ClaimTypes.NameIdentifier), out var kullaniciId)
                && ilan.BildirenKullaniciId == kullaniciId;

            return sahibiMi || kullanici.IsInRole(Roller.Yonetici);
        }
    }
}
