using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Koi.Web.Data.Migrations
{
    public partial class ArchiveUnusedContent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema("content_archive");

            migrationBuilder.RenameTable(name: "NewsArticles", schema: "public", newSchema: "content_archive");
            migrationBuilder.RenameTable(name: "Menus", schema: "public", newSchema: "content_archive");
            migrationBuilder.RenameTable(name: "FeaturedDrinks", schema: "public", newSchema: "content_archive");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(name: "NewsArticles", schema: "content_archive", newSchema: "public");
            migrationBuilder.RenameTable(name: "Menus", schema: "content_archive", newSchema: "public");
            migrationBuilder.RenameTable(name: "FeaturedDrinks", schema: "content_archive", newSchema: "public");
        }
    }
}
