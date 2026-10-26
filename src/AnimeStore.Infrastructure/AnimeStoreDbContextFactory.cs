using AnimeStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AnimeStore.Infrastructure;

/// <summary>
/// Giúp chạy các lệnh EF Core (migrations) mà không cần khởi động API.
/// </summary>
public class AnimeStoreDbContextFactory : IDesignTimeDbContextFactory<AnimeStoreDbContext>
{
    public AnimeStoreDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=anime_store;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<AnimeStoreDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new AnimeStoreDbContext(options);
    }
}
