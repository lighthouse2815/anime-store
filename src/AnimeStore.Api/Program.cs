using AnimeStore.Api.Endpoints;
using AnimeStore.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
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

app.UseExceptionHandler();
app.UseCors();

app.MapGet("/", () => Results.Redirect("/openapi/v1.json"))
    .ExcludeFromDescription();

app.MapGroup("/api")
    .MapProductEndpoints()
    .MapCategoryEndpoints()
    .MapOrderEndpoints();

app.Run();
