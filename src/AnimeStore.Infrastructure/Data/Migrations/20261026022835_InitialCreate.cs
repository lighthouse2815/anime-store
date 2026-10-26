using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AnimeStore.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Slug = table.Column<string>(type: "character varying(140)", maxLength: 140, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "character varying(220)", maxLength: 220, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    Price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    OriginalPrice = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                    Stock = table.Column<int>(type: "integer", nullable: false),
                    ImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Series = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Rating = table.Column<double>(type: "double precision", nullable: false, defaultValue: 0.0),
                    IsFeatured = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_products_categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "Id", "Description", "DisplayOrder", "Name", "Slug" },
                values: new object[,]
                {
                    { 1, "Figure, mô hình PVC, resin và statue chính hãng từ các bộ anime nổi tiếng.", 1, "Figure & Mô hình", "figure-mo-hinh" },
                    { 2, "Truyện tranh và light novel tiếng Việt, tiếng Anh, tiếng Nhật.", 2, "Manga & Light Novel", "manga-light-novel" },
                    { 3, "Móc khóa, standee, áo thun, túi tote và nhiều phụ kiện anime khác.", 3, "Phụ kiện", "phu-kien" },
                    { 4, "Gunpla, mô hình lắp ráp và dụng cụ dành cho người mới bắt đầu.", 4, "Mô hình lắp ráp", "mo-hinh-lap-rap" }
                });

            migrationBuilder.InsertData(
                table: "products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "ImageUrl", "IsActive", "IsFeatured", "Name", "OriginalPrice", "Price", "Rating", "Series", "Slug", "Stock" },
                values: new object[,]
                {
                    { 1, 1, new DateTimeOffset(new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Figure tỉ lệ 1/7 tái hiện Gojo Satoru thời trung học trong arc Hidden Inventory. Chi tiết kính râm, áo khoác và hiệu ứng ánh sáng xanh được chăm chút tỉ mỉ.", "/images/products/gojo.svg", true, true, "Figure Gojo Satoru - Hidden Inventory", 2890000m, 2450000m, 4.9000000000000004, "Jujutsu Kaisen", "figure-gojo-satoru-hidden-inventory", 12 },
                    { 2, 1, new DateTimeOffset(new DateTime(2026, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Nezuko trong hình dạng quỷ với hiệu ứng hoa anh đào và làn khói hồng đặc trưng. Cao 24 cm, kèm đế trưng bày.", "/images/products/nezuko.svg", true, true, "Figure Nezuko Kamado - Demon Form", null, 1890000m, 4.7000000000000002, "Demon Slayer", "figure-nezuko-kamado-demon-form", 8 },
                    { 3, 2, new DateTimeOffset(new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Khởi đầu hành trình của Luffy và băng Mũ Rơm. Bản tái bản tiếng Việt, bìa mềm, 208 trang.", "/images/products/one-piece.svg", true, true, "Manga One Piece - Tập 1 (Tái bản)", null, 45000m, 4.7999999999999998, "One Piece", "manga-one-piece-tap-1-tai-ban", 120 },
                    { 4, 2, new DateTimeOffset(new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tiểu thuyết chuyển thể từ siêu phẩm điện ảnh Your Name của Shinkai Makoto. Bản dịch tiếng Việt, bìa cứng.", "/images/products/your-name.svg", true, true, "Light Novel Your Name", null, 165000m, 4.9000000000000004, "Your Name", "light-novel-your-name", 35 },
                    { 5, 3, new DateTimeOffset(new DateTime(2026, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Móc khóa acrylic hai mặt, kích thước 6 cm, kèm khóa kim loại chắc chắn. Phù hợp treo balo hoặc chìa khóa.", "/images/products/chill-guy.svg", true, false, "Móc khóa Acrylic Chill Guy", null, 59000m, 4.5, "Chill Guy", "moc-khoa-acrylic-chill-guy", 200 },
                    { 6, 3, new DateTimeOffset(new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Standee acrylic cao 15 cm in hình Frieren và Himmel, kèm đế trong suốt. Bề mặt chống xước nhẹ.", "/images/products/frieren.svg", true, false, "Standee Acrylic Frieren", null, 129000m, 4.7999999999999998, "Frieren", "standee-acrylic-frieren", 64 },
                    { 7, 4, new DateTimeOffset(new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Mô hình lắp ráp High Grade tỉ lệ 1/144, khớp cử động linh hoạt, không cần keo. Phù hợp cả người mới.", "/images/products/gundam.svg", true, true, "Gunpla HG 1/144 RX-78-2 Gundam", 480000m, 420000m, 4.5999999999999996, "Mobile Suit Gundam", "gunpla-hg-rx-78-2-gundam", 26 },
                    { 8, 3, new DateTimeOffset(new DateTime(2026, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Áo thun cotton 100%, form oversize unisex, in hình Totoro và bầu trời đêm. Có size M, L, XL.", "/images/products/totoro.svg", true, false, "Áo thun Oversize Totoro", null, 249000m, 4.4000000000000004, "My Neighbor Totoro", "ao-thun-oversize-totoro", 48 },
                    { 9, 1, new DateTimeOffset(new DateTime(2026, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Figure Rem trong bộ đồ hầu gái quen thuộc, tỉ lệ 1/7, cao 23 cm. Đế trưng bày hình hoa băng.", "/images/products/rem.svg", true, false, "Figure Rem - Maid Outfit", null, 2150000m, 4.7999999999999998, "Re:Zero", "figure-rem-maid-outfit", 6 },
                    { 10, 2, new DateTimeOffset(new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tập đầu tiên của Chainsaw Man, bản tiếng Việt. Câu chuyện về Denji và chú quỷ cưa máy Pochita.", "/images/products/chainsaw-man.svg", true, false, "Manga Chainsaw Man - Tập 1", null, 55000m, 4.7000000000000002, "Chainsaw Man", "manga-chainsaw-man-tap-1", 90 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_categories_Slug",
                table: "categories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_products_CategoryId_IsActive",
                table: "products",
                columns: new[] { "CategoryId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_products_Slug",
                table: "products",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "products");

            migrationBuilder.DropTable(
                name: "categories");
        }
    }
}
