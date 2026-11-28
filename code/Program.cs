using Koi.Web.Components;
using Koi.Web.Data;
using Koi.Web.Services;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Thiếu cấu hình ConnectionStrings:DefaultConnection.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddIdentity<IdentityUser<Guid>, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "Koi.Admin";
    options.LoginPath = "/admin/dang-nhap";
    options.AccessDeniedPath = "/admin/tu-choi";
});
builder.Services.AddAuthorization();
builder.Services.AddScoped<StoreService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<DrinkService>();
builder.Services.AddProblemDetails();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await DatabaseInitializer.InitializeAsync(app.Services, app.Configuration);
}
else
{
    app.UseExceptionHandler();
}

app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/admin"))
        context.Response.Headers.CacheControl = "no-store";

    await next(context);
});
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.MapPost("/admin/dang-xuat", async (HttpContext context, IAntiforgery antiforgery,
    SignInManager<IdentityUser<Guid>> signIn) =>
{
    if (!await antiforgery.IsRequestValidAsync(context))
        return Results.BadRequest();

    await signIn.SignOutAsync();
    return Results.LocalRedirect("/admin/dang-nhap");
}).RequireAuthorization(new AuthorizeAttribute { Roles = DatabaseInitializer.AdminRole });

app.Run();
