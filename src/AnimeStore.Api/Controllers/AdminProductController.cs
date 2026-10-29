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
[Route("api/admin/products")]
[Tags("Quản trị sản phẩm")]
public class AdminProductController : ControllerBase
{
    private const long MaxImageBytes = 5 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".svg" };

    [HttpGet("", Name = "AdminGetProducts")]
    [EndpointSummary("Danh sách sản phẩm cho quản trị (gồm cả ngừng bán)")]
    public async Task<IActionResult> GetProducts(
        [FromServices] AnimeStoreDbContext db,
        string? search,
        int? categoryId,
        bool? active,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(p =>
                p.Name.ToLower().Contains(term) ||
                (p.Series != null && p.Series.ToLower().Contains(term)));
        }

        if (categoryId is > 0)
        {
            query = query.Where(p => p.CategoryId == categoryId);
        }

        if (active is not null)
        {
            query = query.Where(p => p.IsActive == active);
        }

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(ToDto)
            .ToListAsync(cancellationToken);

        return Ok(new PagedResult<AdminProductDto>(items, page, pageSize, totalItems));
    }

    [HttpGet("{id:int}", Name = "AdminGetProduct")]
    [EndpointSummary("Chi tiết sản phẩm theo id")]
    public async Task<IActionResult> GetProduct(
        int id,
        [FromServices] AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var product = await db.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync(cancellationToken);

        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost("", Name = "AdminCreateProduct")]
    [EndpointSummary("Thêm sản phẩm mới")]
    public async Task<IActionResult> CreateProduct(
        ProductUpsertRequest request,
        [FromServices] AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var errors = Validate(request);

        if (errors.Count > 0)
        {
            return ValidationProblem(new ValidationProblemDetails(errors));
        }

        if (!await db.Categories.AnyAsync(c => c.Id == request.CategoryId, cancellationToken))
        {
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                [nameof(request.CategoryId)] = ["Danh mục không tồn tại."],
            }));
        }

        var slug = string.IsNullOrWhiteSpace(request.Slug)
            ? SlugHelper.Generate(request.Name)
            : SlugHelper.Generate(request.Slug);

        if (string.IsNullOrWhiteSpace(slug))
        {
            slug = $"san-pham-{Guid.NewGuid().ToString("N")[..8]}";
        }

        if (await db.Products.AnyAsync(p => p.Slug == slug, cancellationToken))
        {
            return Conflict(new { message = $"Slug “{slug}” đã được dùng cho sản phẩm khác." });
        }

        var product = new Product
        {
            Name = request.Name.Trim(),
            Slug = slug,
            Description = Clean(request.Description),
            Price = request.Price,
            OriginalPrice = request.OriginalPrice,
            Stock = request.Stock,
            ImageUrl = Clean(request.ImageUrl),
            Series = Clean(request.Series),
            Rating = Math.Clamp(request.Rating, 0, 5),
            IsFeatured = request.IsFeatured,
            IsActive = request.IsActive,
            CategoryId = request.CategoryId,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        db.Products.Add(product);
        await db.SaveChangesAsync(cancellationToken);

        var created = await db.Products
            .AsNoTracking()
            .Where(p => p.Id == product.Id)
            .Select(ToDto)
            .FirstAsync(cancellationToken);

        return Created($"/api/admin/products/{product.Id}", created);
    }

    [HttpPut("{id:int}", Name = "AdminUpdateProduct")]
    [EndpointSummary("Cập nhật sản phẩm")]
    public async Task<IActionResult> UpdateProduct(
        int id,
        ProductUpsertRequest request,
        [FromServices] AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        var errors = Validate(request);

        if (errors.Count > 0)
        {
            return ValidationProblem(new ValidationProblemDetails(errors));
        }

        if (!await db.Categories.AnyAsync(c => c.Id == request.CategoryId, cancellationToken))
        {
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                [nameof(request.CategoryId)] = ["Danh mục không tồn tại."],
            }));
        }

        var slug = string.IsNullOrWhiteSpace(request.Slug)
            ? SlugHelper.Generate(request.Name)
            : SlugHelper.Generate(request.Slug);

        if (string.IsNullOrWhiteSpace(slug))
        {
            slug = product.Slug;
        }

        if (await db.Products.AnyAsync(p => p.Slug == slug && p.Id != id, cancellationToken))
        {
            return Conflict(new { message = $"Slug “{slug}” đã được dùng cho sản phẩm khác." });
        }

        product.Name = request.Name.Trim();
        product.Slug = slug;
        product.Description = Clean(request.Description);
        product.Price = request.Price;
        product.OriginalPrice = request.OriginalPrice;
        product.Stock = request.Stock;
        product.ImageUrl = Clean(request.ImageUrl);
        product.Series = Clean(request.Series);
        product.Rating = Math.Clamp(request.Rating, 0, 5);
        product.IsFeatured = request.IsFeatured;
        product.IsActive = request.IsActive;
        product.CategoryId = request.CategoryId;

        await db.SaveChangesAsync(cancellationToken);

        var updated = await db.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(ToDto)
            .FirstAsync(cancellationToken);

        return Ok(updated);
    }

    [HttpPatch("{id:int}/stock", Name = "AdminUpdateStock")]
    [EndpointSummary("Cập nhật nhanh tồn kho")]
    public async Task<IActionResult> UpdateStock(
        int id,
        UpdateStockRequest request,
        [FromServices] AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        if (request.Stock < 0)
        {
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                [nameof(request.Stock)] = ["Tồn kho không được âm."],
            }));
        }

        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        product.Stock = request.Stock;
        await db.SaveChangesAsync(cancellationToken);

        return Ok(new { product.Id, product.Stock });
    }

    [HttpDelete("{id:int}", Name = "AdminDeleteProduct")]
    [EndpointSummary("Ngừng bán sản phẩm (xoá mềm)")]
    public async Task<IActionResult> DeleteProduct(
        int id,
        [FromServices] AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        product.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpPost("image", Name = "AdminUploadProductImage")]
    [EndpointSummary("Tải ảnh sản phẩm lên thư mục wwwroot/uploads")]
    public async Task<IActionResult> UploadImage(
        [FromForm] IFormFile file,
        [FromServices] IWebHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            return BadRequest(new { message = "File ảnh rỗng." });
        }

        if (file.Length > MaxImageBytes)
        {
            return BadRequest(new { message = "Ảnh không được lớn hơn 5 MB." });
        }

        var extension = Path.GetExtension(file.FileName);

        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            return BadRequest(new
            {
                message = "Chỉ hỗ trợ ảnh .jpg, .jpeg, .png, .webp, .gif hoặc .svg.",
            });
        }

        if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new { message = "File tải lên không phải là ảnh." });
        }

        var webRoot = environment.WebRootPath
            ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        var uploadFolder = Path.Combine(webRoot, "uploads");

        Directory.CreateDirectory(uploadFolder);

        var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..8]}{extension.ToLowerInvariant()}";
        var destination = Path.Combine(uploadFolder, fileName);

        await using (var stream = System.IO.File.Create(destination))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        return Ok(new UploadImageResponse($"/uploads/{fileName}"));
    }

    private static Dictionary<string, string[]> Validate(ProductUpsertRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors[nameof(request.Name)] = ["Vui lòng nhập tên sản phẩm."];
        }

        if (request.Price < 0)
        {
            errors[nameof(request.Price)] = ["Giá bán không được âm."];
        }

        if (request.OriginalPrice is < 0)
        {
            errors[nameof(request.OriginalPrice)] = ["Giá gốc không được âm."];
        }

        if (request.Stock < 0)
        {
            errors[nameof(request.Stock)] = ["Tồn kho không được âm."];
        }

        if (request.CategoryId <= 0)
        {
            errors[nameof(request.CategoryId)] = ["Vui lòng chọn danh mục."];
        }

        return errors;
    }

    private static string? Clean(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static readonly System.Linq.Expressions.Expression<Func<Product, AdminProductDto>> ToDto =
        product => new AdminProductDto(
            product.Id,
            product.Name,
            product.Slug,
            product.Description,
            product.Price,
            product.OriginalPrice,
            product.Stock,
            product.ImageUrl,
            product.Series,
            product.Rating,
            product.IsFeatured,
            product.IsActive,
            product.CategoryId,
            product.Category != null ? product.Category.Name : string.Empty,
            product.CreatedAt);
}
