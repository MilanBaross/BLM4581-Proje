using KampusPortali.Data;
using KampusPortali.Dtos;
using KampusPortali.Models;
using KampusPortali.Yardimcilar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KampusPortali.Controllers
{
    // Sitedeki Kayıp Eşya sayfalarıyla aynı kurallar: giriş yapan herkes ilan ekler,
    // ilanı sadece ekleyen kişi ya da yönetici düzenler/siler.
    [ApiController]
    [Route("api/kayip-esyalar")]
    [Authorize]
    [Produces("application/json")]
    public class KayipEsyalarController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Kullanici> _userManager;

        public KayipEsyalarController(ApplicationDbContext context, UserManager<Kullanici> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        [ProducesResponseType<List<KayipEsyaBilgisi>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> Listele([FromQuery] bool bekleyenler = false)
        {
            var sorgu = _context.KayipEsyalar
                .AsNoTracking()
                .Include(e => e.BildirenKullanici)
                .AsQueryable();

            if (bekleyenler)
            {
                sorgu = sorgu.Where(e => !e.TeslimEdildiMi);
            }

            var ilanlar = await sorgu
                .OrderByDescending(e => e.BulunmaTarihi)
                .ThenByDescending(e => e.Id)
                .ToListAsync();

            return Ok(ilanlar.Select(Donustur));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType<KayipEsyaBilgisi>(StatusCodes.Status200OK)]
        [ProducesResponseType<HataYaniti>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Getir(int id)
        {
            var ilan = await IlaniBulAsync(id);
            return ilan == null ? Bulunamadi() : Ok(Donustur(ilan));
        }

        [HttpPost]
        [ProducesResponseType<KayipEsyaBilgisi>(StatusCodes.Status201Created)]
        [ProducesResponseType<HataYaniti>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<HataYaniti>(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Ekle(KayipEsyaIstegi istek)
        {
            // Bildiren kişi istekten değil, oturum çerezindeki kullanıcıdan alınır.
            if (KullaniciId() is not int kullaniciId)
            {
                return Unauthorized(new HataYaniti("Bu işlem için giriş yapmalısınız."));
            }

            if (IleriTarihMi(istek))
            {
                return IleriTarihHatasi();
            }

            var ilan = new KayipEsya { BildirenKullaniciId = kullaniciId };
            Doldur(ilan, istek);
            _context.KayipEsyalar.Add(ilan);
            await _context.SaveChangesAsync();
            await _context.Entry(ilan).Reference(e => e.BildirenKullanici).LoadAsync();

            return CreatedAtAction(nameof(Getir), new { id = ilan.Id }, Donustur(ilan));
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType<KayipEsyaBilgisi>(StatusCodes.Status200OK)]
        [ProducesResponseType<HataYaniti>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<HataYaniti>(StatusCodes.Status403Forbidden)]
        [ProducesResponseType<HataYaniti>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Guncelle(int id, KayipEsyaIstegi istek)
        {
            var ilan = await IlaniBulAsync(id, takipEt: true);
            if (ilan == null)
            {
                return Bulunamadi();
            }

            if (!YetkiliMi(ilan))
            {
                return YetkiYok();
            }

            if (IleriTarihMi(istek))
            {
                return IleriTarihHatasi();
            }

            Doldur(ilan, istek);
            await _context.SaveChangesAsync();

            return Ok(Donustur(ilan));
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<HataYaniti>(StatusCodes.Status403Forbidden)]
        [ProducesResponseType<HataYaniti>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Sil(int id)
        {
            var ilan = await _context.KayipEsyalar.FindAsync(id);
            if (ilan == null)
            {
                return Bulunamadi();
            }

            if (!YetkiliMi(ilan))
            {
                return YetkiYok();
            }

            _context.KayipEsyalar.Remove(ilan);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private Task<KayipEsya?> IlaniBulAsync(int id, bool takipEt = false)
        {
            var sorgu = _context.KayipEsyalar.Include(e => e.BildirenKullanici).AsQueryable();
            if (!takipEt)
            {
                sorgu = sorgu.AsNoTracking();
            }
            return sorgu.FirstOrDefaultAsync(e => e.Id == id);
        }

        private static void Doldur(KayipEsya ilan, KayipEsyaIstegi istek)
        {
            ilan.Baslik = istek.Baslik.Trim();
            ilan.Aciklama = istek.Aciklama.Trim();
            ilan.BulunanYer = istek.BulunanYer.Trim();
            // PostgreSQL timestamptz sadece UTC kabul eder.
            ilan.BulunmaTarihi = istek.BulunmaTarihi!.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            ilan.TeslimEdildiMi = istek.TeslimEdildiMi;
        }

        private static bool IleriTarihMi(KayipEsyaIstegi istek) =>
            istek.BulunmaTarihi > DateOnly.FromDateTime(TurkiyeSaati.Simdi());

        private BadRequestObjectResult IleriTarihHatasi() =>
            BadRequest(HataYaniti.Alan("bulunmaTarihi", "Bulunma tarihi ileri bir tarih olamaz."));

        private NotFoundObjectResult Bulunamadi() => NotFound(new HataYaniti("İlan bulunamadı."));

        private ObjectResult YetkiYok() =>
            StatusCode(StatusCodes.Status403Forbidden, new HataYaniti("Bu ilanı sadece ekleyen kişi ya da yönetici değiştirebilir."));

        private int? KullaniciId() =>
            int.TryParse(_userManager.GetUserId(User), out var id) ? id : null;

        private bool YetkiliMi(KayipEsya ilan) =>
            ilan.BildirenKullaniciId == KullaniciId() || User.IsInRole(Roller.Yonetici);

        private KayipEsyaBilgisi Donustur(KayipEsya e) => new(
            e.Id,
            e.Baslik,
            e.Aciklama,
            e.BulunanYer,
            DateOnly.FromDateTime(e.BulunmaTarihi),
            e.TeslimEdildiMi,
            e.BildirenKullaniciId,
            e.BildirenKullanici != null ? $"{e.BildirenKullanici.Ad} {e.BildirenKullanici.Soyad}" : "Bilinmiyor",
            YetkiliMi(e));
    }
}
