using Microsoft.AspNetCore.Identity;
using KampusPortali.Models;

namespace KampusPortali.Data
{
    public static class RolVeYoneticiTohumlama
    {
        public static async Task CalistirAsync(IServiceProvider servisler)
        {
            using var kapsam = servisler.CreateScope();
            var rolYoneticisi = kapsam.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
            var kullaniciYoneticisi = kapsam.ServiceProvider.GetRequiredService<UserManager<Kullanici>>();
            var ayarlar = kapsam.ServiceProvider.GetRequiredService<IConfiguration>();
            var logger = kapsam.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Tohumlama");

            foreach (var rol in Roller.Tumu)
            {
                if (!await rolYoneticisi.RoleExistsAsync(rol))
                {
                    await rolYoneticisi.CreateAsync(new IdentityRole<int>(rol));
                }
            }

            await DemoOgrenciyiEkleAsync(kullaniciYoneticisi, ayarlar, logger);

            var email = ayarlar["YoneticiHesabi:Email"];
            var sifre = ayarlar["YoneticiHesabi:Sifre"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(sifre))
            {
                logger.LogWarning("YoneticiHesabi ayarı bulunamadı, yönetici hesabı oluşturulmadı.");
                return;
            }

            var yonetici = await kullaniciYoneticisi.FindByEmailAsync(email);
            if (yonetici == null)
            {
                yonetici = new Kullanici
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    Ad = "Sistem",
                    Soyad = "Yöneticisi"
                };

                var sonuc = await kullaniciYoneticisi.CreateAsync(yonetici, sifre);
                if (!sonuc.Succeeded)
                {
                    logger.LogError("Yönetici oluşturulamadı: {Hatalar}",
                        string.Join(", ", sonuc.Errors.Select(h => h.Description)));
                    return;
                }
            }

            if (!await kullaniciYoneticisi.IsInRoleAsync(yonetici, Roller.Yonetici))
            {
                await kullaniciYoneticisi.AddToRoleAsync(yonetici, Roller.Yonetici);
            }
        }

        // Demo için hazır öğrenci hesabı (isteğe bağlı). DemoOgrenci ayarı yoksa hiçbir şey yapılmaz.
        // Docker ve bulut kurulumunda ayarlanır; hocamız kayıt olmadan öğrenci tarafını deneyebilir.
        private static async Task DemoOgrenciyiEkleAsync(UserManager<Kullanici> kullaniciYoneticisi, IConfiguration ayarlar, ILogger logger)
        {
            var email = ayarlar["DemoOgrenci:Email"];
            var sifre = ayarlar["DemoOgrenci:Sifre"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(sifre)
                || await kullaniciYoneticisi.FindByEmailAsync(email) != null)
            {
                return;
            }

            var ogrenci = new Kullanici
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                Ad = "Demo",
                Soyad = "Öğrenci",
                OgrenciNo = ayarlar["DemoOgrenci:OgrenciNo"]
            };

            var sonuc = await kullaniciYoneticisi.CreateAsync(ogrenci, sifre);
            if (!sonuc.Succeeded)
            {
                logger.LogError("Demo öğrenci oluşturulamadı: {Hatalar}",
                    string.Join(", ", sonuc.Errors.Select(h => h.Description)));
                return;
            }

            await kullaniciYoneticisi.AddToRoleAsync(ogrenci, Roller.Kullanici);
        }
    }
}
