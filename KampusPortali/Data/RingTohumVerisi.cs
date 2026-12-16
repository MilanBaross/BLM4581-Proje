using KampusPortali.Models;

namespace KampusPortali.Data
{
    // Örnek ring hatları ve sefer saatleri (gerçek tarife değildir).
    public static class RingTohumVerisi
    {
        public const int YurtlarDuragi = 26;
        public const int YemekhaneDuragi = 27;
        public const int BilgisayarDuragi = 28;
        public const int DekanlikDuragi = 29;
        public const int SporDuragi = 30;
        public const int TeknokentDuragi = 31;

        public static readonly Mekan[] Duraklar =
        {
            Durak(YurtlarDuragi, "Yurtlar Ring Durağı", 39.778300, 32.816600, "A, B, C ve D Blok yurtlarının önü."),
            Durak(YemekhaneDuragi, "Yemekhane Ring Durağı", 39.779750, 32.817700, "SKS binası (yemekhane) girişi."),
            Durak(BilgisayarDuragi, "Bilgisayar Mühendisliği Ring Durağı", 39.781350, 32.819600, "Bilgisayar ve Jeofizik Mühendisliği bölümleri arası."),
            Durak(DekanlikDuragi, "Mühendislik Dekanlığı Ring Durağı", 39.779700, 32.823000, "Mühendislik Fakültesi Dekanlığı önü."),
            Durak(SporDuragi, "Spor Bilimleri Ring Durağı", 39.777900, 32.820600, "Spor Bilimleri Fakültesi önü."),
            Durak(TeknokentDuragi, "Teknokent Ring Durağı", 39.783800, 32.814600, "Teknokent binası girişi.")
        };

        public static readonly RingHatti[] Hatlar =
        {
            new()
            {
                Id = 1,
                Ad = "Ring 1 - Kampüs İçi",
                Renk = "#0d6efd",
                Aciklama = "Yurtlardan başlayıp yemekhane, bölümler ve dekanlık üzerinden dönen hat."
            },
            new()
            {
                Id = 2,
                Ad = "Ring 2 - Teknokent",
                Renk = "#198754",
                Aciklama = "Teknokent ile yurtlar ve mühendislik binaları arasında çalışır. Hafta sonu sefer yoktur."
            }
        };

        public static readonly RingHattiDuragi[] HatDuraklari =
        {
            new() { Id = 1, RingHattiId = 1, MekanId = YurtlarDuragi, Sira = 1, DakikaFarki = 0 },
            new() { Id = 2, RingHattiId = 1, MekanId = YemekhaneDuragi, Sira = 2, DakikaFarki = 3 },
            new() { Id = 3, RingHattiId = 1, MekanId = BilgisayarDuragi, Sira = 3, DakikaFarki = 7 },
            new() { Id = 4, RingHattiId = 1, MekanId = DekanlikDuragi, Sira = 4, DakikaFarki = 11 },
            new() { Id = 5, RingHattiId = 1, MekanId = SporDuragi, Sira = 5, DakikaFarki = 14 },

            new() { Id = 6, RingHattiId = 2, MekanId = TeknokentDuragi, Sira = 1, DakikaFarki = 0 },
            new() { Id = 7, RingHattiId = 2, MekanId = YurtlarDuragi, Sira = 2, DakikaFarki = 6 },
            new() { Id = 8, RingHattiId = 2, MekanId = BilgisayarDuragi, Sira = 3, DakikaFarki = 11 },
            new() { Id = 9, RingHattiId = 2, MekanId = DekanlikDuragi, Sira = 4, DakikaFarki = 15 }
        };

        public static readonly RingSeferi[] Seferler = SeferleriOlustur();

        private static Mekan Durak(int id, string ad, double enlem, double boylam, string aciklama) => new()
        {
            Id = id,
            Ad = ad,
            Tur = MekanTuru.RingDuragi,
            Enlem = enlem,
            Boylam = boylam,
            Aciklama = aciklama
        };

        private static RingSeferi[] SeferleriOlustur()
        {
            var seferler = new List<RingSeferi>();

            // Ring 1: hafta içi 07:30-21:30 arası 20 dakikada bir, hafta sonu 09:00-19:00 arası saatte bir.
            Ekle(seferler, 1, RingGunTuru.HaftaIci, new TimeOnly(7, 30), new TimeOnly(21, 30), 20);
            Ekle(seferler, 1, RingGunTuru.HaftaSonu, new TimeOnly(9, 0), new TimeOnly(19, 0), 60);

            // Ring 2: sadece hafta içi 07:45-19:15 arası 30 dakikada bir.
            Ekle(seferler, 2, RingGunTuru.HaftaIci, new TimeOnly(7, 45), new TimeOnly(19, 15), 30);

            for (var i = 0; i < seferler.Count; i++)
            {
                seferler[i].Id = i + 1;
            }

            return seferler.ToArray();
        }

        private static void Ekle(List<RingSeferi> seferler, int hatId, RingGunTuru gun, TimeOnly ilk, TimeOnly son, int aralikDakika)
        {
            for (var saat = ilk; saat <= son; saat = saat.AddMinutes(aralikDakika))
            {
                seferler.Add(new RingSeferi { RingHattiId = hatId, GunTuru = gun, KalkisSaati = saat });
            }
        }
    }
}
