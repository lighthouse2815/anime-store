using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnimeStore.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleCatalogProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                INSERT INTO products (
                    "Name", "Slug", "Description", "Price", "OriginalPrice", "Stock",
                    "ImageUrl", "Series", "Rating", "IsFeatured", "IsActive", "CreatedAt", "CategoryId"
                )
                SELECT sample.name, sample.slug, sample.description, sample.price, sample.original_price, sample.stock,
                       sample.image_url, sample.series, sample.rating, sample.is_featured, TRUE,
                       sample.created_at, category."Id"
                FROM (VALUES
                    ('Nendoroid Gojo Satoru - Đồng phục học viện', 'nendoroid-gojo-satoru-dong-phuc-hoc-vien',
                     'Figure chibi cao 10 cm, kèm hai biểu cảm và phụ kiện kính râm.',
                     1290000, 1490000, 14, '/images/products/gojo.svg', 'Jujutsu Kaisen', 4.8, TRUE,
                     TIMESTAMPTZ '2026-02-03 00:00:00+00', 'figure-mo-hinh'),
                    ('Figure Nezuko Kamado - Chibi', 'figure-nezuko-kamado-chibi',
                     'Nezuko dáng chibi cao 9 cm, kèm đế nhỏ để trưng trên bàn.',
                     390000, NULL, 0, '/images/products/nezuko.svg', 'Demon Slayer', 4.6, FALSE,
                     TIMESTAMPTZ '2026-02-04 00:00:00+00', 'figure-mo-hinh'),
                    ('Figure Frieren - Pháp sư du hành', 'figure-frieren-phap-su-du-hanh',
                     'Figure Frieren cầm trượng, cao 21 cm và có đế trưng bày.',
                     1790000, 1990000, 8, '/images/products/frieren.svg', 'Frieren', 4.9, TRUE,
                     TIMESTAMPTZ '2026-02-05 00:00:00+00', 'figure-mo-hinh'),
                    ('Manga One Piece - Tập 2 (Tái bản)', 'manga-one-piece-tap-2-tai-ban',
                     'Tập 2 bản tiếng Việt, tiếp nối hành trình của Luffy và Zoro.',
                     45000, NULL, 85, '/images/products/one-piece.svg', 'One Piece', 4.8, FALSE,
                     TIMESTAMPTZ '2026-02-06 00:00:00+00', 'manga-light-novel'),
                    ('Manga Chainsaw Man - Tập 2', 'manga-chainsaw-man-tap-2',
                     'Tập 2 bản tiếng Việt, theo chân Denji trong đội săn quỷ.',
                     55000, NULL, 60, '/images/products/chainsaw-man.svg', 'Chainsaw Man', 4.7, FALSE,
                     TIMESTAMPTZ '2026-02-07 00:00:00+00', 'manga-light-novel'),
                    ('Manga Frieren - Tập 1', 'manga-frieren-tap-1',
                     'Tập mở đầu hành trình của Frieren sau khi nhóm anh hùng giải tán.',
                     65000, 75000, 48, '/images/products/frieren.svg', 'Frieren', 4.9, TRUE,
                     TIMESTAMPTZ '2026-02-08 00:00:00+00', 'manga-light-novel'),
                    ('Túi tote Totoro', 'tui-tote-totoro',
                     'Túi canvas có quai đeo vai, vừa sách khổ A4 và có ngăn nhỏ bên trong.',
                     159000, NULL, 34, '/images/products/totoro.svg', 'My Neighbor Totoro', 4.5, FALSE,
                     TIMESTAMPTZ '2026-02-09 00:00:00+00', 'phu-kien'),
                    ('Móc khóa acrylic Nezuko', 'moc-khoa-acrylic-nezuko',
                     'Móc khóa acrylic in hai mặt, cao 6 cm và có khoen kim loại.',
                     69000, 89000, 70, '/images/products/nezuko.svg', 'Demon Slayer', 4.6, FALSE,
                     TIMESTAMPTZ '2026-02-10 00:00:00+00', 'phu-kien'),
                    ('Standee acrylic Gojo Satoru', 'standee-acrylic-gojo-satoru',
                     'Standee Gojo cao 15 cm, kèm chân đế tháo rời.',
                     139000, NULL, 0, '/images/products/gojo.svg', 'Jujutsu Kaisen', 4.7, FALSE,
                     TIMESTAMPTZ '2026-02-11 00:00:00+00', 'phu-kien'),
                    ('Gunpla EG 1/144 RX-78-2 Gundam', 'gunpla-eg-rx-78-2-gundam',
                     'Bộ Entry Grade dùng khớp bấm, phù hợp cho lần đầu lắp Gunpla.',
                     249000, NULL, 32, '/images/products/gundam.svg', 'Mobile Suit Gundam', 4.6, FALSE,
                     TIMESTAMPTZ '2026-02-12 00:00:00+00', 'mo-hinh-lap-rap'),
                    ('Gunpla RG 1/144 RX-78-2 Gundam Ver. 2.0', 'gunpla-rg-rx-78-2-gundam-ver-2-0',
                     'Bộ Real Grade có khung trong, nhiều khớp linh hoạt và đề can chi tiết.',
                     890000, 990000, 18, '/images/products/gundam.svg', 'Mobile Suit Gundam', 4.9, TRUE,
                     TIMESTAMPTZ '2026-02-13 00:00:00+00', 'mo-hinh-lap-rap'),
                    ('Gunpla MG 1/100 RX-78-2 Gundam Ver. 3.0', 'gunpla-mg-rx-78-2-gundam-ver-3-0',
                     'Bộ Master Grade tỉ lệ 1/100, có các mảng giáp tách màu và khớp tay linh hoạt.',
                     1450000, NULL, 5, '/images/products/gundam.svg', 'Mobile Suit Gundam', 4.8, FALSE,
                     TIMESTAMPTZ '2026-02-14 00:00:00+00', 'mo-hinh-lap-rap')
                ) AS sample(name, slug, description, price, original_price, stock,
                            image_url, series, rating, is_featured, created_at, category_slug)
                JOIN categories AS category ON category."Slug" = sample.category_slug
                ON CONFLICT ("Slug") DO NOTHING;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Giữ sản phẩm vì cửa hàng có thể đã cập nhật chúng hoặc thêm vào đơn hàng.
        }
    }
}
