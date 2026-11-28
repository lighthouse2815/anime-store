using System.Linq.Expressions;
using AnimeStore.Api.Contracts;
using AnimeStore.Api.Data;
using AnimeStore.Api.Entities;
using AnimeStore.Api.Exceptions;
using AnimeStore.Api.Helpers;
using Microsoft.EntityFrameworkCore;

namespace AnimeStore.Api.Services;

public class ProductService(AnimeStoreDbContext db)
{
    public async Task<PagedResult<ProductSummaryDto>> GetProductsAsync(
        string? search,
        string? category,
        bool? featured,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 48);

        var query = ApplySearch(db.Products.AsNoTracking().Where(product => product.IsActive), search);

        if (!string.IsNullOrWhiteSpace(category))
        {
            var slug = category.Trim().ToLowerInvariant();
            query = query.Where(product => product.Category != null && product.Category.Slug == slug);
        }

        if (featured == true)
        {
            query = query.Where(product => product.IsFeatured);
        }

        var totalItems = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(product => product.IsFeatured)
            .ThenByDescending(product => product.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(product => new ProductSummaryDto(
                product.Id,
                product.Name,
                product.Slug,
                product.Price,
                product.OriginalPrice,
                product.ImageUrl,
                product.Series,
                product.Rating,
                product.IsFeatured,
                product.Stock,
                product.Category!.Name,
                product.Category.Slug))
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductSummaryDto>(items, page, pageSize, totalItems);
    }

    public async Task<ProductDetailDto> GetProductBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        return await db.Products
            .AsNoTracking()
            .Where(product => product.IsActive && product.Slug == normalizedSlug)
            .Select(product => new ProductDetailDto(
                product.Id,
                product.Name,
                product.Slug,
                product.Description,
                product.Price,
                product.OriginalPrice,
                product.ImageUrl,
                product.Series,
                product.Rating,
                product.IsFeatured,
                product.Stock,
                product.Category!.Name,
                product.Category.Slug,
                product.CreatedAt))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Không tìm thấy sản phẩm.");
    }

    public async Task<PagedResult<AdminProductDto>> GetAdminProductsAsync(
        string? search,
        int? categoryId,
        bool? active,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = ApplySearch(db.Products.AsNoTracking(), search);

        if (categoryId is > 0)
        {
            query = query.Where(product => product.CategoryId == categoryId);
        }

        if (active is not null)
        {
            query = query.Where(product => product.IsActive == active);
        }

        var totalItems = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(product => product.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(ToAdminDto)
            .ToListAsync(cancellationToken);

        return new PagedResult<AdminProductDto>(items, page, pageSize, totalItems);
    }

    public async Task<AdminProductDto> GetAdminProductAsync(int id, CancellationToken cancellationToken) =>
        await QueryAdminProduct(id).FirstOrDefaultAsync(cancellationToken)
        ?? throw new AppException(StatusCodes.Status404NotFound);

    public async Task<AdminProductDto> CreateAsync(
        ProductUpsertRequest request,
        CancellationToken cancellationToken)
    {
        var product = new Product();
        await ApplyChangesAsync(product, request, existingId: null, cancellationToken);

        product.CreatedAt = DateTimeOffset.UtcNow;
        db.Products.Add(product);
        await db.SaveChangesAsync(cancellationToken);

        return await QueryAdminProduct(product.Id).FirstAsync(cancellationToken);
    }

    public async Task<AdminProductDto> UpdateAsync(
        int id,
        ProductUpsertRequest request,
        CancellationToken cancellationToken)
    {
        var product = await FindProductAsync(id, cancellationToken);
        await ApplyChangesAsync(product, request, id, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);

        return await QueryAdminProduct(id).FirstAsync(cancellationToken);
    }

    public async Task<(int Id, int Stock)> UpdateStockAsync(
        int id,
        UpdateStockRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Stock < 0)
        {
            throw new AppException(new Dictionary<string, string[]>
            {
                [nameof(request.Stock)] = ["Tồn kho không được âm."],
            });
        }

        var product = await FindProductAsync(id, cancellationToken);
        product.Stock = request.Stock;
        await db.SaveChangesAsync(cancellationToken);

        return (product.Id, product.Stock);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var product = await FindProductAsync(id, cancellationToken);
        product.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task ApplyChangesAsync(
        Product product,
        ProductUpsertRequest request,
        int? existingId,
        CancellationToken cancellationToken)
    {
        Validate(request);

        if (!await db.Categories.AnyAsync(category => category.Id == request.CategoryId, cancellationToken))
        {
            throw new AppException(new Dictionary<string, string[]>
            {
                [nameof(request.CategoryId)] = ["Danh mục không tồn tại."],
            });
        }

        var slug = SlugHelper.Generate(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug);

        if (string.IsNullOrWhiteSpace(slug))
        {
            slug = existingId.HasValue ? product.Slug : $"san-pham-{Guid.NewGuid().ToString("N")[..8]}";
        }

        if (await db.Products.AnyAsync(other => other.Slug == slug && (existingId == null || other.Id != existingId), cancellationToken))
        {
            throw new AppException(StatusCodes.Status409Conflict, $"Slug “{slug}” đã được dùng cho sản phẩm khác.");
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
    }

    private static IQueryable<Product> ApplySearch(IQueryable<Product> query, string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return query;
        }

        var term = search.Trim().ToLowerInvariant();
        return query.Where(product =>
            product.Name.ToLower().Contains(term) ||
            (product.Series != null && product.Series.ToLower().Contains(term)));
    }

    private IQueryable<AdminProductDto> QueryAdminProduct(int id) =>
        db.Products.AsNoTracking().Where(product => product.Id == id).Select(ToAdminDto);

    private async Task<Product> FindProductAsync(int id, CancellationToken cancellationToken) =>
        await db.Products.FirstOrDefaultAsync(product => product.Id == id, cancellationToken)
        ?? throw new AppException(StatusCodes.Status404NotFound);

    private static void Validate(ProductUpsertRequest request)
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

        if (errors.Count > 0)
        {
            throw new AppException(errors);
        }
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static readonly Expression<Func<Product, AdminProductDto>> ToAdminDto =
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
