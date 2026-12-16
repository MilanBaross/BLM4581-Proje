using KampusPortali.Models;
using KampusPortali.Pages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KampusPortali.Tests.Sayfalar
{
    public class DuyuruDetayTestleri
    {
        [Fact]
        public async Task Var_olan_duyuru_acilir()
        {
            using var context = TestYardimcisi.YeniVeritabani();
            context.Duyurular.Add(new Duyuru { Id = 3, Baslik = "Final takvimi", Icerik = "Final sınavları 5 Ocak'ta başlıyor." });
            await context.SaveChangesAsync();
            var sayfa = TestYardimcisi.Hazirla(new DuyuruDetayModel(context), TestYardimcisi.Kullanici(5));

            Assert.IsType<PageResult>(await sayfa.OnGetAsync(3));
            Assert.Equal("Final takvimi", sayfa.Duyuru.Baslik);
            Assert.False(sayfa.YoneticiMi);
        }

        [Fact]
        public async Task Olmayan_duyuru_404_doner()
        {
            using var context = TestYardimcisi.YeniVeritabani();
            var sayfa = TestYardimcisi.Hazirla(new DuyuruDetayModel(context), TestYardimcisi.Kullanici(5));

            Assert.IsType<NotFoundResult>(await sayfa.OnGetAsync(42));
        }
    }
}
