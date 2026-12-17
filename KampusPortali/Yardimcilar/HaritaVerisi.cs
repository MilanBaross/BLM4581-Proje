using System.Text.Json;
using KampusPortali.Models;

namespace KampusPortali.Yardimcilar
{
    public static class HaritaVerisi
    {
        public static string Json(IEnumerable<Mekan> mekanlar) =>
            JsonSerializer.Serialize(mekanlar.Select(m => new
            {
                id = m.Id,
                ad = m.Ad,
                tur = m.Tur.ToString(),
                turAdi = m.Tur.GorunenAd(),
                ikon = m.Tur.Ikon(),
                enlem = m.Enlem,
                boylam = m.Boylam,
                aciklama = m.Aciklama,
                derslikler = m.Derslikler.Select(d => d.Ad).OrderBy(a => a).ToList(),
                geometri = m.Geometri == null ? (JsonElement?)null : JsonDocument.Parse(m.Geometri).RootElement.Clone()
            }));
    }
}
