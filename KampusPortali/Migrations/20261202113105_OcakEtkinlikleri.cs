using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KampusPortali.Migrations
{
    /// <inheritdoc />
    public partial class OcakEtkinlikleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Etkinlikler",
                columns: new[] { "Id", "Aciklama", "Baslik", "Konum", "MekanId", "Tarih", "ToplulukAdi" },
                values: new object[,]
                {
                    { 10, "Yılın ilk turnuvası: 6 tur, 10+5 tempo. Başlangıç seviyesindeki oyuncular için ayrı grup açılacak.", "Yeni Yıl Satranç Kupası", "Point Cafe", 12, new DateTime(2027, 1, 6, 11, 0, 0, 0, DateTimeKind.Utc), "Satranç Kulübü" },
                    { 11, "Bu dönem geliştirilen web ve mobil projeler stantlarda tanıtılıyor. Projeni sergilemek istersen topluluğa yaz.", "Dönem Projeleri Sergisi", "Bilgisayar Mühendisliği Bölümü", 2, new DateTime(2027, 1, 13, 10, 0, 0, 0, DateTimeKind.Utc), "Yazılım Topluluğu" },
                    { 12, "Şubat tatilindeki kış kampının programı, ekipman listesi ve kayıt bilgileri anlatılacak.", "Kış Kampı Tanıtım Toplantısı", "Spor Bilimleri Fakültesi", 11, new DateTime(2027, 1, 20, 12, 30, 0, 0, DateTimeKind.Utc), "Dağcılık Kulübü" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Etkinlikler",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Etkinlikler",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Etkinlikler",
                keyColumn: "Id",
                keyValue: 12);
        }
    }
}
