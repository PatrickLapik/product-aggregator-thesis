using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductAggregator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class makeEANUniqueDatabaseLevel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Products_Ean",
                table: "Products",
                column: "Ean",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_Ean",
                table: "Products");
        }
    }
}
