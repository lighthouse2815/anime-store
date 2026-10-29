using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AnimeStore.Api.Contracts;
using AnimeStore.Api.Helpers;
using AnimeStore.Api.Entities;
using AnimeStore.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimeStore.Api.Controllers;

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/admin/categories")]
[Tags("Quản trị danh mục")]
public class AdminCategoryController : ControllerBase
{
    [HttpGet("", Name = "AdminGetCategories")]
    [EndpointSummary("Danh sách danh mục cho quản trị")]
    public async Task<IActionResult> GetCategories(
        [FromServices] AnimeStoreDbContext db,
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

        return Ok(categories);
    }

    [HttpPost("", Name = "AdminCreateCategory")]
    [EndpointSummary("Thêm danh mục mới")]
    public async Task<IActionResult> CreateCategory(
        CategoryUpsertRequest request,
        [FromServices] AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var errors = Validate(request);

        if (errors.Count > 0)
        {
            return ValidationProblem(new ValidationProblemDetails(errors));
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
            return Conflict(new { message = $"Slug “{slug}” đã được dùng cho danh mục khác." });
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

        return Created(
            $"/api/admin/categories/{category.Id}",
            new AdminCategoryDto(
                category.Id,
                category.Name,
                category.Slug,
                category.Description,
                category.DisplayOrder,
                0));
    }

    [HttpPut("{id:int}", Name = "AdminUpdateCategory")]
    [EndpointSummary("Cập nhật danh mục")]
    public async Task<IActionResult> UpdateCategory(
        int id,
        CategoryUpsertRequest request,
        [FromServices] AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var category = await db.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (category is null)
        {
            return NotFound();
        }

        var errors = Validate(request);

        if (errors.Count > 0)
        {
            return ValidationProblem(new ValidationProblemDetails(errors));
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
            return Conflict(new { message = $"Slug “{slug}” đã được dùng cho danh mục khác." });
        }

        category.Name = request.Name.Trim();
        category.Slug = slug;
        category.Description = Clean(request.Description);
        category.DisplayOrder = request.DisplayOrder;

        await db.SaveChangesAsync(cancellationToken);

        var productCount = await db.Products.CountAsync(p => p.CategoryId == id, cancellationToken);

        return Ok(new AdminCategoryDto(
            category.Id,
            category.Name,
            category.Slug,
            category.Description,
            category.DisplayOrder,
            productCount));
    }

    [HttpDelete("{id:int}", Name = "AdminDeleteCategory")]
    [EndpointSummary("Xoá danh mục khi chưa có sản phẩm")]
    public async Task<IActionResult> DeleteCategory(
        int id,
        [FromServices] AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var category = await db.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (category is null)
        {
            return NotFound();
        }

        var productCount = await db.Products.CountAsync(p => p.CategoryId == id, cancellationToken);

        if (productCount > 0)
        {
            return Conflict(new
            {
                message = $"Danh mục đang có {productCount} sản phẩm. Hãy chuyển hoặc xoá sản phẩm trước.",
            });
        }

        db.Categories.Remove(category);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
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
