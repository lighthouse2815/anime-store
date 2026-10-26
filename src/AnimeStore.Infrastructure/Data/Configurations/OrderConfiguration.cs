using AnimeStore.Domain.Entities;
using AnimeStore.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnimeStore.Infrastructure.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Code).HasMaxLength(30).IsRequired();
        builder.Property(o => o.CustomerName).HasMaxLength(120).IsRequired();
        builder.Property(o => o.Phone).HasMaxLength(20).IsRequired();
        builder.Property(o => o.Email).HasMaxLength(200);
        builder.Property(o => o.Address).HasMaxLength(300).IsRequired();
        builder.Property(o => o.Note).HasMaxLength(500);
        builder.Property(o => o.Total).HasPrecision(12, 2);

        builder.HasIndex(o => o.Code).IsUnique();
        builder.HasIndex(o => o.CreatedAt);
        builder.HasIndex(o => o.UserId);

        builder.HasOne<ApplicationUser>()
            .WithMany(user => user.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(o => o.Items)
            .WithOne(i => i.Order)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
