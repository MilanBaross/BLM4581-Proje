using KampusPortali.Data;
using KampusPortali.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Areas.Yonetim.Pages
{
    public class KantinModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public KantinModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true, Name = "mekan")]
        public int? SeciliMekanId { get; set; }

        public List<Mekan> Kantinler { get; set; } = new();

        public Mekan? SeciliKantin { get; set; }

        public List<IGrouping<UrunKategorisi, KantinUrunu>> Kategoriler { get; set; } = new();

        public async Task OnGetAsync()
        {
            Kantinler = await _context.Mekanlar
                .AsNoTracking()
                .Where(m => m.Tur == MekanTuru.Kantin)
                .OrderBy(m => m.Ad)
                .ToListAsync();

            SeciliKantin = Kantinler.FirstOrDefault(k => k.Id == SeciliMekanId) ?? Kantinler.FirstOrDefault();
            if (SeciliKantin == null)
            {
                return;
            }

            var urunler = await _context.KantinUrunleri
                .AsNoTracking()
                .Where(u => u.MekanId == SeciliKantin.Id)
                .ToListAsync();

            Kategoriler = urunler
                .OrderBy(u => u.Kategori)
                .ThenBy(u => u.Ad)
                .GroupBy(u => u.Kategori)
                .ToList();
        }

        public async Task<IActionResult> OnPostDurumAsync(int id)
        {
            var urun = await _context.KantinUrunleri.FindAsync(id);
            if (urun == null)
            {
                return NotFound();
            }

            urun.MevcutMu = !urun.MevcutMu;
            await _context.SaveChangesAsync();

            TempData["Bilgi"] = urun.MevcutMu ? $"{urun.Ad} yeniden satışta." : $"{urun.Ad} tükendi olarak işaretlendi.";
            return RedirectToPage(new { mekan = urun.MekanId });
        }

        public async Task<IActionResult> OnPostSilAsync(int id)
        {
            var urun = await _context.KantinUrunleri.FindAsync(id);
            if (urun == null)
            {
                return NotFound();
            }

            _context.KantinUrunleri.Remove(urun);
            await _context.SaveChangesAsync();

            TempData["Bilgi"] = $"{urun.Ad} silindi.";
            return RedirectToPage(new { mekan = urun.MekanId });
        }
    }
}
