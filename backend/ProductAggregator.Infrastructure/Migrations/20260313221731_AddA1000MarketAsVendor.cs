using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductAggregator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddA1000MarketAsVendor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Vendors",
                columns: new[] { "Id", "LogoUrl", "Name", "WebsiteUrl" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555552100"), "/vendors/a1000-logo.png", "a1000", "https://a1000market.ee" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Vendors",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555552100"));
        }
    }
}
