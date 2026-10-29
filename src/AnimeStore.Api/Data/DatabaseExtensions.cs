using AnimeStore.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AnimeStore.Api.Data;

public static class DatabaseExtensions
{
    /// <summary>
    /// Áp dụng các migration còn thiếu vào database.
    /// </summary>
    public static async Task ApplyMigrationsAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AnimeStoreDbContext>();
        await db.Database.MigrateAsync(cancellationToken);
    }
}
