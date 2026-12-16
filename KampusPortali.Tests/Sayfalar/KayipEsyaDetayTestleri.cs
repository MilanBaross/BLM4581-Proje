using KampusPortali.Models;
using KampusPortali.Pages.Kampus;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KampusPortali.Tests.Sayfalar
{
    public class KayipEsyaDetayTestleri
    {
        private const int SahibiId = 5;
        private const int BaskaOgrenciId = 7;

        private static async Task<Data.ApplicationDbContext> IlanliVeritabani()
        {
            var context = TestYardimcisi.YeniVeritabani();
            context.Users.Add(new Kullanici { Id = SahibiId, UserName = "ayse@ankara.edu.tr", Ad = "Ayşe", Soyad = "Yılmaz" });
            context.KayipEsyalar.Add(new KayipEsya
            {
                Id = 1,
                Baslik = "Mavi şemsiye",
                Aciklama = "Kütüphane girişinde bulundu.",
                BulunanYer = "Merkez Kütüphane",
                BildirenKullaniciId = SahibiId
            });
            await context.SaveChangesAsync();
            return context;
        }

        [Fact]
        public async Task Olmayan_ilan_404_doner()
        {
            using var context = await IlanliVeritabani();
            var sayfa = TestYardimcisi.Hazirla(new KayipEsyaDetayModel(context), TestYardimcisi.Kullanici(SahibiId));

            Assert.IsType<NotFoundResult>(await sayfa.OnGetAsync(99));
        }

        [Theory]
        [InlineData(SahibiId, false, true)]
        [InlineData(BaskaOgrenciId, false, false)]
        [InlineData(BaskaOgrenciId, true, true)]
        public async Task Duzenle_dugmesi_sadece_sahibine_ve_yoneticiye_gorunur(int kullaniciId, bool yoneticiMi, bool beklenen)
        {
            using var context = await IlanliVeritabani();
            var sayfa = TestYardimcisi.Hazirla(new KayipEsyaDetayModel(context), TestYardimcisi.Kullanici(kullaniciId, yoneticiMi));

            Assert.IsType<PageResult>(await sayfa.OnGetAsync(1));
            Assert.Equal(beklenen, sayfa.DuzenleyebilirMi);
        }

        [Fact]
        public async Task Baska_ogrenci_ilani_silemez()
        {
            using var context = await IlanliVeritabani();
            var sayfa = TestYardimcisi.Hazirla(new KayipEsyaDetayModel(context), TestYardimcisi.Kullanici(BaskaOgrenciId));

            Assert.IsType<ForbidResult>(await sayfa.OnPostSilAsync(1));
            Assert.Equal(1, context.KayipEsyalar.Count());
        }

        [Fact]
        public async Task Sahibi_ilani_silebilir()
        {
            using var context = await IlanliVeritabani();
            var sayfa = TestYardimcisi.Hazirla(new KayipEsyaDetayModel(context), TestYardimcisi.Kullanici(SahibiId));

            var sonuc = Assert.IsType<RedirectToPageResult>(await sayfa.OnPostSilAsync(1));
            Assert.Equal("/Kampus/KayipEsya", sonuc.PageName);
            Assert.Empty(context.KayipEsyalar);
        }

        [Fact]
        public async Task Yonetici_baskasinin_ilanini_silebilir()
        {
            using var context = await IlanliVeritabani();
            var sayfa = TestYardimcisi.Hazirla(new KayipEsyaDetayModel(context), TestYardimcisi.Kullanici(BaskaOgrenciId, yoneticiMi: true));

            Assert.IsType<RedirectToPageResult>(await sayfa.OnPostSilAsync(1));
            Assert.Empty(context.KayipEsyalar);
        }
    }
}
