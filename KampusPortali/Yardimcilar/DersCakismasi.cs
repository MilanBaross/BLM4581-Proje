using KampusPortali.Data;
using KampusPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Yardimcilar
{
    // Ders eklerken/düzenlerken aynı gün ve saatte aynı derslikte ya da aynı
    // akademisyende başka ders olup olmadığını bulur. Çakışma yoksa null döner.
    public static class DersCakismasi
    {
        public static async Task<string?> BulAsync(ApplicationDbContext context, Ders ders)
        {
            if (ders.DerslikId == null && ders.AkademisyenId == null)
            {
                return null;
            }

            var cakisan = await context.Dersler
                .AsNoTracking()
                .Include(d => d.Derslik)
                .Where(d => d.Id != ders.Id && d.Gun == ders.Gun &&
                    d.BaslangicSaati < ders.BitisSaati && d.BitisSaati > ders.BaslangicSaati &&
                    ((ders.DerslikId != null && d.DerslikId == ders.DerslikId) ||
                     (ders.AkademisyenId != null && d.AkademisyenId == ders.AkademisyenId)))
                .OrderBy(d => d.BaslangicSaati)
                .FirstOrDefaultAsync();

            if (cakisan == null)
            {
                return null;
            }

            var saat = $"{cakisan.BaslangicSaati:HH:mm}-{cakisan.BitisSaati:HH:mm}";
            return cakisan.DerslikId != null && cakisan.DerslikId == ders.DerslikId
                ? $"{cakisan.Derslik?.Ad} dersliğinde bu saatte {cakisan.Kod} {cakisan.DersAdi} ({saat}) var."
                : $"Akademisyenin bu saatte {cakisan.Kod} {cakisan.DersAdi} ({saat}) dersi var.";
        }
    }
}
