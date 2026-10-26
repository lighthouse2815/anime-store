using AnimeStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AnimeStore.Infrastructure.Data;

public class AnimeStoreDbContext(DbContextOptions<AnimeStoreDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AnimeStoreDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
