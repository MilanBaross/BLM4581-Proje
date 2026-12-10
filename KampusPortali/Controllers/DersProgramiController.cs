using System.Globalization;
using KampusPortali.Data;
using KampusPortali.Dtos;
using KampusPortali.Models;
using KampusPortali.Yardimcilar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Controllers
{
    // Ders programını okumak için uç noktalar. Gün adları Türkçe yazılır: pazartesi, sali, ...
    [ApiController]
    [Route("api/ders-programi")]
    [Authorize]
    [Produces("application/json")]
    public class DersProgramiController : ControllerBase
    {
        private static readonly CultureInfo Tr = new("tr-TR");

        private readonly ApplicationDbContext _context;

        public DersProgramiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [ProducesResponseType<List<DersBilgisi>>(StatusCodes.Status200OK)]
        [ProducesResponseType<HataYaniti>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Listele([FromQuery] string? gun, [FromQuery] string? kod)
        {
            var sorgu = DersSorgusu();

            if (!string.IsNullOrWhiteSpace(gun))
            {
                if (GunuCoz(gun) is not DayOfWeek secilenGun)
                {
                    return GunHatasi();
                }
                sorgu = sorgu.Where(d => d.Gun == secilenGun);
            }

            if (!string.IsNullOrWhiteSpace(kod))
            {
                var aranan = kod.Trim().ToUpper(Tr);
                sorgu = sorgu.Where(d => d.Kod == aranan);
            }

            return Ok(Sirala(await sorgu.ToListAsync()).Select(DersiDonustur));
        }

        [HttpGet("derslikler")]
        [ProducesResponseType<List<DerslikBilgisi>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> Derslikler()
        {
            var derslikler = await _context.Derslikler
                .AsNoTracking()
                .Include(d => d.Mekan)
                .OrderBy(d => d.Ad)
                .ToListAsync();

            return Ok(derslikler.Select(DersligiDonustur));
        }

        [HttpGet("derslikler/{derslikId:int}")]
        [ProducesResponseType<DerslikProgrami>(StatusCodes.Status200OK)]
        [ProducesResponseType<HataYaniti>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DerslikProgrami(int derslikId)
        {
            var derslik = await _context.Derslikler
                .AsNoTracking()
                .Include(d => d.Mekan)
                .FirstOrDefaultAsync(d => d.Id == derslikId);

            if (derslik == null)
            {
                return NotFound(new HataYaniti("Derslik bulunamadı."));
            }

            var dersler = await DersSorgusu()
                .Where(d => d.DerslikId == derslikId)
                .ToListAsync();

            return Ok(new DerslikProgrami(DersligiDonustur(derslik), Sirala(dersler).Select(DersiDonustur).ToList()));
        }

        // Gün ve saat verilmezse Türkiye saatiyle şu an kullanılır.
        [HttpGet("bos-derslikler")]
        [ProducesResponseType<BosDersliklerYaniti>(StatusCodes.Status200OK)]
        [ProducesResponseType<HataYaniti>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> BosDerslikler([FromQuery] string? gun, [FromQuery] string? saat)
        {
            var simdi = TurkiyeSaati.Simdi();
            var secilenGun = simdi.DayOfWeek;
            var secilenSaat = TimeOnly.FromDateTime(simdi);

            if (!string.IsNullOrWhiteSpace(gun))
            {
                if (GunuCoz(gun) is not DayOfWeek g)
                {
                    return GunHatasi();
                }
                secilenGun = g;
            }

            if (!string.IsNullOrWhiteSpace(saat))
            {
                if (!TimeOnly.TryParseExact(saat.Trim(), "HH:mm", out var s))
                {
                    return BadRequest(HataYaniti.Alan("saat", "Saat 'SS:dd' biçiminde olmalıdır, örneğin 13:30."));
                }
                secilenSaat = s;
            }

            var derslikler = await _context.Derslikler
                .AsNoTracking()
                .Include(d => d.Mekan)
                .Where(d => d.MekanId != null && d.MusaitMi)
                .ToListAsync();

            var gunDersleri = await _context.Dersler
                .AsNoTracking()
                .Where(d => d.Gun == secilenGun && d.DerslikId != null)
                .ToListAsync();

            var bosOlanlar = new List<(Derslik Derslik, TimeOnly? BosKadar)>();
            foreach (var derslik in derslikler)
            {
                var dersleri = gunDersleri.Where(d => d.DerslikId == derslik.Id).ToList();

                if (dersleri.Any(d => d.BaslangicSaati <= secilenSaat && secilenSaat < d.BitisSaati))
                {
                    continue;
                }

                var sonraki = dersleri
                    .Where(d => d.BaslangicSaati > secilenSaat)
                    .OrderBy(d => d.BaslangicSaati)
                    .FirstOrDefault();

                bosOlanlar.Add((derslik, sonraki?.BaslangicSaati));
            }

            var sirali = bosOlanlar
                .OrderBy(b => b.BosKadar.HasValue)
                .ThenByDescending(b => b.BosKadar)
                .ThenBy(b => b.Derslik.Ad)
                .Select(b => new BosDerslikBilgisi(DersligiDonustur(b.Derslik), b.BosKadar?.ToString("HH:mm")))
                .ToList();

            return Ok(new BosDersliklerYaniti(GunAdi(secilenGun), secilenSaat.ToString("HH:mm"), sirali));
        }

        private IQueryable<Ders> DersSorgusu() => _context.Dersler
            .AsNoTracking()
            .Include(d => d.Derslik).ThenInclude(dl => dl!.Mekan)
            .Include(d => d.Akademisyen);

        // Hafta pazartesiden başlar.
        private static IEnumerable<Ders> Sirala(IEnumerable<Ders> dersler) => dersler
            .OrderBy(d => ((int)d.Gun + 6) % 7)
            .ThenBy(d => d.BaslangicSaati)
            .ThenBy(d => d.Kod);

        private static DayOfWeek? GunuCoz(string gun)
        {
            var aranan = Sadelestir(gun);
            foreach (var g in Enum.GetValues<DayOfWeek>())
            {
                if (Sadelestir(GunAdi(g)) == aranan)
                {
                    return g;
                }
            }
            return null;
        }

        // "Salı", "sali", "SALI" aynı kabul edilir.
        private static string Sadelestir(string metin) => metin.Trim().ToLower(Tr)
            .Replace('ı', 'i').Replace('ş', 's').Replace('ç', 'c').Replace('ğ', 'g').Replace('ü', 'u').Replace('ö', 'o');

        private static string GunAdi(DayOfWeek gun) => Tr.DateTimeFormat.GetDayName(gun);

        private BadRequestObjectResult GunHatasi() =>
            BadRequest(HataYaniti.Alan("gun", "Gün adı geçersiz. Örnek: pazartesi, sali, carsamba."));

        private static DersBilgisi DersiDonustur(Ders d) => new(
            d.Id,
            d.Kod,
            d.DersAdi,
            d.LabMi,
            d.Grup,
            GunAdi(d.Gun),
            d.BaslangicSaati.ToString("HH:mm"),
            d.BitisSaati.ToString("HH:mm"),
            d.DerslikId,
            d.Derslik?.Ad,
            d.Derslik?.Mekan?.Ad,
            d.AkademisyenId,
            d.Akademisyen != null ? $"{d.Akademisyen.Unvan} {d.Akademisyen.Ad} {d.Akademisyen.Soyad}" : null);

        private static DerslikBilgisi DersligiDonustur(Derslik d) =>
            new(d.Id, d.Ad, d.Blok, d.Kat, d.Kapasite, d.MekanId, d.Mekan?.Ad);
    }
}
