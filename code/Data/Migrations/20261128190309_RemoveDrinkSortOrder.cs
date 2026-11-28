using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Koi.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDrinkSortOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Drinks_CategoryId_SortOrder",
                table: "Drinks");

            migrationBuilder.DropColumn(
                name: "SortOrder",
                table: "Drinks");

            migrationBuilder.CreateIndex(
                name: "IX_Drinks_CategoryId",
                table: "Drinks",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Drinks_CategoryId",
                table: "Drinks");

            migrationBuilder.AddColumn<int>(
                name: "SortOrder",
                table: "Drinks",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Drinks_CategoryId_SortOrder",
                table: "Drinks",
                columns: new[] { "CategoryId", "SortOrder" });
        }
    }
}
