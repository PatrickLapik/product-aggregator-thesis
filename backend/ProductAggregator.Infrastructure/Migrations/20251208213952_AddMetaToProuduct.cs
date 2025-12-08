using Microsoft.EntityFrameworkCore.Migrations;
using ProductAggregator.Infrastructure.Data.Entities;

#nullable disable

namespace ProductAggregator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMetaToProuduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<ProductMetaEf>(
                name: "Meta",
                table: "Products",
                type: "jsonb",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Meta",
                table: "Products");
        }
    }
}
