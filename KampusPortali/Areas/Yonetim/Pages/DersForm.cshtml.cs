using System.Globalization;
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
    public class DersFormModel : PageModel
    {
        private static readonly CultureInfo Tr = new("tr-TR");

        private readonly ApplicationDbContext _context;

        public DersFormModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public DersViewModel Girdi { get; set; } = new();

        public int? Id { get; set; }

        public bool DuzenlemeMi => Id.HasValue;

        public List<SelectListItem> GunSecenekleri { get; set; } = new();

        public List<SelectListItem> DerslikSecenekleri { get; set; } = new();

        public List<SelectListItem> AkademisyenSecenekleri { get; set; } = new();

        public List<string> Gruplar { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            Id = id;

            if (id != null)
            {
                var ders = await _context.Dersler.FindAsync(id);
                if (ders == null)
                {
                    return NotFound();
                }

                Girdi = new DersViewModel
                {
                    Kod = ders.Kod,
                    DersAdi = ders.DersAdi,
                    LabMi = ders.LabMi,
                    Grup = ders.Grup,
                    Gun = ders.Gun,
                    BaslangicSaati = ders.BaslangicSaati,
                    BitisSaati = ders.BitisSaati,
                    DerslikId = ders.DerslikId,
                    AkademisyenId = ders.AkademisyenId
                };
            }

            await SecenekleriYukleAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            Id = id;
            Girdi.Kod = Girdi.Kod?.Trim().ToUpper(Tr) ?? string.Empty;
            ModelState.ClearValidationState(nameof(Girdi));
            TryValidateModel(Girdi, nameof(Girdi));

            Ders? ders = null;
            if (id != null)
            {
                ders = await _context.Dersler.FindAsync(id);
                if (ders == null)
                {
                    return NotFound();
                }
            }

            if (Girdi.DerslikId != null && !await _context.Derslikler.AnyAsync(d => d.Id == Girdi.DerslikId))
            {
                ModelState.AddModelError("Girdi.DerslikId", "Seçilen derslik bulunamadı.");
            }

            if (Girdi.AkademisyenId != null && !await _context.Akademisyenler.AnyAsync(a => a.Id == Girdi.AkademisyenId))
            {
                ModelState.AddModelError("Girdi.AkademisyenId", "Seçilen akademisyen bulunamadı.");
            }

            if (!ModelState.IsValid)
            {
                await SecenekleriYukleAsync();
                return Page();
            }

            var yeniDers = new Ders
            {
                Id = ders?.Id ?? 0,
                Kod = Girdi.Kod,
                DersAdi = Girdi.DersAdi.Trim(),
                LabMi = Girdi.LabMi,
                Grup = Girdi.Grup.Trim(),
                Gun = Girdi.Gun!.Value,
                BaslangicSaati = Girdi.BaslangicSaati!.Value,
                BitisSaati = Girdi.BitisSaati!.Value,
                DerslikId = Girdi.DerslikId,
                AkademisyenId = Girdi.AkademisyenId
            };

            var cakisma = await DersCakismasi.BulAsync(_context, yeniDers);
            if (cakisma != null)
            {
                ModelState.AddModelError(string.Empty, cakisma);
                await SecenekleriYukleAsync();
                return Page();
            }

            if (ders == null)
            {
                yeniDers.Id = 0;
                _context.Dersler.Add(yeniDers);
                ders = yeniDers;
            }
            else
            {
                ders.Kod = yeniDers.Kod;
                ders.DersAdi = yeniDers.DersAdi;
                ders.LabMi = yeniDers.LabMi;
                ders.Grup = yeniDers.Grup;
                ders.Gun = yeniDers.Gun;
                ders.BaslangicSaati = yeniDers.BaslangicSaati;
                ders.BitisSaati = yeniDers.BitisSaati;
                ders.DerslikId = yeniDers.DerslikId;
                ders.AkademisyenId = yeniDers.AkademisyenId;
            }

            await _context.SaveChangesAsync();

            TempData["Bilgi"] = $"{ders.Kod} {ders.DersAdi} ({GunAdi(ders.Gun)} {ders.BaslangicSaati:HH:mm}-{ders.BitisSaati:HH:mm}) kaydedildi.";
            return RedirectToPage("/Dersler", new { gun = ders.Gun, derslikId = ders.DerslikId });
        }

        public static string GunAdi(DayOfWeek gun) => Tr.DateTimeFormat.GetDayName(gun);

        public static int GunSirasi(DayOfWeek gun) => ((int)gun + 6) % 7;

        private async Task SecenekleriYukleAsync()
        {
            GunSecenekleri = Enum.GetValues<DayOfWeek>()
                .OrderBy(GunSirasi)
                .Select(g => new SelectListItem(GunAdi(g), g.ToString()))
                .ToList();

            var derslikler = await _context.Derslikler
                .AsNoTracking()
                .Include(d => d.Mekan)
                .ToListAsync();

            var binalar = new Dictionary<string, SelectListGroup>();
            DerslikSecenekleri = derslikler
                .OrderBy(d => d.Mekan == null)
                .ThenBy(d => d.Mekan?.Ad)
                .ThenBy(d => d.Ad)
                .Select(d =>
                {
                    var binaAdi = d.Mekan?.Ad ?? "Bina belirtilmemiş";
                    if (!binalar.TryGetValue(binaAdi, out var grup))
                    {
                        grup = new SelectListGroup { Name = binaAdi };
                        binalar[binaAdi] = grup;
                    }

                    return new SelectListItem(d.Ad, d.Id.ToString()) { Group = grup };
                })
                .ToList();

            AkademisyenSecenekleri = await _context.Akademisyenler
                .AsNoTracking()
                .OrderBy(a => a.Ad).ThenBy(a => a.Soyad)
                .Select(a => new SelectListItem(a.Unvan + " " + a.Ad + " " + a.Soyad, a.Id.ToString()))
                .ToListAsync();

            Gruplar = await _context.Dersler
                .Select(d => d.Grup)
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();
        }
    }
}
