using System.Data;
using AnimeStore.Infrastructure;
using AnimeStore.Infrastructure.Data;
using AnimeStore.Infrastructure.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AnimeStore.Api.Tests;

/// <summary>
/// Dựng API thật nhưng thay PostgreSQL bằng SQLite in-memory để test được
/// mà không cần Docker/PostgreSQL.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AnimeStoreDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AnimeStoreDbContext>>();
            services.RemoveAll<AnimeStoreDbContext>();

            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            var options = new DbContextOptionsBuilder<AnimeStoreDbContext>()
                .UseSqlite(_connection)
                .Options;

            services.AddScoped<AnimeStoreDbContext>(_ => new TestAnimeStoreDbContext(options));
        });
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AnimeStoreDbContext>();

        await db.Database.EnsureCreatedAsync();
        await Services.SeedIdentityAsync(Services.GetRequiredService<IConfiguration>());
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _connection.DisposeAsync();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
