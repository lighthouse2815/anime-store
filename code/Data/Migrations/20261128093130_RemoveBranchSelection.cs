using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Koi.Web.Data.Migrations
{
    public partial class RemoveBranchSelection : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema("branch_archive");

            // Moving the tables preserves their data and the foreign keys for older orders.
            migrationBuilder.RenameTable(name: "StoreCities", schema: "public", newSchema: "branch_archive");
            migrationBuilder.RenameTable(name: "Stores", schema: "public", newSchema: "branch_archive");

            // Existing orders keep their branch details. New orders omit these columns.
            migrationBuilder.AlterColumn<string>(
                name: "StoreAddress",
                table: "Orders",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "StoreName",
                table: "Orders",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(name: "StoreCities", schema: "branch_archive", newSchema: "public");
            migrationBuilder.RenameTable(name: "Stores", schema: "branch_archive", newSchema: "public");

            migrationBuilder.Sql("""
                UPDATE "Orders"
                SET "StoreAddress" = COALESCE("StoreAddress", ''),
                    "StoreName" = COALESCE("StoreName", '')
                WHERE "StoreAddress" IS NULL OR "StoreName" IS NULL;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "StoreAddress",
                table: "Orders",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "StoreName",
                table: "Orders",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true);
        }
    }
}
