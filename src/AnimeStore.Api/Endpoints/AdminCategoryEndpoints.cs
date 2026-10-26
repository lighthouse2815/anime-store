using AnimeStore.Api.Contracts;
using AnimeStore.Api.Helpers;
using AnimeStore.Domain.Entities;
using AnimeStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimeStore.Api.Endpoints;

public static class AdminCategoryEndpoints
{
    public static RouteGroupBuilder MapAdminCategoryEndpoints(this RouteGroupBuilder group)
    {
        var categories = group.MapGroup("/categories").WithTags("Quản trị danh mục");

        categories.MapGet("", GetCategories)
            .WithName("AdminGetCategories")
            .WithSummary("Danh sách danh mục cho quản trị");

        categories.MapPost("", CreateCategory)
            .WithName("AdminCreateCategory")
            .WithSummary("Thêm danh mục mới");

        categories.MapPut("/{id:int}", UpdateCategory)
            .WithName("AdminUpdateCategory")
            .WithSummary("Cập nhật danh mục");

        categories.MapDelete("/{id:int}", DeleteCategory)
            .WithName("AdminDeleteCategory")
            .WithSummary("Xoá danh mục khi chưa có sản phẩm");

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
            .Select(c => new AdminCategoryDto(
                c.Id,
                c.Name,
                c.Slug,
                c.Description,
                c.DisplayOrder,
                c.Products.Count))
            .ToListAsync(cancellationToken);

        return Results.Ok(categories);
    }

    private static async Task<IResult> CreateCategory(
        CategoryUpsertRequest request,
        AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var errors = Validate(request);

        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var slug = string.IsNullOrWhiteSpace(request.Slug)
            ? SlugHelper.Generate(request.Name)
            : SlugHelper.Generate(request.Slug);

        if (string.IsNullOrWhiteSpace(slug))
        {
            slug = $"danh-muc-{Guid.NewGuid().ToString("N")[..8]}";
        }

        if (await db.Categories.AnyAsync(c => c.Slug == slug, cancellationToken))
        {
            return Results.Conflict(new { message = $"Slug “{slug}” đã được dùng cho danh mục khác." });
        }

        var category = new Category
        {
            Name = request.Name.Trim(),
            Slug = slug,
            Description = Clean(request.Description),
            DisplayOrder = request.DisplayOrder,
        };

        db.Categories.Add(category);
        await db.SaveChangesAsync(cancellationToken);

        return Results.Created(
            $"/api/admin/categories/{category.Id}",
            new AdminCategoryDto(
                category.Id,
                category.Name,
                category.Slug,
                category.Description,
                category.DisplayOrder,
                0));
    }

    private static async Task<IResult> UpdateCategory(
        int id,
        CategoryUpsertRequest request,
        AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var category = await db.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (category is null)
        {
            return Results.NotFound();
        }

        var errors = Validate(request);

        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var slug = string.IsNullOrWhiteSpace(request.Slug)
            ? SlugHelper.Generate(request.Name)
            : SlugHelper.Generate(request.Slug);

        if (string.IsNullOrWhiteSpace(slug))
        {
            slug = category.Slug;
        }

        if (await db.Categories.AnyAsync(c => c.Slug == slug && c.Id != id, cancellationToken))
        {
            return Results.Conflict(new { message = $"Slug “{slug}” đã được dùng cho danh mục khác." });
        }

        category.Name = request.Name.Trim();
        category.Slug = slug;
        category.Description = Clean(request.Description);
        category.DisplayOrder = request.DisplayOrder;

        await db.SaveChangesAsync(cancellationToken);

        var productCount = await db.Products.CountAsync(p => p.CategoryId == id, cancellationToken);

        return Results.Ok(new AdminCategoryDto(
            category.Id,
            category.Name,
            category.Slug,
            category.Description,
            category.DisplayOrder,
            productCount));
    }

    private static async Task<IResult> DeleteCategory(
        int id,
        AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var category = await db.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (category is null)
        {
            return Results.NotFound();
        }

        var productCount = await db.Products.CountAsync(p => p.CategoryId == id, cancellationToken);

        if (productCount > 0)
        {
            return Results.Conflict(new
            {
                message = $"Danh mục đang có {productCount} sản phẩm. Hãy chuyển hoặc xoá sản phẩm trước.",
            });
        }

        db.Categories.Remove(category);
        await db.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }

    private static Dictionary<string, string[]> Validate(CategoryUpsertRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors[nameof(request.Name)] = ["Vui lòng nhập tên danh mục."];
        }

        return errors;
    }

    private static string? Clean(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
