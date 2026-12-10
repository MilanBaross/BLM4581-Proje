using KampusPortali.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Areas.Yonetim.Pages
{
    public class IndexModel : PageModel
    {
        private readonly UserManager<Kullanici> _userManager;

        public IndexModel(UserManager<Kullanici> userManager)
        {
            _userManager = userManager;
        }

        public List<KullaniciSatiri> Kullanicilar { get; set; } = new();

        [TempData]
        public string? Hata { get; set; }

        public async Task OnGetAsync()
        {
            var benimId = _userManager.GetUserId(User);
            var kullanicilar = await _userManager.Users
                .OrderBy(k => k.KayitTarihi)
                .ToListAsync();

            foreach (var k in kullanicilar)
            {
                var roller = await _userManager.GetRolesAsync(k);
                Kullanicilar.Add(new KullaniciSatiri(
                    k.Id,
                    $"{k.Ad} {k.Soyad}",
                    k.Email,
                    k.OgrenciNo,
                    string.Join(", ", roller),
                    roller.Contains(Roller.Yonetici),
                    k.Id.ToString() == benimId,
                    k.KayitTarihi));
            }
        }

        // Kullanıcı ↔ Yönetici arasında geçiş yapar.
        public async Task<IActionResult> OnPostRolDegistirAsync(int id)
        {
            var kullanici = await _userManager.FindByIdAsync(id.ToString());
            if (kullanici == null)
            {
                return NotFound();
            }

            // Yönetici kendi rolünü düşürürse panele bir daha giremez; buna izin verilmez.
            if (kullanici.Id.ToString() == _userManager.GetUserId(User))
            {
                Hata = "Kendi rolünüzü değiştiremezsiniz.";
                return RedirectToPage();
            }

            var adSoyad = $"{kullanici.Ad} {kullanici.Soyad}";
            IdentityResult sonuc;

            if (await _userManager.IsInRoleAsync(kullanici, Roller.Yonetici))
            {
                sonuc = await _userManager.RemoveFromRoleAsync(kullanici, Roller.Yonetici);
                if (sonuc.Succeeded && !await _userManager.IsInRoleAsync(kullanici, Roller.Kullanici))
                {
                    sonuc = await _userManager.AddToRoleAsync(kullanici, Roller.Kullanici);
                }
                TempData["Bilgi"] = $"{adSoyad} artık Kullanıcı.";
            }
            else
            {
                sonuc = await _userManager.AddToRoleAsync(kullanici, Roller.Yonetici);
                if (sonuc.Succeeded && await _userManager.IsInRoleAsync(kullanici, Roller.Kullanici))
                {
                    sonuc = await _userManager.RemoveFromRoleAsync(kullanici, Roller.Kullanici);
                }
                TempData["Bilgi"] = $"{adSoyad} artık Yönetici.";
            }

            if (!sonuc.Succeeded)
            {
                TempData.Remove("Bilgi");
                Hata = string.Join(" ", sonuc.Errors.Select(e => e.Description));
                return RedirectToPage();
            }

            // Güvenlik damgası yenilenince kişinin açık oturumu yeni rolüyle tekrar giriş ister.
            await _userManager.UpdateSecurityStampAsync(kullanici);

            return RedirectToPage();
        }

        public record KullaniciSatiri(
            int Id,
            string AdSoyad,
            string? Email,
            string? OgrenciNo,
            string Roller,
            bool YoneticiMi,
            bool BenMiyim,
            DateTime KayitTarihi);
    }
}
