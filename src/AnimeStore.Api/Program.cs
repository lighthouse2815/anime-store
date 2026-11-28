using System.Text;
using AnimeStore.Api.Services;
using AnimeStore.Api.Data;
using AnimeStore.Api.Filters;
using AnimeStore.Api.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using AnimeStore.Api.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<TokenStore>();
builder.Services.AddScoped(sp => new ApiSettings(sp.GetRequiredService<NavigationManager>().BaseUri));
builder.Services.AddScoped(sp =>
{
    var handler = new AuthHeaderHandler(sp.GetRequiredService<TokenStore>())
    {
        InnerHandler = new HttpClientHandler(),
    };
    return new HttpClient(handler)
    {
        BaseAddress = new Uri(sp.GetRequiredService<NavigationManager>().BaseUri),
        Timeout = TimeSpan.FromSeconds(30),
    };
});
builder.Services.AddScoped<IStoreApiClient, StoreApiClient>();
builder.Services.AddScoped<IAuthApiClient, AuthApiClient>();
builder.Services.AddScoped<IAdminApiClient, AdminApiClient>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<AuthService>());
builder.Services.AddScoped<CartService>();

builder.Services.AddControllersWithViews(options => options.Filters.Add(new AppExceptionFilter()));
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<ImageUploadService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddSingleton<JwtTokenService>();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Thiếu cấu hình Jwt:Key.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "AnimeStore.Api",
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "AnimeStore.Web",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = "name",
            RoleClaimType = "role",
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole(IdentitySeeder.AdminRole));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    try
    {
        await app.Services.ApplyMigrationsAsync();
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(
            ex,
            "Không thể áp dụng migration. Hãy chắc chắn PostgreSQL đang chạy (docker compose up -d).");
    }
}

try
{
    await app.Services.SeedIdentityAsync(app.Configuration);
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "Không thể tạo tài khoản mặc định. Hãy kiểm tra kết nối database.");
}

app.UseExceptionHandler();
app.UseCors();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AllowAnonymous();

app.MapControllers();

app.Run();

public partial class Program;
