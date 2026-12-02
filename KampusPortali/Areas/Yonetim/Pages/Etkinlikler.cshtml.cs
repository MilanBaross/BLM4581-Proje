using KampusPortali.Data;
using KampusPortali.Models;
using KampusPortali.Yardimcilar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Areas.Yonetim.Pages
{
    public class EtkinliklerModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EtkinliklerModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Etkinlik> Yaklasanlar { get; set; } = new();

        public List<Etkinlik> Gecmisler { get; set; } = new();

        public async Task OnGetAsync()
        {
            var simdi = DateTime.UtcNow;

            var etkinlikler = await _context.Etkinlikler
                .Include(e => e.Mekan)
                .AsNoTracking()
                .ToListAsync();

            Yaklasanlar = etkinlikler
                .Where(e => e.Tarih >= simdi)
                .OrderBy(e => e.Tarih)
                .ToList();

            Gecmisler = etkinlikler
                .Where(e => e.Tarih < simdi)
                .OrderByDescending(e => e.Tarih)
                .ToList();
        }

        public async Task<IActionResult> OnPostSilAsync(int id)
        {
            var etkinlik = await _context.Etkinlikler.FindAsync(id);
            if (etkinlik == null)
            {
                return NotFound();
            }

            _context.Etkinlikler.Remove(etkinlik);
            await _context.SaveChangesAsync();

            TempData["Bilgi"] = $"\"{etkinlik.Baslik}\" etkinliği silindi.";
            return RedirectToPage();
        }

        public static DateTime YerelSaat(Etkinlik etkinlik) => TurkiyeSaati.YereleCevir(etkinlik.Tarih);
    }
}
