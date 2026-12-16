using KampusPortali.Yardimcilar;

namespace KampusPortali.Tests.Yardimcilar
{
    public class KutuphaneKurallariTestleri
    {
        [Theory]
        [InlineData(0, "Zemin Kat")]
        [InlineData(1, "1. Kat")]
        [InlineData(3, "3. Kat")]
        [InlineData(-1, "-1. Kat")]
        public void KatAdi_kat_numarasini_yaziya_cevirir(int kat, string beklenen)
        {
            Assert.Equal(beklenen, KutuphaneKurallari.KatAdi(kat));
        }

        [Theory]
        [InlineData(9, 0, true)]
        [InlineData(9, 30, true)]
        [InlineData(9, 15, false)]
        [InlineData(9, 45, false)]
        public void AdimaUygunMu_sadece_yarim_saatlik_baslangiclari_kabul_eder(int saat, int dakika, bool beklenen)
        {
            Assert.Equal(beklenen, KutuphaneKurallari.AdimaUygunMu(new TimeOnly(saat, dakika)));
        }

        [Fact]
        public void AdimaUygunMu_saniyeli_saati_kabul_etmez()
        {
            Assert.False(KutuphaneKurallari.AdimaUygunMu(new TimeOnly(10, 0, 30)));
        }

        [Theory]
        [InlineData(10, 0, 10, 0)]
        [InlineData(10, 29, 10, 0)]
        [InlineData(10, 30, 10, 30)]
        [InlineData(10, 59, 10, 30)]
        public void AdimaYuvarla_onceki_yarim_saate_yuvarlar(int saat, int dakika, int beklenenSaat, int beklenenDakika)
        {
            var sonuc = KutuphaneKurallari.AdimaYuvarla(new TimeOnly(saat, dakika));

            Assert.Equal(new TimeOnly(beklenenSaat, beklenenDakika), sonuc);
        }

        [Fact]
        public void Kurallar_tutarli()
        {
            Assert.True(KutuphaneKurallari.Acilis < KutuphaneKurallari.Kapanis);
            Assert.True(KutuphaneKurallari.TekSeferdeEnFazlaSure <= KutuphaneKurallari.GunlukEnFazlaSure);
            Assert.True(KutuphaneKurallari.AdimaUygunMu(KutuphaneKurallari.Acilis));
            Assert.True(KutuphaneKurallari.AdimaUygunMu(KutuphaneKurallari.Kapanis));
        }
    }
}
