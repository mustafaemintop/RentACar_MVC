using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentACar.Migrations.CarRental
{
    /// <inheritdoc />
    public partial class EnglishSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FuelTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Petrol");

            migrationBuilder.UpdateData(
                table: "FuelTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Diesel");

            migrationBuilder.UpdateData(
                table: "FuelTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Hybrid");

            migrationBuilder.UpdateData(
                table: "FuelTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Electric");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Adapazarı Branch");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Kadıköy Branch");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Çankaya Branch");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FuelTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Benzin");

            migrationBuilder.UpdateData(
                table: "FuelTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Dizel");

            migrationBuilder.UpdateData(
                table: "FuelTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Hibrit");

            migrationBuilder.UpdateData(
                table: "FuelTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "Name",
                value: "Elektrik");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Adapazarı Şubesi");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Kadıköy Şubesi");

            migrationBuilder.UpdateData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Çankaya Şubesi");
        }
    }
}
