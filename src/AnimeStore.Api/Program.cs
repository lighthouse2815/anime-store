using System.Text;
using AnimeStore.Api.Endpoints;
using AnimeStore.Api.Services;
using AnimeStore.Infrastructure;
using AnimeStore.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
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

app.MapGet("/", () => Results.Redirect("/openapi/v1.json"))
    .ExcludeFromDescription();

app.MapGroup("/api")
    .MapProductEndpoints()
    .MapCategoryEndpoints()
    .MapOrderEndpoints()
    .MapAuthEndpoints();

app.MapGroup("/api/admin")
    .MapAdminProductEndpoints()
    .MapAdminCategoryEndpoints()
    .MapAdminOrderEndpoints()
    .RequireAuthorization("Admin");

app.Run();

public partial class Program;
