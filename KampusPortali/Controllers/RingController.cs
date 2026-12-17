using KampusPortali.Data;
using KampusPortali.Dtos;
using KampusPortali.Models;
using KampusPortali.Yardimcilar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Controllers
{
    [ApiController]
    [Route("api/ring")]
    [Authorize]
    [Produces("application/json")]
    public class RingController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RingController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("hatlar")]
        [ProducesResponseType<List<RingHattiBilgisi>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> Hatlar()
        {
            var hatlar = await _context.RingHatlari
                .AsNoTracking()
                .Include(h => h.Duraklar).ThenInclude(d => d.Mekan)
                .OrderBy(h => h.Id)
                .ToListAsync();

            return Ok(hatlar.Select(HattiDonustur));
        }

        [HttpGet("hatlar/{id:int}/seferler")]
        [ProducesResponseType<RingSeferleriYaniti>(StatusCodes.Status200OK)]
        [ProducesResponseType<HataYaniti>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<HataYaniti>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Seferler(int id, [FromQuery] string? gun)
        {
            var gunTuru = DateOnly.FromDateTime(TurkiyeSaati.Simdi()).GunTuru();
            if (!string.IsNullOrWhiteSpace(gun))
            {
                if (GunTurunuCoz(gun) is not RingGunTuru secilen)
                {
                    return BadRequest(HataYaniti.Alan("gun", "Gün 'hafta-ici', 'cumartesi' ya da 'pazar' olmalıdır."));
                }
                gunTuru = secilen;
            }

            var hat = await _context.RingHatlari
                .AsNoTracking()
                .Include(h => h.Duraklar).ThenInclude(d => d.Mekan)
                .Include(h => h.Seferler)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hat == null)
            {
                return NotFound(new HataYaniti("Ring hattı bulunamadı."));
            }

            var duraklar = hat.Duraklar.Where(d => d.Mekan != null).OrderBy(d => d.Sira).ToList();
            var seferler = hat.Seferler
                .Where(s => s.GunTuru == gunTuru)
                .OrderBy(s => s.KalkisSaati)
                .Select(s => new RingSeferBilgisi(
                    s.Id,
                    Saat(s.KalkisSaati),
                    duraklar.Select(d => new RingDurakVarisi(d.MekanId, d.Mekan!.Ad, Saat(s.DuragaVaris(d)))).ToList()))
                .ToList();

            return Ok(new RingSeferleriYaniti(hat.Id, hat.Ad, gunTuru.GorunenAd(), seferler));
        }

        [HttpGet("duraklar/{id:int}/siradaki")]
        [ProducesResponseType<RingDurakSiradakiYaniti>(StatusCodes.Status200OK)]
        [ProducesResponseType<HataYaniti>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Siradaki(int id)
        {
            var durak = await _context.Mekanlar
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id && m.Tur == MekanTuru.RingDuragi);

            if (durak == null)
            {
                return NotFound(new HataYaniti("Ring durağı bulunamadı."));
            }

            var simdi = TurkiyeSaati.Simdi();
            var bugun = DateOnly.FromDateTime(simdi);
            var simdiSaat = RingHesabi.DakikayaYuvarla(simdi);

            var hatlar = await _context.RingHatlari
                .AsNoTracking()
                .Include(h => h.Duraklar)
                .Include(h => h.Seferler)
                .Where(h => h.Duraklar.Any(d => d.MekanId == id))
                .OrderBy(h => h.Id)
                .ToListAsync();

            var sonuclar = hatlar.Select(hat =>
            {
                var hatDuragi = hat.Duraklar.First(d => d.MekanId == id);
                var seferler = RingHesabi.GununSeferleri(hat, bugun);
                var durum = RingHesabi.DurakDurumuHesapla(seferler, hatDuragi, simdiSaat);

                string mesaj;
                if (!hat.AktifMi)
                {
                    mesaj = "Hat şu an çalışmıyor.";
                }
                else if (seferler.Count == 0)
                {
                    mesaj = "Bugün sefer yok.";
                }
                else if (durum.KalanDakika is int kalan)
                {
                    mesaj = RingHesabi.KalanMetni(kalan);
                }
                else
                {
                    mesaj = "Bugün sefer kalmadı.";
                }

                return new RingSiradakiSefer(
                    hat.Id,
                    hat.Ad,
                    hat.Renk,
                    durum.Siradaki is TimeOnly saat ? Saat(saat) : null,
                    durum.KalanDakika,
                    mesaj);
            }).ToList();

            return Ok(new RingDurakSiradakiYaniti(
                durak.Id,
                durak.Ad,
                bugun.ToString("yyyy-MM-dd"),
                Saat(simdiSaat),
                bugun.GunTuru().GorunenAd(),
                sonuclar));
        }

        private static RingHattiBilgisi HattiDonustur(RingHatti hat) => new(
            hat.Id,
            hat.Ad,
            hat.Renk,
            hat.Aciklama,
            hat.AktifMi,
            hat.Duraklar
                .Where(d => d.Mekan != null)
                .OrderBy(d => d.Sira)
                .Select(d => new RingDuragiBilgisi(d.MekanId, d.Mekan!.Ad, d.Sira, d.DakikaFarki, d.Mekan.Enlem, d.Mekan.Boylam))
                .ToList());

        private static RingGunTuru? GunTurunuCoz(string gun) =>
            gun.Trim().ToLowerInvariant().Replace("-", "").Replace("_", "").Replace(" ", "") switch
            {
                "haftaici" or "haftaiçi" => RingGunTuru.HaftaIci,
                "cumartesi" => RingGunTuru.Cumartesi,
                "pazar" => RingGunTuru.Pazar,
                _ => null
            };

        private static string Saat(TimeOnly saat) => saat.ToString("HH:mm");
    }
}
