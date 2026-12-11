using KampusPortali.Data;
using KampusPortali.Models;
using KampusPortali.Yardimcilar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Areas.Yonetim.Pages
{
    public class MasalarModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public MasalarModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<IGrouping<int, KutuphaneMasasi>> Katlar { get; set; } = new();

        public List<KatOzeti> Ozetler { get; set; } = new();

        public HashSet<int> SimdiDoluMasalar { get; set; } = new();

        public Dictionary<int, int> IleriRezervasyonlar { get; set; } = new();

        public async Task OnGetAsync()
        {
            var masalar = await _context.KutuphaneMasalari
                .AsNoTracking()
                .OrderBy(m => m.Kat)
                .ThenBy(m => m.MasaNo)
                .ToListAsync();

            var simdiUtc = DateTime.UtcNow;

            SimdiDoluMasalar = (await _context.MasaRezervasyonlari
                .Where(r => !r.IptalEdildiMi && r.Baslangic <= simdiUtc && r.Bitis > simdiUtc && r.Masa!.AktifMi)
                .Select(r => r.MasaId)
                .Distinct()
                .ToListAsync())
                .ToHashSet();

            IleriRezervasyonlar = await _context.MasaRezervasyonlari
                .Where(r => !r.IptalEdildiMi && r.Bitis > simdiUtc)
                .GroupBy(r => r.MasaId)
                .Select(g => new { MasaId = g.Key, Sayi = g.Count() })
                .ToDictionaryAsync(x => x.MasaId, x => x.Sayi);

            Katlar = masalar.GroupBy(m => m.Kat).ToList();

            Ozetler = Katlar
                .Select(k => new KatOzeti(
                    k.Key,
                    k.Count(m => m.AktifMi),
                    k.Count(m => !m.AktifMi),
                    k.Count(m => m.AktifMi && SimdiDoluMasalar.Contains(m.Id))))
                .ToList();
        }

        public async Task<IActionResult> OnPostDurumAsync(int id)
        {
            var masa = await _context.KutuphaneMasalari.FindAsync(id);
            if (masa == null)
            {
                return NotFound();
            }

            masa.AktifMi = !masa.AktifMi;
            await _context.SaveChangesAsync();

            TempData["Bilgi"] = masa.AktifMi
                ? $"{masa.MasaNo} numaralı masa yeniden kullanıma açıldı."
                : await KapatmaMesajiAsync(_context, masa);

            return RedirectToPage();
        }

        public static async Task<string> KapatmaMesajiAsync(ApplicationDbContext context, KutuphaneMasasi masa)
        {
            var simdiUtc = DateTime.UtcNow;
            var ileriRezervasyon = await context.MasaRezervasyonlari
                .CountAsync(r => r.MasaId == masa.Id && !r.IptalEdildiMi && r.Bitis > simdiUtc);

            var mesaj = $"{masa.MasaNo} numaralı masa kapatıldı, öğrenciler artık bu masayı göremez.";
            return ileriRezervasyon == 0
                ? mesaj
                : $"{mesaj} Dikkat: bu masada {ileriRezervasyon} ileri tarihli rezervasyon var, öğrencilere haber verin.";
        }

        public static string KatAdi(int kat) => KutuphaneKurallari.KatAdi(kat);

        public record KatOzeti(int Kat, int Acik, int Kapali, int SimdiDolu);
    }
}
