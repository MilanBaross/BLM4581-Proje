using System.Text.Json;
using KampusPortali.Data;
using KampusPortali.Models;
using KampusPortali.Yardimcilar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Pages.Kampus
{
    public class RingModel : PageModel
    {
        private const int KampusListesiBoyutu = 8;

        private readonly ApplicationDbContext _context;

        public RingModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true, Name = "hat")]
        public int? SeciliHatId { get; set; }

        public DateOnly Bugun { get; set; }

        public TimeOnly Simdi { get; set; }

        public RingGunTuru GunTuru { get; set; }

        public List<HatGrubu> Gruplar { get; set; } = new();

        public List<KampusSeferi> KampusSeferleri { get; set; } = new();

        public RingHatti? SeciliHat { get; set; }

        public HatOzeti? SeciliOzet { get; set; }

        public List<RingHesabi.DurakDurumu> Duraklar { get; set; } = new();

        public bool BugunSeferVarMi { get; set; }

        public string MekanlarJson { get; set; } = "[]";

        public string RingJson { get; set; } = "{}";

        public async Task OnGetAsync()
        {
            var simdi = TurkiyeSaati.Simdi();
            Bugun = DateOnly.FromDateTime(simdi);
            Simdi = RingHesabi.DakikayaYuvarla(simdi);
            GunTuru = Bugun.GunTuru();

            var hatlar = await _context.RingHatlari
                .AsNoTracking()
                .Include(h => h.Duraklar).ThenInclude(d => d.Mekan)
                .Include(h => h.Seferler)
                .OrderBy(h => h.Id)
                .ToListAsync();

            var ozetler = hatlar
                .Select(h =>
                {
                    var seferler = RingHesabi.GununSeferleri(h, Bugun);
                    return new HatOzeti(
                        h,
                        HatKodu(h),
                        HatYonu(h),
                        seferler.Count,
                        seferler.Count > 0 ? seferler[0].KalkisSaati : null,
                        seferler.Count > 0 ? seferler[^1].KalkisSaati : null);
                })
                .ToList();

            Gruplar = ozetler
                .GroupBy(o => o.Kod.Split('-')[0])
                .Select(g => new HatGrubu(g.Key, g.First().Hat.Renk, g.ToList()))
                .ToList();

            KampusSeferleri = KampusSeferleriniBul(ozetler);

            SeciliHat = hatlar.FirstOrDefault(h => h.Id == SeciliHatId)
                ?? KampusSeferleri.Select(k => k.Ozet.Hat).FirstOrDefault()
                ?? hatlar.FirstOrDefault(h => h.AktifMi)
                ?? hatlar.FirstOrDefault();

            var haritaMekanlari = await _context.Mekanlar
                .AsNoTracking()
                .Include(m => m.Derslikler)
                .Where(m => m.Tur != MekanTuru.RingDuragi)
                .ToListAsync();

            if (SeciliHat == null)
            {
                MekanlarJson = HaritaVerisi.Json(haritaMekanlari);
                return;
            }

            SeciliOzet = ozetler.First(o => o.Hat.Id == SeciliHat.Id);
            var gununSeferleri = RingHesabi.GununSeferleri(SeciliHat, Bugun);
            BugunSeferVarMi = gununSeferleri.Count > 0;

            var hatDuraklari = SiraliDuraklar(SeciliHat);

            Duraklar = hatDuraklari
                .Select(d => RingHesabi.DurakDurumuHesapla(gununSeferleri, d, Simdi))
                .ToList();

            haritaMekanlari.AddRange(hatDuraklari.Select(d => d.Mekan!).DistinctBy(m => m.Id));
            MekanlarJson = HaritaVerisi.Json(haritaMekanlari);

            RingJson = JsonSerializer.Serialize(new
            {
                kod = HatKodu(SeciliHat),
                renk = SeciliHat.Renk,
                duraklar = Duraklar.Select(d => new
                {
                    id = d.Durak.MekanId,
                    sira = d.Durak.Sira,
                    enlem = d.Durak.Mekan!.Enlem,
                    boylam = d.Durak.Mekan.Boylam,
                    kampus = KampusDuragiMi(d.Durak),
                    gecisler = d.Gecisler.Select(g => g.ToString("HH:mm"))
                })
            });
        }

        public static bool KampusDuragiMi(RingHattiDuragi durak) => RingTohumVerisi.KampusDurakIdleri.Contains(durak.MekanId);

        public static string HatKodu(RingHatti hat) => hat.Ad.Split(' ', 2)[0];

        public static string HatYonu(RingHatti hat) => hat.Ad.Contains(' ') ? hat.Ad.Split(' ', 2)[1] : hat.Ad;

        private List<KampusSeferi> KampusSeferleriniBul(List<HatOzeti> ozetler)
        {
            var sonuc = new List<KampusSeferi>();
            foreach (var ozet in ozetler.Where(o => o.BugunSeferSayisi > 0))
            {
                var kampusDuragi = SiraliDuraklar(ozet.Hat).FirstOrDefault(KampusDuragiMi);
                if (kampusDuragi == null)
                {
                    continue;
                }

                var durum = RingHesabi.DurakDurumuHesapla(RingHesabi.GununSeferleri(ozet.Hat, Bugun), kampusDuragi, Simdi);
                if (durum.Siradaki is TimeOnly saat && durum.KalanDakika is int kalan)
                {
                    sonuc.Add(new KampusSeferi(ozet, kampusDuragi, saat, kalan));
                }
            }

            return sonuc
                .OrderBy(k => k.KalanDakika)
                .ThenBy(k => k.Ozet.Kod)
                .Take(KampusListesiBoyutu)
                .ToList();
        }

        private static List<RingHattiDuragi> SiraliDuraklar(RingHatti hat) => hat.Duraklar
            .Where(d => d.Mekan != null)
            .OrderBy(d => d.Sira)
            .ToList();

        public record HatOzeti(RingHatti Hat, string Kod, string Yon, int BugunSeferSayisi, TimeOnly? IlkSefer, TimeOnly? SonSefer);

        public record HatGrubu(string Numara, string Renk, List<HatOzeti> Hatlar);

        public record KampusSeferi(HatOzeti Ozet, RingHattiDuragi Durak, TimeOnly Saat, int KalanDakika);
    }
}
