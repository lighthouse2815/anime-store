using AnimeStore.Api.Contracts;
using AnimeStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimeStore.Api.Endpoints;

public static class CategoryEndpoints
{
    public static RouteGroupBuilder MapCategoryEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/categories", GetCategories)
            .WithTags("Danh mục")
            .WithName("GetCategories")
            .WithSummary("Lấy danh sách danh mục kèm số lượng sản phẩm");

        return group;
    }

    private static async Task<IResult> GetCategories(
        AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var categories = await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryDto(
                c.Id,
                c.Name,
                c.Slug,
                c.Description,
                c.Products.Count(p => p.IsActive)))
            .ToListAsync(cancellationToken);

        return Results.Ok(categories);
    }
}
