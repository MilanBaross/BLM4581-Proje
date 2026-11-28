using KampusPortali.Models;

namespace KampusPortali.Data
{
    public static class YemekhaneTohumVerisi
    {
        private const int PointCafeId = 12;

        public static readonly KantinUrunu[] Urunler =
        {
            new() { Id = 1, MekanId = PointCafeId, Ad = "Çay", Kategori = UrunKategorisi.SicakIcecek, Fiyat = 15m },
            new() { Id = 2, MekanId = PointCafeId, Ad = "Türk Kahvesi", Kategori = UrunKategorisi.SicakIcecek, Fiyat = 60m },
            new() { Id = 3, MekanId = PointCafeId, Ad = "Filtre Kahve", Kategori = UrunKategorisi.SicakIcecek, Fiyat = 70m },
            new() { Id = 4, MekanId = PointCafeId, Ad = "Latte", Kategori = UrunKategorisi.SicakIcecek, Fiyat = 85m },
            new() { Id = 5, MekanId = PointCafeId, Ad = "Sıcak Çikolata", Kategori = UrunKategorisi.SicakIcecek, Fiyat = 75m },
            new() { Id = 6, MekanId = PointCafeId, Ad = "Su (0,5 L)", Kategori = UrunKategorisi.SogukIcecek, Fiyat = 10m },
            new() { Id = 7, MekanId = PointCafeId, Ad = "Ayran", Kategori = UrunKategorisi.SogukIcecek, Fiyat = 25m },
            new() { Id = 8, MekanId = PointCafeId, Ad = "Meyve Suyu", Kategori = UrunKategorisi.SogukIcecek, Fiyat = 40m },
            new() { Id = 9, MekanId = PointCafeId, Ad = "Gazlı İçecek", Kategori = UrunKategorisi.SogukIcecek, Fiyat = 45m },
            new() { Id = 10, MekanId = PointCafeId, Ad = "Kaşarlı Tost", Kategori = UrunKategorisi.Yiyecek, Fiyat = 90m },
            new() { Id = 11, MekanId = PointCafeId, Ad = "Karışık Tost", Kategori = UrunKategorisi.Yiyecek, Fiyat = 110m },
            new() { Id = 12, MekanId = PointCafeId, Ad = "Tavuklu Sandviç", Kategori = UrunKategorisi.Yiyecek, Fiyat = 120m },
            new() { Id = 13, MekanId = PointCafeId, Ad = "Simit", Kategori = UrunKategorisi.Atistirmalik, Fiyat = 25m },
            new() { Id = 14, MekanId = PointCafeId, Ad = "Peynirli Poğaça", Kategori = UrunKategorisi.Atistirmalik, Fiyat = 30m },
            new() { Id = 15, MekanId = PointCafeId, Ad = "Çikolata", Kategori = UrunKategorisi.Atistirmalik, Fiyat = 40m },
            new() { Id = 16, MekanId = PointCafeId, Ad = "Kek", Kategori = UrunKategorisi.Tatli, Fiyat = 50m },
            new() { Id = 17, MekanId = PointCafeId, Ad = "Cheesecake", Kategori = UrunKategorisi.Tatli, Fiyat = 110m, MevcutMu = false },
        };
    }
}
