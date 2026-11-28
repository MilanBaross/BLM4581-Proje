using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KampusPortali.Migrations
{
    /// <inheritdoc />
    public partial class YemekMenusuOgun : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_YemekMenuleri_Tarih",
                table: "YemekMenuleri");

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "YemekMenuleri",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.AddColumn<string>(
                name: "Ogun",
                table: "YemekMenuleri",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_YemekMenuleri_Tarih_Ogun",
                table: "YemekMenuleri",
                columns: new[] { "Tarih", "Ogun" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_YemekMenuleri_Tarih_Ogun",
                table: "YemekMenuleri");

            migrationBuilder.DropColumn(
                name: "Ogun",
                table: "YemekMenuleri");

            migrationBuilder.InsertData(
                table: "YemekMenuleri",
                columns: new[] { "Id", "AnaYemek", "Corba", "Kalori", "Tarih", "Tatli", "VejetaryenSecenek", "YanYemek" },
                values: new object[,]
                {
                    { 1, "Orman Kebabı", "Mercimek Çorbası", 1050, new DateOnly(2026, 11, 23), "Sütlaç", "Sebzeli Türlü", "Pirinç Pilavı" },
                    { 2, "Tavuk Sote", "Ezogelin Çorbası", 980, new DateOnly(2026, 11, 24), "Mevsim Meyvesi", "Zeytinyağlı Taze Fasulye", "Bulgur Pilavı" },
                    { 3, "Etli Kuru Fasulye", "Domates Çorbası", 1120, new DateOnly(2026, 11, 25), "Turşu", "Zeytinyağlı Kuru Fasulye", "Pirinç Pilavı" },
                    { 4, "Fırında Köfte", "Yayla Çorbası", 1150, new DateOnly(2026, 11, 26), "Revani", "Sebze Graten", "Patates Püresi" },
                    { 5, "Fırın Tavuk", "Tarhana Çorbası", 1010, new DateOnly(2026, 11, 27), "Ayran", "Mantar Sote", "Şehriyeli Pilav" },
                    { 6, "Etli Nohut", "Sebze Çorbası", 1080, new DateOnly(2026, 11, 30), "Cacık", "Zeytinyağlı Nohut", "Pirinç Pilavı" },
                    { 7, "Tavuk Şiş", "Mercimek Çorbası", 1090, new DateOnly(2026, 12, 1), "Kemalpaşa Tatlısı", "Sebzeli Bulgur", "Bulgur Pilavı" },
                    { 8, "İzmir Köfte", "Şehriye Çorbası", 1060, new DateOnly(2026, 12, 2), "Mevsim Meyvesi", "Zeytinyağlı Pırasa", "Pirinç Pilavı" },
                    { 9, "Karnıyarık", "Ezogelin Çorbası", 1000, new DateOnly(2026, 12, 3), "Yoğurt", "İmam Bayıldı", "Pirinç Pilavı" },
                    { 10, "Tavuk Döner", "Yayla Çorbası", 1170, new DateOnly(2026, 12, 4), "Supangle", "Sebzeli Makarna", "Bulgur Pilavı" },
                    { 11, "Etli Bezelye", "Domates Çorbası", 990, new DateOnly(2026, 12, 7), "Ayran", "Zeytinyağlı Bezelye", "Pirinç Pilavı" },
                    { 12, "Fırında Makarna", "Tarhana Çorbası", 1110, new DateOnly(2026, 12, 8), "Puding", "Peynirli Makarna", "Mevsim Salata" },
                    { 13, "Tas Kebabı", "Mercimek Çorbası", 1070, new DateOnly(2026, 12, 9), "Mevsim Meyvesi", "Ispanaklı Börek", "Bulgur Pilavı" },
                    { 14, "Tavuk Haşlama", "Sebze Çorbası", 980, new DateOnly(2026, 12, 10), "Kazandibi", "Sebzeli Pilav", "Pirinç Pilavı" },
                    { 15, "Kadınbudu Köfte", "Ezogelin Çorbası", 1140, new DateOnly(2026, 12, 11), "Cacık", "Mücver", "Patates Püresi" },
                    { 16, "Etli Kuru Fasulye", "Yayla Çorbası", 1120, new DateOnly(2026, 12, 14), "Turşu", "Zeytinyağlı Kuru Fasulye", "Pirinç Pilavı" },
                    { 17, "Tavuk Pirzola", "Şehriye Çorbası", 1160, new DateOnly(2026, 12, 15), "Şekerpare", "Mantarlı Makarna", "Bulgur Pilavı" },
                    { 18, "Etli Taze Fasulye", "Domates Çorbası", 960, new DateOnly(2026, 12, 16), "Yoğurt", "Zeytinyağlı Taze Fasulye", "Pirinç Pilavı" },
                    { 19, "Hasanpaşa Köfte", "Mercimek Çorbası", 1100, new DateOnly(2026, 12, 17), "Mevsim Meyvesi", "Patlıcan Musakka", "Şehriyeli Pilav" },
                    { 20, "Fırın Tavuk", "Tarhana Çorbası", 1030, new DateOnly(2026, 12, 18), "Güllaç", "Sebze Graten", "Mevsim Salata" },
                    { 21, "Orman Kebabı", "Mercimek Çorbası", 1050, new DateOnly(2026, 12, 21), "Sütlaç", "Sebzeli Türlü", "Pirinç Pilavı" },
                    { 22, "Tavuk Sote", "Ezogelin Çorbası", 980, new DateOnly(2026, 12, 22), "Mevsim Meyvesi", "Zeytinyağlı Taze Fasulye", "Bulgur Pilavı" },
                    { 23, "Etli Kuru Fasulye", "Domates Çorbası", 1120, new DateOnly(2026, 12, 23), "Turşu", "Zeytinyağlı Kuru Fasulye", "Pirinç Pilavı" },
                    { 24, "Fırında Köfte", "Yayla Çorbası", 1150, new DateOnly(2026, 12, 24), "Revani", "Sebze Graten", "Patates Püresi" },
                    { 25, "Fırın Tavuk", "Tarhana Çorbası", 1010, new DateOnly(2026, 12, 25), "Ayran", "Mantar Sote", "Şehriyeli Pilav" },
                    { 26, "Etli Nohut", "Sebze Çorbası", 1080, new DateOnly(2026, 12, 28), "Cacık", "Zeytinyağlı Nohut", "Pirinç Pilavı" },
                    { 27, "Tavuk Şiş", "Mercimek Çorbası", 1090, new DateOnly(2026, 12, 29), "Kemalpaşa Tatlısı", "Sebzeli Bulgur", "Bulgur Pilavı" },
                    { 28, "İzmir Köfte", "Şehriye Çorbası", 1060, new DateOnly(2026, 12, 30), "Mevsim Meyvesi", "Zeytinyağlı Pırasa", "Pirinç Pilavı" },
                    { 29, "Karnıyarık", "Ezogelin Çorbası", 1000, new DateOnly(2026, 12, 31), "Yoğurt", "İmam Bayıldı", "Pirinç Pilavı" },
                    { 30, "Tavuk Döner", "Yayla Çorbası", 1170, new DateOnly(2027, 1, 4), "Supangle", "Sebzeli Makarna", "Bulgur Pilavı" },
                    { 31, "Etli Bezelye", "Domates Çorbası", 990, new DateOnly(2027, 1, 5), "Ayran", "Zeytinyağlı Bezelye", "Pirinç Pilavı" },
                    { 32, "Fırında Makarna", "Tarhana Çorbası", 1110, new DateOnly(2027, 1, 6), "Puding", "Peynirli Makarna", "Mevsim Salata" },
                    { 33, "Tas Kebabı", "Mercimek Çorbası", 1070, new DateOnly(2027, 1, 7), "Mevsim Meyvesi", "Ispanaklı Börek", "Bulgur Pilavı" },
                    { 34, "Tavuk Haşlama", "Sebze Çorbası", 980, new DateOnly(2027, 1, 8), "Kazandibi", "Sebzeli Pilav", "Pirinç Pilavı" },
                    { 35, "Kadınbudu Köfte", "Ezogelin Çorbası", 1140, new DateOnly(2027, 1, 11), "Cacık", "Mücver", "Patates Püresi" },
                    { 36, "Etli Kuru Fasulye", "Yayla Çorbası", 1120, new DateOnly(2027, 1, 12), "Turşu", "Zeytinyağlı Kuru Fasulye", "Pirinç Pilavı" },
                    { 37, "Tavuk Pirzola", "Şehriye Çorbası", 1160, new DateOnly(2027, 1, 13), "Şekerpare", "Mantarlı Makarna", "Bulgur Pilavı" },
                    { 38, "Etli Taze Fasulye", "Domates Çorbası", 960, new DateOnly(2027, 1, 14), "Yoğurt", "Zeytinyağlı Taze Fasulye", "Pirinç Pilavı" },
                    { 39, "Hasanpaşa Köfte", "Mercimek Çorbası", 1100, new DateOnly(2027, 1, 15), "Mevsim Meyvesi", "Patlıcan Musakka", "Şehriyeli Pilav" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_YemekMenuleri_Tarih",
                table: "YemekMenuleri",
                column: "Tarih",
                unique: true);
        }
    }
}
