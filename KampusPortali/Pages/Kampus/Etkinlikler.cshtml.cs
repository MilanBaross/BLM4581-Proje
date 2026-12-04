using KampusPortali.Data;
using KampusPortali.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Pages.Kampus
{
    public class EtkinliklerModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EtkinliklerModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public bool Gecmis { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Topluluk { get; set; }

        public List<string> Topluluklar { get; set; } = new();

        public List<Etkinlik> Etkinlikler { get; set; } = new();

        public async Task OnGetAsync()
        {
            Topluluklar = await _context.Etkinlikler
                .Select(e => e.ToplulukAdi)
                .Distinct()
                .OrderBy(t => t)
                .ToListAsync();

            if (Topluluk != null && !Topluluklar.Contains(Topluluk))
            {
                Topluluk = null;
            }

            var simdi = DateTime.UtcNow;
            var sorgu = _context.Etkinlikler
                .AsNoTracking()
                .Include(e => e.Mekan)
                .Where(e => Gecmis ? e.Tarih < simdi : e.Tarih >= simdi);

            if (Topluluk != null)
            {
                sorgu = sorgu.Where(e => e.ToplulukAdi == Topluluk);
            }

            Etkinlikler = Gecmis
                ? await sorgu.OrderByDescending(e => e.Tarih).ToListAsync()
                : await sorgu.OrderBy(e => e.Tarih).ToListAsync();
        }
    }
}
