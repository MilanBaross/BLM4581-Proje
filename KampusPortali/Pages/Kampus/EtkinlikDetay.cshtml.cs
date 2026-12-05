using KampusPortali.Data;
using KampusPortali.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Pages.Kampus
{
    public class EtkinlikDetayModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EtkinlikDetayModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Etkinlik Etkinlik { get; set; } = null!;

        public bool GectiMi => Etkinlik.Tarih < DateTime.UtcNow;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var etkinlik = await _context.Etkinlikler
                .AsNoTracking()
                .Include(e => e.Mekan)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (etkinlik == null)
            {
                return NotFound();
            }

            Etkinlik = etkinlik;
            return Page();
        }
    }
}
