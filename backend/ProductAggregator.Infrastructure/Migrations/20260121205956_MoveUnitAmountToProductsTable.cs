using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductAggregator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MoveUnitAmountToProductsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UnitAmounts_Prices_PriceId",
                table: "UnitAmounts");

            migrationBuilder.RenameColumn(
                name: "PriceId",
                table: "UnitAmounts",
                newName: "ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_UnitAmounts_PriceId",
                table: "UnitAmounts",
                newName: "IX_UnitAmounts_ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_UnitAmounts_Products_ProductId",
                table: "UnitAmounts",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UnitAmounts_Products_ProductId",
                table: "UnitAmounts");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "UnitAmounts",
                newName: "PriceId");

            migrationBuilder.RenameIndex(
                name: "IX_UnitAmounts_ProductId",
                table: "UnitAmounts",
                newName: "IX_UnitAmounts_PriceId");

            migrationBuilder.AddForeignKey(
                name: "FK_UnitAmounts_Prices_PriceId",
                table: "UnitAmounts",
                column: "PriceId",
                principalTable: "Prices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
