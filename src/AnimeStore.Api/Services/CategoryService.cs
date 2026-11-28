using AnimeStore.Api.Contracts;
using AnimeStore.Api.Data;
using AnimeStore.Api.Entities;
using AnimeStore.Api.Exceptions;
using AnimeStore.Api.Helpers;
using Microsoft.EntityFrameworkCore;

namespace AnimeStore.Api.Services;

public class CategoryService(AnimeStoreDbContext db)
{
    public Task<List<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken) =>
        ListCategories()
            .Select(category => new CategoryDto(
                category.Id,
                category.Name,
                category.Slug,
                category.Description,
                category.Products.Count(product => product.IsActive)))
            .ToListAsync(cancellationToken);

    public Task<List<AdminCategoryDto>> GetAdminCategoriesAsync(CancellationToken cancellationToken) =>
        ListCategories()
            .Select(category => new AdminCategoryDto(
                category.Id,
                category.Name,
                category.Slug,
                category.Description,
                category.DisplayOrder,
                category.Products.Count))
            .ToListAsync(cancellationToken);

    public async Task<AdminCategoryDto> CreateAsync(
        CategoryUpsertRequest request,
        CancellationToken cancellationToken)
    {
        var category = new Category();
        await ApplyChangesAsync(category, request, existingId: null, cancellationToken);

        db.Categories.Add(category);
        await db.SaveChangesAsync(cancellationToken);

        return ToAdminDto(category, productCount: 0);
    }

    public async Task<AdminCategoryDto> UpdateAsync(
        int id,
        CategoryUpsertRequest request,
        CancellationToken cancellationToken)
    {
        var category = await FindCategoryAsync(id, cancellationToken);
        await ApplyChangesAsync(category, request, id, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        var productCount = await CountProductsAsync(id, cancellationToken);
        return ToAdminDto(category, productCount);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var category = await FindCategoryAsync(id, cancellationToken);
        var productCount = await CountProductsAsync(id, cancellationToken);

        if (productCount > 0)
        {
            throw new AppException(
                StatusCodes.Status409Conflict,
                $"Danh mục đang có {productCount} sản phẩm. Hãy chuyển hoặc xoá sản phẩm trước.");
        }

        db.Categories.Remove(category);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task ApplyChangesAsync(
        Category category,
        CategoryUpsertRequest request,
        int? existingId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new AppException(new Dictionary<string, string[]>
            {
                [nameof(request.Name)] = ["Vui lòng nhập tên danh mục."],
            });
        }

        var slug = SlugHelper.Generate(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug);

        if (string.IsNullOrWhiteSpace(slug))
        {
            slug = existingId.HasValue ? category.Slug : $"danh-muc-{Guid.NewGuid().ToString("N")[..8]}";
        }

        if (await db.Categories.AnyAsync(
            other => other.Slug == slug && (existingId == null || other.Id != existingId),
            cancellationToken))
        {
            throw new AppException(StatusCodes.Status409Conflict, $"Slug “{slug}” đã được dùng cho danh mục khác.");
        }

        category.Name = request.Name.Trim();
        category.Slug = slug;
        category.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        category.DisplayOrder = request.DisplayOrder;
    }

    private IOrderedQueryable<Category> ListCategories() =>
        db.Categories.AsNoTracking().OrderBy(category => category.DisplayOrder).ThenBy(category => category.Name);

    private async Task<Category> FindCategoryAsync(int id, CancellationToken cancellationToken) =>
        await db.Categories.FirstOrDefaultAsync(category => category.Id == id, cancellationToken)
        ?? throw new AppException(StatusCodes.Status404NotFound);

    private Task<int> CountProductsAsync(int id, CancellationToken cancellationToken) =>
        db.Products.CountAsync(product => product.CategoryId == id, cancellationToken);

    private static AdminCategoryDto ToAdminDto(Category category, int productCount) =>
        new(category.Id, category.Name, category.Slug, category.Description, category.DisplayOrder, productCount);
}
