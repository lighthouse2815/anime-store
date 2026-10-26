using AnimeStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AnimeStore.Api.Tests;

/// <summary>
/// DbContext dùng riêng cho test SQLite: chuyển DateTimeOffset sang số nguyên
/// để SQLite có thể sắp xếp (PostgreSQL vẫn dùng kiểu gốc).
/// </summary>
public class TestAnimeStoreDbContext(DbContextOptions<AnimeStoreDbContext> options)
    : AnimeStoreDbContext(options)
{
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder
            .Properties<DateTimeOffset>()
            .HaveConversion<DateTimeOffsetToBinaryConverter>();
    }
}
