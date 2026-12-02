using System.Text.Json;
using KampusPortali.Data;
using KampusPortali.Models;
using KampusPortali.Yardimcilar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Areas.Yonetim.Pages
{
    public class YemekMenusuModel : PageModel
    {
        private const long EnBuyukDosya = 2 * 1024 * 1024;

        private readonly ApplicationDbContext _context;

        public YemekMenusuModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public IFormFile? Dosya { get; set; }

        [BindProperty]
        public OgunTuru OgunSecimi { get; set; } = OgunTuru.Ogle;

        public string? DosyaBasligi { get; set; }

        public OgunTuru Ogun { get; set; }

        public List<OnizlemeSatiri> Onizleme { get; set; } = new();

        public string OnizlemeVerisi { get; set; } = string.Empty;

        public List<AylikOzet> YukluMenuler { get; set; } = new();

        public async Task OnGetAsync()
        {
            await OzetiYukleAsync();
        }

        public async Task<IActionResult> OnPostOnizleAsync()
        {
            if (Dosya == null || Dosya.Length == 0)
            {
                ModelState.AddModelError(nameof(Dosya), "Bir Excel dosyası seçin.");
            }
            else if (!Path.GetExtension(Dosya.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(nameof(Dosya), "Sadece .xlsx uzantılı Excel dosyası yüklenebilir.");
            }
            else if (Dosya.Length > EnBuyukDosya)
            {
                ModelState.AddModelError(nameof(Dosya), "Dosya en fazla 2 MB olabilir.");
            }

            if (!ModelState.IsValid)
            {
                await OzetiYukleAsync();
                return Page();
            }

            YemekMenusuOkuyucu.OkumaSonucu sonuc;
            try
            {
                await using var akis = Dosya!.OpenReadStream();
                sonuc = YemekMenusuOkuyucu.Oku(akis);
            }
            catch (Exception)
            {
                ModelState.AddModelError(nameof(Dosya), "Dosya okunamadı. SKS'nin yayımladığı menü Excel dosyasını yüklediğinizden emin olun.");
                await OzetiYukleAsync();
                return Page();
            }

            if (sonuc.Satirlar.Count == 0)
            {
                ModelState.AddModelError(nameof(Dosya), "Dosyada tarihli menü satırı bulunamadı. A sütununda tarih olmalı.");
                await OzetiYukleAsync();
                return Page();
            }

            DosyaBasligi = sonuc.Baslik;
            Ogun = OgunSecimi;

            var tarihler = sonuc.Satirlar.Select(s => s.Tarih).ToList();
            var ogun = Ogun;
            var mevcutTarihler = await _context.YemekMenuleri
                .Where(m => m.Ogun == ogun && tarihler.Contains(m.Tarih))
                .Select(m => m.Tarih)
                .ToListAsync();

            Onizleme = sonuc.Satirlar
                .Select(s => new OnizlemeSatiri(s, mevcutTarihler.Contains(s.Tarih)))
                .OrderBy(s => s.Menu.Tarih)
                .ToList();

            OnizlemeVerisi = JsonSerializer.Serialize(sonuc.Satirlar);
            await OzetiYukleAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostKaydetAsync(string veri, OgunTuru ogun, List<int> secilenSatirlar)
        {
            List<YemekMenusuOkuyucu.OkunanMenu>? satirlar;
            try
            {
                satirlar = JsonSerializer.Deserialize<List<YemekMenusuOkuyucu.OkunanMenu>>(veri);
            }
            catch (JsonException)
            {
                satirlar = null;
            }

            if (satirlar == null)
            {
                TempData["Bilgi"] = "Önizleme verisi okunamadı, dosyayı yeniden yükleyin.";
                return RedirectToPage();
            }

            var kaydedilecekler = satirlar
                .Where(s => secilenSatirlar.Contains(s.Satir) && GecerliMi(s))
                .GroupBy(s => s.Tarih)
                .Select(g => g.First())
                .ToList();

            if (kaydedilecekler.Count == 0)
            {
                TempData["Bilgi"] = "Kaydedilecek satır seçilmedi.";
                return RedirectToPage();
            }

            var tarihler = kaydedilecekler.Select(s => s.Tarih).ToList();
            var mevcutlar = await _context.YemekMenuleri
                .Where(m => m.Ogun == ogun && tarihler.Contains(m.Tarih))
                .ToDictionaryAsync(m => m.Tarih);

            var eklenen = 0;
            foreach (var satir in kaydedilecekler)
            {
                if (!mevcutlar.TryGetValue(satir.Tarih, out var menu))
                {
                    menu = new YemekMenusu { Tarih = satir.Tarih, Ogun = ogun };
                    _context.YemekMenuleri.Add(menu);
                    eklenen++;
                }

                menu.Corba = satir.Corba;
                menu.CorbaKalori = satir.CorbaKalori;
                menu.AnaYemek = satir.AnaYemek;
                menu.AnaYemekKalori = satir.AnaYemekKalori;
                menu.YanYemek = satir.YanYemek;
                menu.YanYemekKalori = satir.YanYemekKalori;
                menu.Tatli = satir.Tatli;
                menu.TatliKalori = satir.TatliKalori;
                menu.Kalori = satir.Kalori;
            }

            await _context.SaveChangesAsync();

            TempData["Bilgi"] = $"{ogun.GorunenAd()} menüsü kaydedildi: {eklenen} gün eklendi, {kaydedilecekler.Count - eklenen} gün güncellendi.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSilAsync(int yil, int ay, OgunTuru ogun)
        {
            var ilkGun = new DateOnly(yil, ay, 1);
            var sonGun = ilkGun.AddMonths(1);

            var menuler = await _context.YemekMenuleri
                .Where(m => m.Ogun == ogun && m.Tarih >= ilkGun && m.Tarih < sonGun)
                .ToListAsync();

            _context.YemekMenuleri.RemoveRange(menuler);
            await _context.SaveChangesAsync();

            TempData["Bilgi"] = $"{ilkGun.ToString("MMMM yyyy", new System.Globalization.CultureInfo("tr-TR"))} {ogun.GorunenAd().ToLower()} menüsü silindi ({menuler.Count} gün).";
            return RedirectToPage();
        }

        private static bool GecerliMi(YemekMenusuOkuyucu.OkunanMenu satir) =>
            !satir.HataliMi &&
            !string.IsNullOrWhiteSpace(satir.Corba) &&
            !string.IsNullOrWhiteSpace(satir.AnaYemek) &&
            new[] { satir.Corba, satir.AnaYemek, satir.YanYemek ?? "", satir.Tatli ?? "" }
                .All(ad => ad.Length <= YemekMenusuOkuyucu.EnUzunAd) &&
            satir.Kalori is null or (>= 0 and <= 3000);

        private async Task OzetiYukleAsync()
        {
            var menuler = await _context.YemekMenuleri
                .Select(m => new { m.Tarih, m.Ogun })
                .ToListAsync();

            YukluMenuler = menuler
                .GroupBy(m => new { m.Tarih.Year, m.Tarih.Month, m.Ogun })
                .Select(g => new AylikOzet(g.Key.Year, g.Key.Month, g.Key.Ogun, g.Count(), g.Min(m => m.Tarih), g.Max(m => m.Tarih)))
                .OrderByDescending(o => o.Yil).ThenByDescending(o => o.Ay).ThenBy(o => o.Ogun)
                .ToList();
        }

        public record OnizlemeSatiri(YemekMenusuOkuyucu.OkunanMenu Menu, bool MevcutMu)
        {
            public bool VarsayilanSecili => !Menu.HataliMi && Menu.Uyarilar.Count == 0;
        }

        public record AylikOzet(int Yil, int Ay, OgunTuru Ogun, int GunSayisi, DateOnly IlkGun, DateOnly SonGun);
    }
}
