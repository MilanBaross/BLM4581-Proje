using KampusPortali.Data;
using KampusPortali.Models;
using KampusPortali.ViewModels;
using KampusPortali.Yardimcilar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Areas.Yonetim.Pages
{
    // Ekleme ve düzenleme için ortak form: ?id= varsa düzenleme, yoksa ekleme.
    public class EtkinlikFormModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EtkinlikFormModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public EtkinlikViewModel Girdi { get; set; } = new();

        public int? Id { get; set; }

        public bool DuzenlemeMi => Id.HasValue;

        public List<SelectListItem> MekanSecenekleri { get; set; } = new();

        public List<string> Topluluklar { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            Id = id;

            if (id != null)
            {
                var etkinlik = await _context.Etkinlikler.FindAsync(id);
                if (etkinlik == null)
                {
                    return NotFound();
                }

                var yerel = TurkiyeSaati.YereleCevir(etkinlik.Tarih);
                Girdi = new EtkinlikViewModel
                {
                    Baslik = etkinlik.Baslik,
                    Aciklama = etkinlik.Aciklama,
                    ToplulukAdi = etkinlik.ToplulukAdi,
                    Tarih = DateOnly.FromDateTime(yerel),
                    Saat = TimeOnly.FromDateTime(yerel),
                    Konum = etkinlik.Konum,
                    MekanId = etkinlik.MekanId
                };
            }
            else
            {
                Girdi.Tarih = DateOnly.FromDateTime(TurkiyeSaati.Simdi()).AddDays(7);
                Girdi.Saat = new TimeOnly(14, 0);
            }

            await SecenekleriYukleAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            Id = id;

            Etkinlik? etkinlik = null;
            if (id != null)
            {
                etkinlik = await _context.Etkinlikler.FindAsync(id);
                if (etkinlik == null)
                {
                    return NotFound();
                }
            }

            Mekan? mekan = null;
            if (Girdi.MekanId != null)
            {
                mekan = await _context.Mekanlar.FindAsync(Girdi.MekanId);
                if (mekan == null)
                {
                    ModelState.AddModelError("Girdi.MekanId", "Seçilen bina bulunamadı.");
                }
            }

            if (!ModelState.IsValid)
            {
                await SecenekleriYukleAsync();
                return Page();
            }

            if (etkinlik == null)
            {
                etkinlik = new Etkinlik();
                _context.Etkinlikler.Add(etkinlik);
            }

            etkinlik.Baslik = Girdi.Baslik.Trim();
            etkinlik.Aciklama = Girdi.Aciklama.Trim();
            etkinlik.ToplulukAdi = Girdi.ToplulukAdi.Trim();
            etkinlik.Tarih = TurkiyeSaati.UtcyeCevir(Girdi.Tarih!.Value, Girdi.Saat!.Value);
            etkinlik.Konum = string.IsNullOrWhiteSpace(Girdi.Konum) ? mekan!.Ad : Girdi.Konum.Trim();
            etkinlik.MekanId = mekan?.Id;

            await _context.SaveChangesAsync();

            TempData["Bilgi"] = $"\"{etkinlik.Baslik}\" etkinliği kaydedildi.";
            return RedirectToPage("/Etkinlikler");
        }

        private async Task SecenekleriYukleAsync()
        {
            var mekanlar = await _context.Mekanlar
                .AsNoTracking()
                .OrderBy(m => m.Ad)
                .ToListAsync();

            var gruplar = mekanlar
                .Select(m => m.Tur)
                .Distinct()
                .OrderBy(t => t)
                .ToDictionary(t => t, t => new SelectListGroup { Name = t.GorunenAd() });

            MekanSecenekleri = mekanlar
                .OrderBy(m => m.Tur)
                .ThenBy(m => m.Ad)
                .Select(m => new SelectListItem(m.Ad, m.Id.ToString()) { Group = gruplar[m.Tur] })
                .ToList();

            Topluluklar = await _context.Etkinlikler
                .Select(e => e.ToplulukAdi)
                .Distinct()
                .OrderBy(t => t)
                .ToListAsync();
        }
    }
}
