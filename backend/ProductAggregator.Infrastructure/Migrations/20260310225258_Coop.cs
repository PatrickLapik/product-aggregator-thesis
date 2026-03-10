using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductAggregator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Coop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Vendors",
                columns: new[] { "Id", "LogoUrl", "Name", "WebsiteUrl" },
                values: new object[] { new Guid("44444444-4444-4444-4444-444444442100"), "/vendors/coop-logo.svg", "coop", "https://coophaapsalu.ee" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Vendors",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444442100"));
        }
    }
}
