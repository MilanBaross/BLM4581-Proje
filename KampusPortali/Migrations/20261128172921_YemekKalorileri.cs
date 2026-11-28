using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KampusPortali.Migrations
{
    /// <inheritdoc />
    public partial class YemekKalorileri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnaYemekKalori",
                table: "YemekMenuleri",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CorbaKalori",
                table: "YemekMenuleri",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TatliKalori",
                table: "YemekMenuleri",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "YanYemekKalori",
                table: "YemekMenuleri",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnaYemekKalori",
                table: "YemekMenuleri");

            migrationBuilder.DropColumn(
                name: "CorbaKalori",
                table: "YemekMenuleri");

            migrationBuilder.DropColumn(
                name: "TatliKalori",
                table: "YemekMenuleri");

            migrationBuilder.DropColumn(
                name: "YanYemekKalori",
                table: "YemekMenuleri");
        }
    }
}
