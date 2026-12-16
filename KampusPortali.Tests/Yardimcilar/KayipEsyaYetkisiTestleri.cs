using KampusPortali.Models;
using KampusPortali.Yardimcilar;

namespace KampusPortali.Tests.Yardimcilar
{
    public class KayipEsyaYetkisiTestleri
    {
        private static readonly KayipEsya Ilan = new() { Id = 1, Baslik = "Mavi şemsiye", BildirenKullaniciId = 5 };

        [Fact]
        public void Ilani_ekleyen_kisi_degistirebilir()
        {
            Assert.True(KayipEsyaYetkisi.DegistirebilirMi(Ilan, TestYardimcisi.Kullanici(5)));
        }

        [Fact]
        public void Baska_ogrenci_degistiremez()
        {
            Assert.False(KayipEsyaYetkisi.DegistirebilirMi(Ilan, TestYardimcisi.Kullanici(7)));
        }

        [Fact]
        public void Yonetici_herkesin_ilanini_degistirebilir()
        {
            Assert.True(KayipEsyaYetkisi.DegistirebilirMi(Ilan, TestYardimcisi.Kullanici(7, yoneticiMi: true)));
        }

        [Fact]
        public void Giris_yapmamis_kullanici_degistiremez()
        {
            Assert.False(KayipEsyaYetkisi.DegistirebilirMi(Ilan, TestYardimcisi.GirisYapmamis()));
        }
    }
}
