namespace AnimeStore.Api.Contracts;

public record CategoryDto(int Id, string Name, string Slug, string? Description, int ProductCount);

public record ProductSummaryDto(
    int Id,
    string Name,
    string Slug,
    decimal Price,
    decimal? OriginalPrice,
    string? ImageUrl,
    string? Series,
    double Rating,
    bool IsFeatured,
    int Stock,
    string CategoryName,
    string CategorySlug);

public record ProductDetailDto(
    int Id,
    string Name,
    string Slug,
    string? Description,
    decimal Price,
    decimal? OriginalPrice,
    string? ImageUrl,
    string? Series,
    double Rating,
    bool IsFeatured,
    int Stock,
    string CategoryName,
    string CategorySlug,
    DateTimeOffset CreatedAt);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalItems)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalItems / (double)PageSize);
}
