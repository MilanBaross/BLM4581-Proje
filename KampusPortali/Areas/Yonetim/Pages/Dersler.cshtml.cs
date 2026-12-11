using KampusPortali.Data;
using KampusPortali.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Areas.Yonetim.Pages
{
    public class DerslerModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DerslerModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public DayOfWeek? Gun { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? DerslikId { get; set; }

        public List<Ders> Dersler { get; set; } = new();

        public int ToplamDers { get; set; }

        public List<SelectListItem> GunSecenekleri { get; set; } = new();

        public List<SelectListItem> DerslikSecenekleri { get; set; } = new();

        public bool FiltreVarMi => Gun != null || DerslikId != null;

        public async Task OnGetAsync()
        {
            GunSecenekleri = Enum.GetValues<DayOfWeek>()
                .OrderBy(DersFormModel.GunSirasi)
                .Select(g => new SelectListItem(DersFormModel.GunAdi(g), g.ToString(), g == Gun))
                .ToList();

            DerslikSecenekleri = await _context.Derslikler
                .AsNoTracking()
                .OrderBy(d => d.Ad)
                .Select(d => new SelectListItem(d.Ad, d.Id.ToString()))
                .ToListAsync();

            foreach (var secenek in DerslikSecenekleri)
            {
                secenek.Selected = secenek.Value == DerslikId?.ToString();
            }

            ToplamDers = await _context.Dersler.CountAsync();

            var sorgu = _context.Dersler
                .AsNoTracking()
                .Include(d => d.Derslik).ThenInclude(d => d!.Mekan)
                .Include(d => d.Akademisyen)
                .AsQueryable();

            if (Gun != null)
            {
                sorgu = sorgu.Where(d => d.Gun == Gun);
            }

            if (DerslikId != null)
            {
                sorgu = sorgu.Where(d => d.DerslikId == DerslikId);
            }

            Dersler = (await sorgu.ToListAsync())
                .OrderBy(d => DersFormModel.GunSirasi(d.Gun))
                .ThenBy(d => d.BaslangicSaati)
                .ThenBy(d => d.Kod)
                .ToList();
        }

        public async Task<IActionResult> OnPostSilAsync(int id, DayOfWeek? gun, int? derslikId)
        {
            var ders = await _context.Dersler.FindAsync(id);
            if (ders == null)
            {
                return NotFound();
            }

            _context.Dersler.Remove(ders);
            await _context.SaveChangesAsync();

            TempData["Bilgi"] = $"{ders.Kod} {ders.DersAdi} ({DersFormModel.GunAdi(ders.Gun)} {ders.BaslangicSaati:HH:mm}) silindi.";
            return RedirectToPage(new { gun, derslikId });
        }
    }
}
