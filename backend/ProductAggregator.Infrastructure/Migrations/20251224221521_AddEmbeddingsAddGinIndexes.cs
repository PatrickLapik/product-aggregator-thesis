using Microsoft.EntityFrameworkCore.Migrations;
using Pgvector;

#nullable disable

namespace ProductAggregator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEmbeddingsAddGinIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Vector>(
                name: "Embedding",
                table: "VendorProducts",
                type: "vector(768)",
                nullable: false);

            migrationBuilder.AddColumn<Vector>(
                name: "Embedding",
                table: "Categories",
                type: "vector(768)",
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_VendorProducts_Description",
                table: "VendorProducts",
                column: "Description")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });

            migrationBuilder.CreateIndex(
                name: "IX_VendorProducts_Title",
                table: "VendorProducts",
                column: "Title")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VendorProducts_Description",
                table: "VendorProducts");

            migrationBuilder.DropIndex(
                name: "IX_VendorProducts_Title",
                table: "VendorProducts");

            migrationBuilder.DropIndex(
                name: "IX_Categories_Name",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "Embedding",
                table: "VendorProducts");

            migrationBuilder.DropColumn(
                name: "Embedding",
                table: "Categories");
        }
    }
}
