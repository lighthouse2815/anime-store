using System.Data;
using AnimeStore.Api.Data;
using AnimeStore.Api.Identity;
using Koi.Web.Data;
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
    private readonly SqliteConnection _drinksConnection = new("DataSource=:memory:");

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

            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
            services.RemoveAll<ApplicationDbContext>();

            if (_drinksConnection.State != ConnectionState.Open)
            {
                _drinksConnection.Open();
            }

            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(_drinksConnection));
        });
    }

    public async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AnimeStoreDbContext>();

        await db.Database.EnsureCreatedAsync();
        await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.EnsureCreatedAsync();
        await Services.SeedIdentityAsync(Services.GetRequiredService<IConfiguration>());
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _connection.DisposeAsync();
        await _drinksConnection.DisposeAsync();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
            _drinksConnection.Dispose();
        }
    }
}
