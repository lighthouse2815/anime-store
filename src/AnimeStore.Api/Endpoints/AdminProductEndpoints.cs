using AnimeStore.Api.Contracts;
using AnimeStore.Api.Helpers;
using AnimeStore.Domain.Entities;
using AnimeStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimeStore.Api.Endpoints;

public static class AdminProductEndpoints
{
    private const long MaxImageBytes = 5 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".svg" };

    public static RouteGroupBuilder MapAdminProductEndpoints(this RouteGroupBuilder group)
    {
        var products = group.MapGroup("/products").WithTags("Quản trị sản phẩm");

        products.MapGet("", GetProducts)
            .WithName("AdminGetProducts")
            .WithSummary("Danh sách sản phẩm cho quản trị (gồm cả ngừng bán)");

        products.MapGet("/{id:int}", GetProduct)
            .WithName("AdminGetProduct")
            .WithSummary("Chi tiết sản phẩm theo id");

        products.MapPost("", CreateProduct)
            .WithName("AdminCreateProduct")
            .WithSummary("Thêm sản phẩm mới");

        products.MapPut("/{id:int}", UpdateProduct)
            .WithName("AdminUpdateProduct")
            .WithSummary("Cập nhật sản phẩm");

        products.MapPatch("/{id:int}/stock", UpdateStock)
            .WithName("AdminUpdateStock")
            .WithSummary("Cập nhật nhanh tồn kho");

        products.MapDelete("/{id:int}", DeleteProduct)
            .WithName("AdminDeleteProduct")
            .WithSummary("Ngừng bán sản phẩm (xoá mềm)");

        products.MapPost("/image", UploadImage)
            .DisableAntiforgery()
            .WithName("AdminUploadProductImage")
            .WithSummary("Tải ảnh sản phẩm lên thư mục wwwroot/uploads");

        return group;
    }

    private static async Task<IResult> GetProducts(
        AnimeStoreDbContext db,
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

        return Results.Ok(new PagedResult<AdminProductDto>(items, page, pageSize, totalItems));
    }

    private static async Task<IResult> GetProduct(
        int id,
        AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var product = await db.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(ToDto)
            .FirstOrDefaultAsync(cancellationToken);

        return product is null ? Results.NotFound() : Results.Ok(product);
    }

    private static async Task<IResult> CreateProduct(
        ProductUpsertRequest request,
        AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var errors = Validate(request);

        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        if (!await db.Categories.AnyAsync(c => c.Id == request.CategoryId, cancellationToken))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(request.CategoryId)] = ["Danh mục không tồn tại."],
            });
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
            return Results.Conflict(new { message = $"Slug “{slug}” đã được dùng cho sản phẩm khác." });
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

        return Results.Created($"/api/admin/products/{product.Id}", created);
    }

    private static async Task<IResult> UpdateProduct(
        int id,
        ProductUpsertRequest request,
        AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
        {
            return Results.NotFound();
        }

        var errors = Validate(request);

        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        if (!await db.Categories.AnyAsync(c => c.Id == request.CategoryId, cancellationToken))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(request.CategoryId)] = ["Danh mục không tồn tại."],
            });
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
            return Results.Conflict(new { message = $"Slug “{slug}” đã được dùng cho sản phẩm khác." });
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

        return Results.Ok(updated);
    }

    private static async Task<IResult> UpdateStock(
        int id,
        UpdateStockRequest request,
        AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        if (request.Stock < 0)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(request.Stock)] = ["Tồn kho không được âm."],
            });
        }

        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
        {
            return Results.NotFound();
        }

        product.Stock = request.Stock;
        await db.SaveChangesAsync(cancellationToken);

        return Results.Ok(new { product.Id, product.Stock });
    }

    private static async Task<IResult> DeleteProduct(
        int id,
        AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
        {
            return Results.NotFound();
        }

        product.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }

    private static async Task<IResult> UploadImage(
        IFormFile file,
        IWebHostEnvironment environment,
        CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            return Results.BadRequest(new { message = "File ảnh rỗng." });
        }

        if (file.Length > MaxImageBytes)
        {
            return Results.BadRequest(new { message = "Ảnh không được lớn hơn 5 MB." });
        }

        var extension = Path.GetExtension(file.FileName);

        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            return Results.BadRequest(new
            {
                message = "Chỉ hỗ trợ ảnh .jpg, .jpeg, .png, .webp, .gif hoặc .svg.",
            });
        }

        if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            return Results.BadRequest(new { message = "File tải lên không phải là ảnh." });
        }

        var webRoot = environment.WebRootPath
            ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        var uploadFolder = Path.Combine(webRoot, "uploads");

        Directory.CreateDirectory(uploadFolder);

        var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..8]}{extension.ToLowerInvariant()}";
        var destination = Path.Combine(uploadFolder, fileName);

        await using (var stream = File.Create(destination))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        return Results.Ok(new UploadImageResponse($"/uploads/{fileName}"));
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
