using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductAggregator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPreseededVendors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Vendors",
                columns: new[] { "Id", "LogoUrl", "Name", "WebsiteUrl" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111100"), "/vendors/rimi-logo.svg", "rimi", "https://www.rimi.ee" },
                    { new Guid("22222222-2222-2222-2222-222222222100"), "/vendors/selver-logo.svg", "selver", "https://www.selver.ee" },
                    { new Guid("33333333-3333-3333-3333-333333332100"), "/vendors/prisma-logo.svg", "prisma", "https://www.prismamarket.ee" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Vendors",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111100"));

            migrationBuilder.DeleteData(
                table: "Vendors",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222100"));

            migrationBuilder.DeleteData(
                table: "Vendors",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333332100"));
        }
    }
}
