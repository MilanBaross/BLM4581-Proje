using System.Text.Json;
using KampusPortali.Data;
using KampusPortali.Models;
using KampusPortali.Yardimcilar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Pages.Kampus
{
    public class HaritaModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public HaritaModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Mekan> Mekanlar { get; set; } = new();

        public List<MekanTuru> Turler { get; set; } = new();

        public string MekanlarJson { get; set; } = "[]";

        public string DuraklarJson { get; set; } = "{}";

        public async Task OnGetAsync()
        {
            Mekanlar = await _context.Mekanlar
                .Include(m => m.Derslikler)
                .Where(m => m.Tur != MekanTuru.RingDuragi)
                .OrderBy(m => m.Ad)
                .ToListAsync();

            Turler = Mekanlar
                .Select(m => m.Tur)
                .Distinct()
                .OrderBy(t => t)
                .ToList();

            MekanlarJson = HaritaVerisi.Json(Mekanlar);

            var kampusDuraklari = await _context.RingHattiDuraklari
                .AsNoTracking()
                .Include(d => d.Mekan)
                .Include(d => d.RingHatti)
                .Where(d => RingTohumVerisi.KampusDurakIdleri.Contains(d.MekanId) && d.RingHatti!.AktifMi)
                .ToListAsync();

            DuraklarJson = JsonSerializer.Serialize(new
            {
                adres = Url.Page(Moduller.Ring.Sayfa),
                duraklar = kampusDuraklari
                    .GroupBy(d => d.MekanId)
                    .Select(g => new
                    {
                        id = g.Key,
                        ad = g.First().Mekan!.Ad,
                        enlem = g.First().Mekan!.Enlem,
                        boylam = g.First().Mekan!.Boylam,
                        hatlar = g.Select(d => d.RingHatti!)
                            .OrderBy(h => h.Id)
                            .Select(h => new
                            {
                                kod = RingModel.HatKodu(h),
                                renk = h.Renk,
                                adres = Url.Page(Moduller.Ring.Sayfa, null, new { hat = h.Id }, null, null, "hatDetayi")
                            })
                    })
            });
        }
    }
}
