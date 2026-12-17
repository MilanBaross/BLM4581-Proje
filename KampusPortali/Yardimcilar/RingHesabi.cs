using KampusPortali.Models;

namespace KampusPortali.Yardimcilar
{
    public static class RingHesabi
    {
        public record DurakDurumu(RingHattiDuragi Durak, List<TimeOnly> Gecisler, TimeOnly? Siradaki, int? KalanDakika);

        public static TimeOnly DakikayaYuvarla(DateTime zaman) => new(zaman.Hour, zaman.Minute);

        public static List<RingSeferi> GununSeferleri(RingHatti hat, DateOnly tarih)
        {
            if (!hat.AktifMi)
            {
                return new List<RingSeferi>();
            }

            var gunTuru = tarih.GunTuru();
            return hat.Seferler
                .Where(s => s.GunTuru == gunTuru)
                .OrderBy(s => s.KalkisSaati)
                .ToList();
        }

        public static DurakDurumu DurakDurumuHesapla(IEnumerable<RingSeferi> seferler, RingHattiDuragi durak, TimeOnly simdi)
        {
            var gecisler = seferler
                .Select(s => s.DuragaVaris(durak))
                .OrderBy(s => s)
                .ToList();

            TimeOnly? siradaki = gecisler.Any(s => s >= simdi) ? gecisler.First(s => s >= simdi) : null;
            int? kalan = siradaki is TimeOnly saat ? (int)(saat - simdi).TotalMinutes : null;

            return new DurakDurumu(durak, gecisler, siradaki, kalan);
        }

        public static string KalanMetni(int kalanDakika)
        {
            if (kalanDakika <= 0)
            {
                return "Şimdi";
            }

            if (kalanDakika < 60)
            {
                return $"{kalanDakika} dk sonra";
            }

            var saat = kalanDakika / 60;
            var dakika = kalanDakika % 60;
            return dakika == 0 ? $"{saat} sa sonra" : $"{saat} sa {dakika} dk sonra";
        }
    }
}
