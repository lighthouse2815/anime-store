using AnimeStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnimeStore.Infrastructure.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name).HasMaxLength(120).IsRequired();
        builder.Property(c => c.Slug).HasMaxLength(140).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(500);

        builder.HasIndex(c => c.Slug).IsUnique();

        builder.HasData(
            new Category
            {
                Id = 1,
                Name = "Figure & Mô hình",
                Slug = "figure-mo-hinh",
                Description = "Figure, mô hình PVC, resin và statue chính hãng từ các bộ anime nổi tiếng.",
                DisplayOrder = 1,
            },
            new Category
            {
                Id = 2,
                Name = "Manga & Light Novel",
                Slug = "manga-light-novel",
                Description = "Truyện tranh và light novel tiếng Việt, tiếng Anh, tiếng Nhật.",
                DisplayOrder = 2,
            },
            new Category
            {
                Id = 3,
                Name = "Phụ kiện",
                Slug = "phu-kien",
                Description = "Móc khóa, standee, áo thun, túi tote và nhiều phụ kiện anime khác.",
                DisplayOrder = 3,
            },
            new Category
            {
                Id = 4,
                Name = "Mô hình lắp ráp",
                Slug = "mo-hinh-lap-rap",
                Description = "Gunpla, mô hình lắp ráp và dụng cụ dành cho người mới bắt đầu.",
                DisplayOrder = 4,
            });
    }
}
