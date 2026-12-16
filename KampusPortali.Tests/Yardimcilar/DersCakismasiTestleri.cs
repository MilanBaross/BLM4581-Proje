using KampusPortali.Models;
using KampusPortali.Yardimcilar;

namespace KampusPortali.Tests.Yardimcilar
{
    public class DersCakismasiTestleri
    {
        private static async Task<Data.ApplicationDbContext> HazirVeritabani()
        {
            var context = TestYardimcisi.YeniVeritabani();
            context.Derslikler.Add(new Derslik { Id = 1, Ad = "Derslik 1" });
            context.Derslikler.Add(new Derslik { Id = 2, Ad = "Derslik 2" });
            context.Dersler.Add(new Ders
            {
                Id = 10,
                Kod = "BLM4581",
                DersAdi = "Ağ Tabanlı Teknolojiler",
                Gun = DayOfWeek.Monday,
                BaslangicSaati = new TimeOnly(10, 0),
                BitisSaati = new TimeOnly(12, 0),
                DerslikId = 1,
                AkademisyenId = 3
            });
            await context.SaveChangesAsync();
            return context;
        }

        private static Ders YeniDers(DayOfWeek gun, int baslangic, int bitis, int? derslikId, int? akademisyenId = null) => new()
        {
            Kod = "BLM1001",
            DersAdi = "Deneme Dersi",
            Gun = gun,
            BaslangicSaati = new TimeOnly(baslangic, 0),
            BitisSaati = new TimeOnly(bitis, 0),
            DerslikId = derslikId,
            AkademisyenId = akademisyenId
        };

        [Fact]
        public async Task Ayni_derslikte_ust_uste_binen_saat_cakisir()
        {
            using var context = await HazirVeritabani();

            var hata = await DersCakismasi.BulAsync(context, YeniDers(DayOfWeek.Monday, 11, 13, derslikId: 1));

            Assert.NotNull(hata);
            Assert.Contains("BLM4581", hata);
        }

        [Fact]
        public async Task Ders_bitince_baslayan_ders_cakismaz()
        {
            using var context = await HazirVeritabani();

            var hata = await DersCakismasi.BulAsync(context, YeniDers(DayOfWeek.Monday, 12, 14, derslikId: 1));

            Assert.Null(hata);
        }

        [Fact]
        public async Task Baska_gun_ya_da_baska_derslik_cakismaz()
        {
            using var context = await HazirVeritabani();

            Assert.Null(await DersCakismasi.BulAsync(context, YeniDers(DayOfWeek.Tuesday, 10, 12, derslikId: 1)));
            Assert.Null(await DersCakismasi.BulAsync(context, YeniDers(DayOfWeek.Monday, 10, 12, derslikId: 2)));
        }

        [Fact]
        public async Task Ayni_akademisyenin_ayni_saatte_iki_dersi_olamaz()
        {
            using var context = await HazirVeritabani();

            var hata = await DersCakismasi.BulAsync(context, YeniDers(DayOfWeek.Monday, 10, 11, derslikId: 2, akademisyenId: 3));

            Assert.NotNull(hata);
            Assert.StartsWith("Akademisyenin", hata);
        }

        [Fact]
        public async Task Ders_duzenlenirken_kendisiyle_cakismaz()
        {
            using var context = await HazirVeritabani();
            var ders = YeniDers(DayOfWeek.Monday, 10, 12, derslikId: 1);
            ders.Id = 10;

            Assert.Null(await DersCakismasi.BulAsync(context, ders));
        }
    }
}
