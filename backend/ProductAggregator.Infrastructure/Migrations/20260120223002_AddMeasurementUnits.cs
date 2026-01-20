using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductAggregator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMeasurementUnits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Prices",
                newName: "PricingType");

            migrationBuilder.RenameColumn(
                name: "PriceMultiplier",
                table: "Prices",
                newName: "DiscountMultiplier");

            migrationBuilder.RenameColumn(
                name: "Amount",
                table: "Prices",
                newName: "BaseAmount");

            migrationBuilder.AddColumn<int>(
                name: "PriceType",
                table: "Prices",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "UnitPrice",
                table: "Prices",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "MeasurementUnits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Unit = table.Column<string>(type: "text", nullable: false),
                    BaseUnit = table.Column<string>(type: "text", nullable: false),
                    ConversionFactor = table.Column<decimal>(type: "numeric(18,10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeasurementUnits", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "MeasurementUnits",
                columns: new[] { "Id", "BaseUnit", "ConversionFactor", "Unit" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), "kg", 0.001m, "g" },
                    { new Guid("10000000-0000-0000-0000-000000000002"), "kg", 0.000001m, "mg" },
                    { new Guid("10000000-0000-0000-0000-000000000003"), "kg", 1000m, "t" },
                    { new Guid("10000000-0000-0000-0000-000000000004"), "kg", 1m, "kg" },
                    { new Guid("20000000-0000-0000-0000-000000000001"), "l", 0.001m, "ml" },
                    { new Guid("20000000-0000-0000-0000-000000000002"), "l", 1m, "l" },
                    { new Guid("20000000-0000-0000-0000-000000000003"), "l", 0.1m, "dl" },
                    { new Guid("20000000-0000-0000-0000-000000000004"), "l", 0.01m, "cl" },
                    { new Guid("30000000-0000-0000-0000-000000000001"), "tk", 1m, "tk" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MeasurementUnits_Unit_BaseUnit",
                table: "MeasurementUnits",
                columns: new[] { "Unit", "BaseUnit" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MeasurementUnits");

            migrationBuilder.DropColumn(
                name: "PriceType",
                table: "Prices");

            migrationBuilder.DropColumn(
                name: "UnitPrice",
                table: "Prices");

            migrationBuilder.RenameColumn(
                name: "PricingType",
                table: "Prices",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "DiscountMultiplier",
                table: "Prices",
                newName: "PriceMultiplier");

            migrationBuilder.RenameColumn(
                name: "BaseAmount",
                table: "Prices",
                newName: "Amount");
        }
    }
}
