using AnimeStore.Api.Identity;
using Koi.Web.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AnimeStore.Api.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Không tìm thấy chuỗi kết nối 'DefaultConnection' trong cấu hình.");

        services.AddDbContext<AnimeStoreDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString, postgres =>
                postgres.MigrationsHistoryTable("__EFMigrationsHistory", ApplicationDbContext.Schema)));

        services.AddScoped<Koi.Web.Services.CategoryService>();
        services.AddScoped<Koi.Web.Services.DrinkService>();
        services.AddScoped<Koi.Web.Services.OrderService>();
        services.AddScoped<Koi.Web.Services.StoreService>();
        services.AddScoped<Koi.Web.Services.StoreCityService>();

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.MaxFailedAccessAttempts = 5;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AnimeStoreDbContext>();

        return services;
    }
}
