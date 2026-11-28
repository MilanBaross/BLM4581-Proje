using System.Globalization;
using KampusPortali.Data;
using KampusPortali.Models;
using KampusPortali.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Pages.Yonetim
{
    public class KantinUrunuFormModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public KantinUrunuFormModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public KantinUrunuViewModel Girdi { get; set; } = new();

        public int? Id { get; set; }

        public bool DuzenlemeMi => Id.HasValue;

        public List<SelectListItem> KantinSecenekleri { get; set; } = new();

        public List<SelectListItem> KategoriSecenekleri { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id, int? mekan)
        {
            Id = id;

            if (id != null)
            {
                var urun = await _context.KantinUrunleri.FindAsync(id);
                if (urun == null)
                {
                    return NotFound();
                }

                Girdi = new KantinUrunuViewModel
                {
                    MekanId = urun.MekanId,
                    Ad = urun.Ad,
                    Kategori = urun.Kategori,
                    Fiyat = urun.Fiyat.ToString("0.##", new CultureInfo("tr-TR")),
                    MevcutMu = urun.MevcutMu
                };
            }
            else
            {
                Girdi.MekanId = mekan;
            }

            await SecenekleriYukleAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            Id = id;

            KantinUrunu? urun = null;
            if (id != null)
            {
                urun = await _context.KantinUrunleri.FindAsync(id);
                if (urun == null)
                {
                    return NotFound();
                }
            }

            if (Girdi.MekanId != null &&
                !await _context.Mekanlar.AnyAsync(m => m.Id == Girdi.MekanId && m.Tur == MekanTuru.Kantin))
            {
                ModelState.AddModelError("Girdi.MekanId", "Seçilen kantin bulunamadı.");
            }

            if (!ModelState.IsValid)
            {
                await SecenekleriYukleAsync();
                return Page();
            }

            if (urun == null)
            {
                urun = new KantinUrunu();
                _context.KantinUrunleri.Add(urun);
            }

            urun.MekanId = Girdi.MekanId!.Value;
            urun.Ad = Girdi.Ad.Trim();
            urun.Kategori = Girdi.Kategori!.Value;
            urun.Fiyat = Girdi.FiyatDegeri!.Value;
            urun.MevcutMu = Girdi.MevcutMu;

            await _context.SaveChangesAsync();

            TempData["Bilgi"] = $"{urun.Ad} kaydedildi.";
            return RedirectToPage("/Yonetim/Kantin", new { mekan = urun.MekanId });
        }

        private async Task SecenekleriYukleAsync()
        {
            KantinSecenekleri = await _context.Mekanlar
                .Where(m => m.Tur == MekanTuru.Kantin)
                .OrderBy(m => m.Ad)
                .Select(m => new SelectListItem(m.Ad, m.Id.ToString()))
                .ToListAsync();

            KategoriSecenekleri = Enum.GetValues<UrunKategorisi>()
                .Select(k => new SelectListItem(k.GorunenAd(), k.ToString()))
                .ToList();
        }
    }
}
