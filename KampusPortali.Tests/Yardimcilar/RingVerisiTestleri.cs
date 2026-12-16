using KampusPortali.Data;
using KampusPortali.Models;

namespace KampusPortali.Tests.Yardimcilar
{
    public class RingVerisiTestleri
    {
        [Fact]
        public void Tum_duraklar_ring_duragi_turunde()
        {
            Assert.All(RingTohumVerisi.Duraklar, d => Assert.Equal(MekanTuru.RingDuragi, d.Tur));
        }

        [Fact]
        public void Durak_idleri_kampus_binalariyla_cakismaz()
        {
            var binaIdleri = MekanTohumVerisi.Mekanlar.Select(m => m.Id).ToHashSet();

            Assert.DoesNotContain(RingTohumVerisi.Duraklar, d => binaIdleri.Contains(d.Id));
        }

        [Fact]
        public void Her_hattin_duraklari_sirali_ve_ilk_durak_sifirinci_dakikada()
        {
            foreach (var hat in RingTohumVerisi.Hatlar)
            {
                var duraklar = RingTohumVerisi.HatDuraklari
                    .Where(d => d.RingHattiId == hat.Id)
                    .OrderBy(d => d.Sira)
                    .ToList();

                Assert.NotEmpty(duraklar);
                Assert.Equal(0, duraklar[0].DakikaFarki);
                Assert.Equal(Enumerable.Range(1, duraklar.Count), duraklar.Select(d => d.Sira));

                // Bir sonraki durağa her zaman daha geç varılır.
                Assert.True(duraklar.Zip(duraklar.Skip(1)).All(ikili => ikili.First.DakikaFarki < ikili.Second.DakikaFarki));
            }
        }

        [Fact]
        public void Sefer_idleri_ve_saatleri_tekrar_etmez()
        {
            var seferler = RingTohumVerisi.Seferler;

            Assert.Equal(seferler.Length, seferler.Select(s => s.Id).Distinct().Count());
            Assert.Equal(seferler.Length, seferler.Select(s => (s.RingHattiId, s.GunTuru, s.KalkisSaati)).Distinct().Count());
        }

        [Fact]
        public void Ring_2_hafta_sonu_calismaz()
        {
            Assert.DoesNotContain(RingTohumVerisi.Seferler, s => s.RingHattiId == 2 && s.GunTuru == RingGunTuru.HaftaSonu);
        }

        [Fact]
        public void DuragaVaris_kalkisa_dakika_farkini_ekler()
        {
            var sefer = new RingSeferi { KalkisSaati = new TimeOnly(8, 50) };
            var durak = new RingHattiDuragi { DakikaFarki = 14 };

            Assert.Equal(new TimeOnly(9, 4), sefer.DuragaVaris(durak));
        }

        [Theory]
        [InlineData(2026, 12, 18, RingGunTuru.HaftaIci)]
        [InlineData(2026, 12, 19, RingGunTuru.HaftaSonu)]
        [InlineData(2026, 12, 20, RingGunTuru.HaftaSonu)]
        [InlineData(2026, 12, 21, RingGunTuru.HaftaIci)]
        public void GunTuru_cumartesi_ve_pazari_hafta_sonu_sayar(int yil, int ay, int gun, RingGunTuru beklenen)
        {
            Assert.Equal(beklenen, new DateOnly(yil, ay, gun).GunTuru());
        }
    }
}
