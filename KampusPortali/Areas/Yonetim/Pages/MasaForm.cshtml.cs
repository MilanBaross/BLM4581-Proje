using System.Globalization;
using KampusPortali.Data;
using KampusPortali.Models;
using KampusPortali.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Areas.Yonetim.Pages
{
    public class MasaFormModel : PageModel
    {
        private static readonly CultureInfo Tr = new("tr-TR");

        private readonly ApplicationDbContext _context;

        public MasaFormModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public MasaViewModel Girdi { get; set; } = new();

        public int? Id { get; set; }

        public bool DuzenlemeMi => Id.HasValue;

        public int IleriRezervasyon { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            Id = id;

            if (id != null)
            {
                var masa = await _context.KutuphaneMasalari.FindAsync(id);
                if (masa == null)
                {
                    return NotFound();
                }

                Girdi = new MasaViewModel
                {
                    MasaNo = masa.MasaNo,
                    Kat = masa.Kat,
                    Kapasite = masa.Kapasite,
                    PrizVarMi = masa.PrizVarMi,
                    AktifMi = masa.AktifMi
                };

                await IleriRezervasyonuSayAsync(masa.Id);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            Id = id;

            KutuphaneMasasi? masa = null;
            if (id != null)
            {
                masa = await _context.KutuphaneMasalari.FindAsync(id);
                if (masa == null)
                {
                    return NotFound();
                }
            }

            var masaNo = (Girdi.MasaNo ?? string.Empty).Trim().ToUpper(Tr);
            Girdi.MasaNo = masaNo;

            if (masaNo.Length > 0 &&
                await _context.KutuphaneMasalari.AnyAsync(m => m.MasaNo.ToUpper() == masaNo && m.Id != (id ?? 0)))
            {
                ModelState.AddModelError("Girdi.MasaNo", $"{masaNo} numaralı bir masa zaten var.");
            }

            if (!ModelState.IsValid)
            {
                if (id != null)
                {
                    await IleriRezervasyonuSayAsync(id.Value);
                }

                return Page();
            }

            var kapatildiMi = masa != null && masa.AktifMi && !Girdi.AktifMi;

            if (masa == null)
            {
                masa = new KutuphaneMasasi();
                _context.KutuphaneMasalari.Add(masa);
            }

            masa.MasaNo = masaNo;
            masa.Kat = Girdi.Kat!.Value;
            masa.Kapasite = Girdi.Kapasite!.Value;
            masa.PrizVarMi = Girdi.PrizVarMi;
            masa.AktifMi = Girdi.AktifMi;

            await _context.SaveChangesAsync();

            TempData["Bilgi"] = kapatildiMi
                ? await MasalarModel.KapatmaMesajiAsync(_context, masa)
                : $"{masa.MasaNo} numaralı masa kaydedildi.";

            return RedirectToPage("/Masalar");
        }

        private async Task IleriRezervasyonuSayAsync(int masaId)
        {
            var simdiUtc = DateTime.UtcNow;
            IleriRezervasyon = await _context.MasaRezervasyonlari
                .CountAsync(r => r.MasaId == masaId && !r.IptalEdildiMi && r.Bitis > simdiUtc);
        }
    }
}
