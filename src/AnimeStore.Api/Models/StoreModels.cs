namespace AnimeStore.Api.Models;

public record Category(int Id, string Name, string Slug, string? Description, int ProductCount);

public record ProductSummary(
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
    string CategorySlug)
{
    public int DiscountPercent => OriginalPrice is > 0 && OriginalPrice > Price
        ? (int)Math.Round((1 - Price / OriginalPrice.Value) * 100)
        : 0;
}

public record ProductDetails(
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
    DateTimeOffset CreatedAt)
{
    public int DiscountPercent => OriginalPrice is > 0 && OriginalPrice > Price
        ? (int)Math.Round((1 - Price / OriginalPrice.Value) * 100)
        : 0;
}

public record MyOrderSummary(
    string Code,
    decimal Total,
    string Status,
    DateTimeOffset CreatedAt,
    int ItemCount);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalItems)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalItems / (double)PageSize);
}
