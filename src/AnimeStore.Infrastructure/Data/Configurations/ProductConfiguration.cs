using AnimeStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnimeStore.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Slug).HasMaxLength(220).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(4000);
        builder.Property(p => p.Series).HasMaxLength(150);
        builder.Property(p => p.ImageUrl).HasMaxLength(500);
        builder.Property(p => p.Price).HasPrecision(12, 2);
        builder.Property(p => p.OriginalPrice).HasPrecision(12, 2);
        builder.Property(p => p.Rating).HasDefaultValue(0);

        builder.HasIndex(p => p.Slug).IsUnique();
        builder.HasIndex(p => new { p.CategoryId, p.IsActive });

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Product
            {
                Id = 1,
                Name = "Figure Gojo Satoru - Hidden Inventory",
                Slug = "figure-gojo-satoru-hidden-inventory",
                Description = "Figure tỉ lệ 1/7 tái hiện Gojo Satoru thời trung học trong arc Hidden Inventory. Chi tiết kính râm, áo khoác và hiệu ứng ánh sáng xanh được chăm chút tỉ mỉ.",
                Price = 2_450_000m,
                OriginalPrice = 2_890_000m,
                Stock = 12,
                ImageUrl = "/images/products/gojo.svg",
                Series = "Jujutsu Kaisen",
                Rating = 4.9,
                IsFeatured = true,
                CategoryId = 1,
                CreatedAt = new DateTimeOffset(2026, 1, 5, 0, 0, 0, TimeSpan.Zero),
            },
            new Product
            {
                Id = 2,
                Name = "Figure Nezuko Kamado - Demon Form",
                Slug = "figure-nezuko-kamado-demon-form",
                Description = "Nezuko trong hình dạng quỷ với hiệu ứng hoa anh đào và làn khói hồng đặc trưng. Cao 24 cm, kèm đế trưng bày.",
                Price = 1_890_000m,
                Stock = 8,
                ImageUrl = "/images/products/nezuko.svg",
                Series = "Demon Slayer",
                Rating = 4.7,
                IsFeatured = true,
                CategoryId = 1,
                CreatedAt = new DateTimeOffset(2026, 1, 8, 0, 0, 0, TimeSpan.Zero),
            },
            new Product
            {
                Id = 3,
                Name = "Manga One Piece - Tập 1 (Tái bản)",
                Slug = "manga-one-piece-tap-1-tai-ban",
                Description = "Khởi đầu hành trình của Luffy và băng Mũ Rơm. Bản tái bản tiếng Việt, bìa mềm, 208 trang.",
                Price = 45_000m,
                Stock = 120,
                ImageUrl = "/images/products/one-piece.svg",
                Series = "One Piece",
                Rating = 4.8,
                IsFeatured = true,
                CategoryId = 2,
                CreatedAt = new DateTimeOffset(2026, 1, 12, 0, 0, 0, TimeSpan.Zero),
            },
            new Product
            {
                Id = 4,
                Name = "Light Novel Your Name",
                Slug = "light-novel-your-name",
                Description = "Tiểu thuyết chuyển thể từ siêu phẩm điện ảnh Your Name của Shinkai Makoto. Bản dịch tiếng Việt, bìa cứng.",
                Price = 165_000m,
                Stock = 35,
                ImageUrl = "/images/products/your-name.svg",
                Series = "Your Name",
                Rating = 4.9,
                IsFeatured = true,
                CategoryId = 2,
                CreatedAt = new DateTimeOffset(2026, 1, 15, 0, 0, 0, TimeSpan.Zero),
            },
            new Product
            {
                Id = 5,
                Name = "Móc khóa Acrylic Chill Guy",
                Slug = "moc-khoa-acrylic-chill-guy",
                Description = "Móc khóa acrylic hai mặt, kích thước 6 cm, kèm khóa kim loại chắc chắn. Phù hợp treo balo hoặc chìa khóa.",
                Price = 59_000m,
                Stock = 200,
                ImageUrl = "/images/products/chill-guy.svg",
                Series = "Chill Guy",
                Rating = 4.5,
                CategoryId = 3,
                CreatedAt = new DateTimeOffset(2026, 1, 18, 0, 0, 0, TimeSpan.Zero),
            },
            new Product
            {
                Id = 6,
                Name = "Standee Acrylic Frieren",
                Slug = "standee-acrylic-frieren",
                Description = "Standee acrylic cao 15 cm in hình Frieren và Himmel, kèm đế trong suốt. Bề mặt chống xước nhẹ.",
                Price = 129_000m,
                Stock = 64,
                ImageUrl = "/images/products/frieren.svg",
                Series = "Frieren",
                Rating = 4.8,
                CategoryId = 3,
                CreatedAt = new DateTimeOffset(2026, 1, 20, 0, 0, 0, TimeSpan.Zero),
            },
            new Product
            {
                Id = 7,
                Name = "Gunpla HG 1/144 RX-78-2 Gundam",
                Slug = "gunpla-hg-rx-78-2-gundam",
                Description = "Mô hình lắp ráp High Grade tỉ lệ 1/144, khớp cử động linh hoạt, không cần keo. Phù hợp cả người mới.",
                Price = 420_000m,
                OriginalPrice = 480_000m,
                Stock = 26,
                ImageUrl = "/images/products/gundam.svg",
                Series = "Mobile Suit Gundam",
                Rating = 4.6,
                IsFeatured = true,
                CategoryId = 4,
                CreatedAt = new DateTimeOffset(2026, 1, 22, 0, 0, 0, TimeSpan.Zero),
            },
            new Product
            {
                Id = 8,
                Name = "Áo thun Oversize Totoro",
                Slug = "ao-thun-oversize-totoro",
                Description = "Áo thun cotton 100%, form oversize unisex, in hình Totoro và bầu trời đêm. Có size M, L, XL.",
                Price = 249_000m,
                Stock = 48,
                ImageUrl = "/images/products/totoro.svg",
                Series = "My Neighbor Totoro",
                Rating = 4.4,
                CategoryId = 3,
                CreatedAt = new DateTimeOffset(2026, 1, 25, 0, 0, 0, TimeSpan.Zero),
            },
            new Product
            {
                Id = 9,
                Name = "Figure Rem - Maid Outfit",
                Slug = "figure-rem-maid-outfit",
                Description = "Figure Rem trong bộ đồ hầu gái quen thuộc, tỉ lệ 1/7, cao 23 cm. Đế trưng bày hình hoa băng.",
                Price = 2_150_000m,
                Stock = 6,
                ImageUrl = "/images/products/rem.svg",
                Series = "Re:Zero",
                Rating = 4.8,
                CategoryId = 1,
                CreatedAt = new DateTimeOffset(2026, 1, 28, 0, 0, 0, TimeSpan.Zero),
            },
            new Product
            {
                Id = 10,
                Name = "Manga Chainsaw Man - Tập 1",
                Slug = "manga-chainsaw-man-tap-1",
                Description = "Tập đầu tiên của Chainsaw Man, bản tiếng Việt. Câu chuyện về Denji và chú quỷ cưa máy Pochita.",
                Price = 55_000m,
                Stock = 90,
                ImageUrl = "/images/products/chainsaw-man.svg",
                Series = "Chainsaw Man",
                Rating = 4.7,
                CategoryId = 2,
                CreatedAt = new DateTimeOffset(2026, 2, 1, 0, 0, 0, TimeSpan.Zero),
            });
    }
}
