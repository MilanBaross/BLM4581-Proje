using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KampusPortali.Migrations
{
    /// <inheritdoc />
    public partial class RingSeferleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RingHatlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Renk = table.Column<string>(type: "text", nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RingHatlari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RingHattiDuraklari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RingHattiId = table.Column<int>(type: "integer", nullable: false),
                    MekanId = table.Column<int>(type: "integer", nullable: false),
                    Sira = table.Column<int>(type: "integer", nullable: false),
                    DakikaFarki = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RingHattiDuraklari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RingHattiDuraklari_Mekanlar_MekanId",
                        column: x => x.MekanId,
                        principalTable: "Mekanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RingHattiDuraklari_RingHatlari_RingHattiId",
                        column: x => x.RingHattiId,
                        principalTable: "RingHatlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RingSeferleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'1000', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RingHattiId = table.Column<int>(type: "integer", nullable: false),
                    KalkisSaati = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    GunTuru = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RingSeferleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RingSeferleri_RingHatlari_RingHattiId",
                        column: x => x.RingHattiId,
                        principalTable: "RingHatlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Mekanlar",
                columns: new[] { "Id", "Aciklama", "Ad", "Boylam", "Enlem", "Geometri", "Tur" },
                values: new object[,]
                {
                    { 26, "A, B, C ve D Blok yurtlarının önü.", "Yurtlar Ring Durağı", 32.816600000000001, 39.778300000000002, null, "RingDuragi" },
                    { 27, "SKS binası (yemekhane) girişi.", "Yemekhane Ring Durağı", 32.817700000000002, 39.77975, null, "RingDuragi" },
                    { 28, "Bilgisayar ve Jeofizik Mühendisliği bölümleri arası.", "Bilgisayar Mühendisliği Ring Durağı", 32.819600000000001, 39.781350000000003, null, "RingDuragi" },
                    { 29, "Mühendislik Fakültesi Dekanlığı önü.", "Mühendislik Dekanlığı Ring Durağı", 32.823, 39.779699999999998, null, "RingDuragi" },
                    { 30, "Spor Bilimleri Fakültesi önü.", "Spor Bilimleri Ring Durağı", 32.820599999999999, 39.777900000000002, null, "RingDuragi" },
                    { 31, "Teknokent binası girişi.", "Teknokent Ring Durağı", 32.814599999999999, 39.783799999999999, null, "RingDuragi" }
                });

            migrationBuilder.InsertData(
                table: "RingHatlari",
                columns: new[] { "Id", "Aciklama", "Ad", "AktifMi", "Renk" },
                values: new object[,]
                {
                    { 1, "Yurtlardan başlayıp yemekhane, bölümler ve dekanlık üzerinden dönen hat.", "Ring 1 - Kampüs İçi", true, "#0d6efd" },
                    { 2, "Teknokent ile yurtlar ve mühendislik binaları arasında çalışır. Hafta sonu sefer yoktur.", "Ring 2 - Teknokent", true, "#198754" }
                });

            migrationBuilder.InsertData(
                table: "RingHattiDuraklari",
                columns: new[] { "Id", "DakikaFarki", "MekanId", "RingHattiId", "Sira" },
                values: new object[,]
                {
                    { 1, 0, 26, 1, 1 },
                    { 2, 3, 27, 1, 2 },
                    { 3, 7, 28, 1, 3 },
                    { 4, 11, 29, 1, 4 },
                    { 5, 14, 30, 1, 5 },
                    { 6, 0, 31, 2, 1 },
                    { 7, 6, 26, 2, 2 },
                    { 8, 11, 28, 2, 3 },
                    { 9, 15, 29, 2, 4 }
                });

            migrationBuilder.InsertData(
                table: "RingSeferleri",
                columns: new[] { "Id", "GunTuru", "KalkisSaati", "RingHattiId" },
                values: new object[,]
                {
                    { 1, "HaftaIci", new TimeOnly(7, 30, 0), 1 },
                    { 2, "HaftaIci", new TimeOnly(7, 50, 0), 1 },
                    { 3, "HaftaIci", new TimeOnly(8, 10, 0), 1 },
                    { 4, "HaftaIci", new TimeOnly(8, 30, 0), 1 },
                    { 5, "HaftaIci", new TimeOnly(8, 50, 0), 1 },
                    { 6, "HaftaIci", new TimeOnly(9, 10, 0), 1 },
                    { 7, "HaftaIci", new TimeOnly(9, 30, 0), 1 },
                    { 8, "HaftaIci", new TimeOnly(9, 50, 0), 1 },
                    { 9, "HaftaIci", new TimeOnly(10, 10, 0), 1 },
                    { 10, "HaftaIci", new TimeOnly(10, 30, 0), 1 },
                    { 11, "HaftaIci", new TimeOnly(10, 50, 0), 1 },
                    { 12, "HaftaIci", new TimeOnly(11, 10, 0), 1 },
                    { 13, "HaftaIci", new TimeOnly(11, 30, 0), 1 },
                    { 14, "HaftaIci", new TimeOnly(11, 50, 0), 1 },
                    { 15, "HaftaIci", new TimeOnly(12, 10, 0), 1 },
                    { 16, "HaftaIci", new TimeOnly(12, 30, 0), 1 },
                    { 17, "HaftaIci", new TimeOnly(12, 50, 0), 1 },
                    { 18, "HaftaIci", new TimeOnly(13, 10, 0), 1 },
                    { 19, "HaftaIci", new TimeOnly(13, 30, 0), 1 },
                    { 20, "HaftaIci", new TimeOnly(13, 50, 0), 1 },
                    { 21, "HaftaIci", new TimeOnly(14, 10, 0), 1 },
                    { 22, "HaftaIci", new TimeOnly(14, 30, 0), 1 },
                    { 23, "HaftaIci", new TimeOnly(14, 50, 0), 1 },
                    { 24, "HaftaIci", new TimeOnly(15, 10, 0), 1 },
                    { 25, "HaftaIci", new TimeOnly(15, 30, 0), 1 },
                    { 26, "HaftaIci", new TimeOnly(15, 50, 0), 1 },
                    { 27, "HaftaIci", new TimeOnly(16, 10, 0), 1 },
                    { 28, "HaftaIci", new TimeOnly(16, 30, 0), 1 },
                    { 29, "HaftaIci", new TimeOnly(16, 50, 0), 1 },
                    { 30, "HaftaIci", new TimeOnly(17, 10, 0), 1 },
                    { 31, "HaftaIci", new TimeOnly(17, 30, 0), 1 },
                    { 32, "HaftaIci", new TimeOnly(17, 50, 0), 1 },
                    { 33, "HaftaIci", new TimeOnly(18, 10, 0), 1 },
                    { 34, "HaftaIci", new TimeOnly(18, 30, 0), 1 },
                    { 35, "HaftaIci", new TimeOnly(18, 50, 0), 1 },
                    { 36, "HaftaIci", new TimeOnly(19, 10, 0), 1 },
                    { 37, "HaftaIci", new TimeOnly(19, 30, 0), 1 },
                    { 38, "HaftaIci", new TimeOnly(19, 50, 0), 1 },
                    { 39, "HaftaIci", new TimeOnly(20, 10, 0), 1 },
                    { 40, "HaftaIci", new TimeOnly(20, 30, 0), 1 },
                    { 41, "HaftaIci", new TimeOnly(20, 50, 0), 1 },
                    { 42, "HaftaIci", new TimeOnly(21, 10, 0), 1 },
                    { 43, "HaftaIci", new TimeOnly(21, 30, 0), 1 },
                    { 44, "HaftaSonu", new TimeOnly(9, 0, 0), 1 },
                    { 45, "HaftaSonu", new TimeOnly(10, 0, 0), 1 },
                    { 46, "HaftaSonu", new TimeOnly(11, 0, 0), 1 },
                    { 47, "HaftaSonu", new TimeOnly(12, 0, 0), 1 },
                    { 48, "HaftaSonu", new TimeOnly(13, 0, 0), 1 },
                    { 49, "HaftaSonu", new TimeOnly(14, 0, 0), 1 },
                    { 50, "HaftaSonu", new TimeOnly(15, 0, 0), 1 },
                    { 51, "HaftaSonu", new TimeOnly(16, 0, 0), 1 },
                    { 52, "HaftaSonu", new TimeOnly(17, 0, 0), 1 },
                    { 53, "HaftaSonu", new TimeOnly(18, 0, 0), 1 },
                    { 54, "HaftaSonu", new TimeOnly(19, 0, 0), 1 },
                    { 55, "HaftaIci", new TimeOnly(7, 45, 0), 2 },
                    { 56, "HaftaIci", new TimeOnly(8, 15, 0), 2 },
                    { 57, "HaftaIci", new TimeOnly(8, 45, 0), 2 },
                    { 58, "HaftaIci", new TimeOnly(9, 15, 0), 2 },
                    { 59, "HaftaIci", new TimeOnly(9, 45, 0), 2 },
                    { 60, "HaftaIci", new TimeOnly(10, 15, 0), 2 },
                    { 61, "HaftaIci", new TimeOnly(10, 45, 0), 2 },
                    { 62, "HaftaIci", new TimeOnly(11, 15, 0), 2 },
                    { 63, "HaftaIci", new TimeOnly(11, 45, 0), 2 },
                    { 64, "HaftaIci", new TimeOnly(12, 15, 0), 2 },
                    { 65, "HaftaIci", new TimeOnly(12, 45, 0), 2 },
                    { 66, "HaftaIci", new TimeOnly(13, 15, 0), 2 },
                    { 67, "HaftaIci", new TimeOnly(13, 45, 0), 2 },
                    { 68, "HaftaIci", new TimeOnly(14, 15, 0), 2 },
                    { 69, "HaftaIci", new TimeOnly(14, 45, 0), 2 },
                    { 70, "HaftaIci", new TimeOnly(15, 15, 0), 2 },
                    { 71, "HaftaIci", new TimeOnly(15, 45, 0), 2 },
                    { 72, "HaftaIci", new TimeOnly(16, 15, 0), 2 },
                    { 73, "HaftaIci", new TimeOnly(16, 45, 0), 2 },
                    { 74, "HaftaIci", new TimeOnly(17, 15, 0), 2 },
                    { 75, "HaftaIci", new TimeOnly(17, 45, 0), 2 },
                    { 76, "HaftaIci", new TimeOnly(18, 15, 0), 2 },
                    { 77, "HaftaIci", new TimeOnly(18, 45, 0), 2 },
                    { 78, "HaftaIci", new TimeOnly(19, 15, 0), 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_RingHatlari_Ad",
                table: "RingHatlari",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RingHattiDuraklari_MekanId",
                table: "RingHattiDuraklari",
                column: "MekanId");

            migrationBuilder.CreateIndex(
                name: "IX_RingHattiDuraklari_RingHattiId_MekanId",
                table: "RingHattiDuraklari",
                columns: new[] { "RingHattiId", "MekanId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RingHattiDuraklari_RingHattiId_Sira",
                table: "RingHattiDuraklari",
                columns: new[] { "RingHattiId", "Sira" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RingSeferleri_RingHattiId_GunTuru_KalkisSaati",
                table: "RingSeferleri",
                columns: new[] { "RingHattiId", "GunTuru", "KalkisSaati" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RingHattiDuraklari");

            migrationBuilder.DropTable(
                name: "RingSeferleri");

            migrationBuilder.DropTable(
                name: "RingHatlari");

            migrationBuilder.DeleteData(
                table: "Mekanlar",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Mekanlar",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Mekanlar",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Mekanlar",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Mekanlar",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Mekanlar",
                keyColumn: "Id",
                keyValue: 31);
        }
    }
}
