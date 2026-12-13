using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedSifarnika : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Drzave",
                columns: new[] { "Id", "Naziv", "Oznaka" },
                values: new object[] { 1, "Srbija", "SRB" });

            migrationBuilder.InsertData(
                table: "JediniceMere",
                columns: new[] { "Id", "Naziv", "Oznaka" },
                values: new object[,]
                {
                    { 1, "Komad", "KOM" },
                    { 2, "Kilogram", "KG" }
                });

            migrationBuilder.InsertData(
                table: "Magacini",
                columns: new[] { "Id", "Naziv", "Oznaka" },
                values: new object[] { 1, "Centralni magacin", "CM" });

            migrationBuilder.InsertData(
                table: "NaciniPlacanja",
                columns: new[] { "Id", "Naziv", "Oznaka" },
                values: new object[,]
                {
                    { 1, "Virman", "VIR" },
                    { 2, "Gotovina", "GOT" }
                });

            migrationBuilder.InsertData(
                table: "PoreskeStope",
                columns: new[] { "Id", "Naziv", "Oznaka", "Procenat" },
                values: new object[,]
                {
                    { 1, "Opsta stopa", "OPS", 20m },
                    { 2, "Posebna stopa", "POS", 10m }
                });

            migrationBuilder.InsertData(
                table: "Valute",
                columns: new[] { "Id", "Naziv", "Oznaka" },
                values: new object[,]
                {
                    { 1, "Srpski dinar", "RSD" },
                    { 2, "Evro", "EUR" }
                });

            migrationBuilder.InsertData(
                table: "VrsteDokumenta",
                columns: new[] { "Id", "Naziv", "Oznaka" },
                values: new object[,]
                {
                    { 1, "Faktura", "FAK" },
                    { 2, "Avansni racun", "AVR" }
                });

            migrationBuilder.InsertData(
                table: "Opstine",
                columns: new[] { "Id", "DrzavaId", "Naziv", "Oznaka" },
                values: new object[,]
                {
                    { 1, 1, "Vracar", "VRA" },
                    { 2, 1, "Novi Beograd", "NBG" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "JediniceMere",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "JediniceMere",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Magacini",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "NaciniPlacanja",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "NaciniPlacanja",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Opstine",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Opstine",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PoreskeStope",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PoreskeStope",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Valute",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Valute",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "VrsteDokumenta",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VrsteDokumenta",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Drzave",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
