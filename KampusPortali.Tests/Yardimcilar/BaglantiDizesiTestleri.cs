using KampusPortali.Yardimcilar;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace KampusPortali.Tests.Yardimcilar
{
    public class BaglantiDizesiTestleri
    {
        [Fact]
        public void Bulut_adresi_npgsql_bicimine_cevrilir()
        {
            var dize = new NpgsqlConnectionStringBuilder(
                BaglantiDizesi.AdrestenCevir("postgresql://aühub:gizli%40sifre@db.ornek.com:6543/kampus"));

            Assert.Equal("db.ornek.com", dize.Host);
            Assert.Equal(6543, dize.Port);
            Assert.Equal("kampus", dize.Database);
            Assert.Equal("aühub", dize.Username);
            Assert.Equal("gizli@sifre", dize.Password);
        }

        [Fact]
        public void Port_yazilmamissa_5432_kullanilir()
        {
            var dize = new NpgsqlConnectionStringBuilder(
                BaglantiDizesi.AdrestenCevir("postgres://kullanici:sifre@dpg-abc/kampus"));

            Assert.Equal(5432, dize.Port);
        }

        [Fact]
        public void Postgres_olmayan_adres_reddedilir()
        {
            Assert.Throws<ArgumentException>(() => BaglantiDizesi.AdrestenCevir("mysql://k:s@sunucu/db"));
        }

        [Fact]
        public void DATABASE_URL_yoksa_appsettings_baglantisi_kullanilir()
        {
            var ayarlar = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=KampusPortaliDb"
                })
                .Build();

            Assert.Equal("Host=localhost;Database=KampusPortaliDb", BaglantiDizesi.Bul(ayarlar));
        }

        [Fact]
        public void DATABASE_URL_varsa_once_o_kullanilir()
        {
            var ayarlar = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["DATABASE_URL"] = "postgresql://k:s@bulut/kampus",
                    ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=KampusPortaliDb"
                })
                .Build();

            Assert.Contains("Host=bulut", BaglantiDizesi.Bul(ayarlar));
        }
    }
}
