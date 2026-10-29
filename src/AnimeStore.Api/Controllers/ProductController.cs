using Microsoft.AspNetCore.Mvc;
using AnimeStore.Api.Contracts;
using AnimeStore.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimeStore.Api.Controllers;

[ApiController]
[Route("api/products")]
[Tags("Sản phẩm")]
public class ProductController : ControllerBase
{
    [HttpGet("", Name = "GetProducts")]
    [EndpointSummary("Lấy danh sách sản phẩm có tìm kiếm, lọc và phân trang")]
    public async Task<IActionResult> GetProducts(
        [FromServices] AnimeStoreDbContext db,
        string? search,
        string? category,
        bool? featured,
        int page = 1,
        int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 48);

        var query = db.Products
            .AsNoTracking()
            .Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(p =>
                p.Name.ToLower().Contains(term) ||
                (p.Series != null && p.Series.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var slug = category.Trim().ToLowerInvariant();
            query = query.Where(p => p.Category != null && p.Category.Slug == slug);
        }

        if (featured == true)
        {
            query = query.Where(p => p.IsFeatured);
        }

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.IsFeatured)
            .ThenByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductSummaryDto(
                p.Id,
                p.Name,
                p.Slug,
                p.Price,
                p.OriginalPrice,
                p.ImageUrl,
                p.Series,
                p.Rating,
                p.IsFeatured,
                p.Stock,
                p.Category!.Name,
                p.Category.Slug))
            .ToListAsync(cancellationToken);

        return Ok(new PagedResult<ProductSummaryDto>(items, page, pageSize, totalItems));
    }

    [HttpGet("{slug}", Name = "GetProductBySlug")]
    [EndpointSummary("Lấy chi tiết sản phẩm theo slug")]
    public async Task<IActionResult> GetProductBySlug(
        string slug,
        [FromServices] AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        var product = await db.Products
            .AsNoTracking()
            .Where(p => p.IsActive && p.Slug == normalizedSlug)
            .Select(p => new ProductDetailDto(
                p.Id,
                p.Name,
                p.Slug,
                p.Description,
                p.Price,
                p.OriginalPrice,
                p.ImageUrl,
                p.Series,
                p.Rating,
                p.IsFeatured,
                p.Stock,
                p.Category!.Name,
                p.Category.Slug,
                p.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        return product is null
            ? NotFound(new { message = "Không tìm thấy sản phẩm." })
            : Ok(product);
    }
}
