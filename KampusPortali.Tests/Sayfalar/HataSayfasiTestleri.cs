using KampusPortali.Pages;

namespace KampusPortali.Tests.Sayfalar
{
    public class HataSayfasiTestleri
    {
        [Theory]
        [InlineData(404, "Sayfa Bulunamadı")]
        [InlineData(403, "Erişim Engellendi")]
        [InlineData(429, "Çok Fazla Deneme")]
        [InlineData(500, "Bir Hata Oluştu")]
        public void Hata_koduna_gore_baslik_ve_durum_kodu_verir(int kod, string baslik)
        {
            var sayfa = TestYardimcisi.Hazirla(new HataModel(), TestYardimcisi.GirisYapmamis());

            sayfa.OnGet(kod);

            Assert.Equal(baslik, sayfa.Baslik);
            Assert.Equal(kod, sayfa.HttpContext.Response.StatusCode);
        }

        [Fact]
        public void Istek_numarasi_sadece_sunucu_hatasinda_gosterilir()
        {
            var bulunamadi = TestYardimcisi.Hazirla(new HataModel(), TestYardimcisi.GirisYapmamis());
            var sunucuHatasi = TestYardimcisi.Hazirla(new HataModel(), TestYardimcisi.GirisYapmamis());

            bulunamadi.OnGet(404);
            sunucuHatasi.OnGet(null);

            Assert.Null(bulunamadi.IstekNo);
            Assert.Equal(500, sunucuHatasi.Kod);
            Assert.NotNull(sunucuHatasi.IstekNo);
        }
    }
}
