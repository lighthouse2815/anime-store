namespace AnimeStore.Api.Contracts;

public record AdminProductDto(
    int Id,
    string Name,
    string Slug,
    string? Description,
    decimal Price,
    decimal? OriginalPrice,
    int Stock,
    string? ImageUrl,
    string? Series,
    double Rating,
    bool IsFeatured,
    bool IsActive,
    int CategoryId,
    string CategoryName,
    DateTimeOffset CreatedAt);

public record ProductUpsertRequest(
    string Name,
    string? Slug,
    string? Description,
    decimal Price,
    decimal? OriginalPrice,
    int Stock,
    string? ImageUrl,
    string? Series,
    double Rating,
    bool IsFeatured,
    bool IsActive,
    int CategoryId);

public record UpdateStockRequest(int Stock);

public record UploadImageResponse(string Url);

public record AdminCategoryDto(
    int Id,
    string Name,
    string Slug,
    string? Description,
    int DisplayOrder,
    int ProductCount);

public record CategoryUpsertRequest(
    string Name,
    string? Slug,
    string? Description,
    int DisplayOrder);

public record AdminOrderSummaryDto(
    int Id,
    string Code,
    string CustomerName,
    string Phone,
    decimal Total,
    string Status,
    DateTimeOffset CreatedAt,
    int ItemCount);

public record AdminOrderDto(
    int Id,
    string Code,
    string CustomerName,
    string Phone,
    string? Email,
    string Address,
    string? Note,
    decimal Total,
    string Status,
    DateTimeOffset CreatedAt,
    string? UserEmail,
    IReadOnlyList<OrderItemDto> Items);

public record UpdateOrderStatusRequest(string Status);
