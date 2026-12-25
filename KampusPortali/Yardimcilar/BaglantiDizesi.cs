using Npgsql;

namespace KampusPortali.Yardimcilar
{
    // Veritabanı bağlantı dizesini bulur.
    // Bulut sunucuları (ör. Render) bağlantıyı DATABASE_URL içinde "postgresql://kullanici:sifre@sunucu:port/veritabani"
    // biçiminde verir; Npgsql bu biçimi okuyamadığı için "Host=...;Username=..." biçimine çevrilir.
    public static class BaglantiDizesi
    {
        public static string? Bul(IConfiguration ayarlar)
        {
            var adres = ayarlar["DATABASE_URL"];
            return string.IsNullOrWhiteSpace(adres)
                ? ayarlar.GetConnectionString("DefaultConnection")
                : AdrestenCevir(adres);
        }

        public static string AdrestenCevir(string adres)
        {
            var uri = new Uri(adres);
            if (uri.Scheme is not ("postgres" or "postgresql"))
            {
                throw new ArgumentException("DATABASE_URL postgres:// ya da postgresql:// ile başlamalı.", nameof(adres));
            }

            var kullanici = uri.UserInfo.Split(':', 2);

            var dize = new NpgsqlConnectionStringBuilder
            {
                Host = uri.Host,
                Port = uri.IsDefaultPort || uri.Port <= 0 ? 5432 : uri.Port,
                Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
                Username = Uri.UnescapeDataString(kullanici[0]),
                Password = kullanici.Length > 1 ? Uri.UnescapeDataString(kullanici[1]) : null,
                // Sunucu SSL destekliyorsa şifreli bağlanılır, desteklemiyorsa düz bağlantı kullanılır.
                SslMode = SslMode.Prefer,
                // Kerberos (GSS) kullanılmıyor; kapatılmazsa Linux sunucuda gereksiz kütüphane hatası yazılıyor.
                GssEncryptionMode = GssEncryptionMode.Disable
            };

            return dize.ConnectionString;
        }
    }
}
