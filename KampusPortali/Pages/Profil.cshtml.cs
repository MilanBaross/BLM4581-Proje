using KampusPortali.Models;
using KampusPortali.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Pages
{
    [Authorize]
    public class ProfilModel : PageModel
    {
        private readonly UserManager<Kullanici> _userManager;
        private readonly SignInManager<Kullanici> _signInManager;
        private readonly IConfiguration _ayarlar;

        public ProfilModel(UserManager<Kullanici> userManager, SignInManager<Kullanici> signInManager, IConfiguration ayarlar)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _ayarlar = ayarlar;
        }

        public ProfilViewModel Bilgiler { get; set; } = new();

        public SifreDegistirViewModel Sifre { get; set; } = new();

        public string Email { get; set; } = string.Empty;

        public string AdSoyad { get; set; } = string.Empty;

        public DateTime KayitTarihi { get; set; }

        public bool DemoHesabiMi { get; set; }

        public string? HataliForm { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var kullanici = await _userManager.GetUserAsync(User);
            if (kullanici == null)
            {
                return Challenge();
            }

            HesapBilgileriniDoldur(kullanici);
            Bilgiler = new ProfilViewModel
            {
                Ad = kullanici.Ad,
                Soyad = kullanici.Soyad,
                OgrenciNo = kullanici.OgrenciNo
            };
            return Page();
        }

        public async Task<IActionResult> OnPostBilgilerAsync(ProfilViewModel bilgiler)
        {
            var kullanici = await _userManager.GetUserAsync(User);
            if (kullanici == null)
            {
                return Challenge();
            }

            HesapBilgileriniDoldur(kullanici);
            Bilgiler = bilgiler;
            HataliForm = nameof(Bilgiler);

            if (DemoHesabiMi)
            {
                ModelState.AddModelError(string.Empty, "Demo hesabının bilgileri değiştirilemez.");
                return Page();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var ogrenciNo = string.IsNullOrWhiteSpace(bilgiler.OgrenciNo) ? null : bilgiler.OgrenciNo.Trim();

            if (ogrenciNo != null && await _userManager.Users.AnyAsync(k => k.OgrenciNo == ogrenciNo && k.Id != kullanici.Id))
            {
                ModelState.AddModelError($"{nameof(Bilgiler)}.{nameof(Bilgiler.OgrenciNo)}", "Bu öğrenci numarası zaten kayıtlı.");
                return Page();
            }

            kullanici.Ad = bilgiler.Ad.Trim();
            kullanici.Soyad = bilgiler.Soyad.Trim();
            kullanici.OgrenciNo = ogrenciNo;

            var sonuc = await _userManager.UpdateAsync(kullanici);
            if (!sonuc.Succeeded)
            {
                foreach (var hata in sonuc.Errors)
                {
                    ModelState.AddModelError(string.Empty, hata.Description);
                }
                return Page();
            }

            TempData["Bilgi"] = "Bilgileriniz güncellendi.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSifreAsync(SifreDegistirViewModel sifre)
        {
            var kullanici = await _userManager.GetUserAsync(User);
            if (kullanici == null)
            {
                return Challenge();
            }

            HesapBilgileriniDoldur(kullanici);
            Bilgiler = new ProfilViewModel
            {
                Ad = kullanici.Ad,
                Soyad = kullanici.Soyad,
                OgrenciNo = kullanici.OgrenciNo
            };
            HataliForm = nameof(Sifre);

            if (DemoHesabiMi)
            {
                ModelState.AddModelError(string.Empty, "Demo hesabının şifresi değiştirilemez.");
                return Page();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var sonuc = await _userManager.ChangePasswordAsync(kullanici, sifre.MevcutSifre, sifre.YeniSifre);
            if (!sonuc.Succeeded)
            {
                foreach (var hata in sonuc.Errors)
                {
                    var alan = hata.Code == nameof(IdentityErrorDescriber.PasswordMismatch)
                        ? $"{nameof(Sifre)}.{nameof(Sifre.MevcutSifre)}"
                        : string.Empty;
                    ModelState.AddModelError(alan, hata.Description);
                }
                return Page();
            }

            await _signInManager.RefreshSignInAsync(kullanici);

            TempData["Bilgi"] = "Şifreniz değiştirildi.";
            return RedirectToPage();
        }

        private void HesapBilgileriniDoldur(Kullanici kullanici)
        {
            Email = kullanici.Email ?? string.Empty;
            AdSoyad = $"{kullanici.Ad} {kullanici.Soyad}";
            KayitTarihi = kullanici.KayitTarihi;

            var demoEmail = _ayarlar["DemoOgrenci:Email"];
            DemoHesabiMi = !string.IsNullOrWhiteSpace(demoEmail)
                && string.Equals(demoEmail, kullanici.Email, StringComparison.OrdinalIgnoreCase);
        }
    }
}
