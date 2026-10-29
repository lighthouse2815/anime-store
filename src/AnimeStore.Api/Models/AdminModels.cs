using System.ComponentModel.DataAnnotations;

namespace AnimeStore.Api.Models;

public record AdminProduct(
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

public record AdminCategory(
    int Id,
    string Name,
    string Slug,
    string? Description,
    int DisplayOrder,
    int ProductCount);

public record AdminOrderSummary(
    int Id,
    string Code,
    string CustomerName,
    string Phone,
    decimal Total,
    string Status,
    DateTimeOffset CreatedAt,
    int ItemCount);

public record AdminOrder(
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
    IReadOnlyList<OrderItem> Items);

public record UpdateStockRequest(int Stock);

public record UpdateOrderStatusRequest(string Status);

public record UploadImageResponse(string Url);

public record AdminOrderItemDto(string ProductName, decimal UnitPrice, int Quantity, decimal LineTotal);

public class ProductFormModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
    [StringLength(200, ErrorMessage = "Tên sản phẩm tối đa 200 ký tự.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(220, ErrorMessage = "Slug tối đa 220 ký tự.")]
    public string? Slug { get; set; }

    [StringLength(4000, ErrorMessage = "Mô tả tối đa 4000 ký tự.")]
    public string? Description { get; set; }

    [Range(0, 1_000_000_000, ErrorMessage = "Giá bán không được âm.")]
    public decimal Price { get; set; }

    [Range(0, 1_000_000_000, ErrorMessage = "Giá gốc không được âm.")]
    public decimal? OriginalPrice { get; set; }

    [Range(0, 1_000_000, ErrorMessage = "Tồn kho không được âm.")]
    public int Stock { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    [StringLength(150)]
    public string? Series { get; set; }

    [Range(0, 5, ErrorMessage = "Đánh giá từ 0 đến 5.")]
    public double Rating { get; set; } = 4.5;

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; } = true;

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục.")]
    public int CategoryId { get; set; }
}

public class CategoryFormModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
    [StringLength(120, ErrorMessage = "Tên danh mục tối đa 120 ký tự.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(140, ErrorMessage = "Slug tối đa 140 ký tự.")]
    public string? Slug { get; set; }

    [StringLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự.")]
    public string? Description { get; set; }

    public int DisplayOrder { get; set; }
}
