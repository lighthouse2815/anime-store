namespace AnimeStore.Domain.Entities;

/// <summary>
/// Sản phẩm bán trong cửa hàng anime.
/// </summary>
public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public decimal? OriginalPrice { get; set; }

    public int Stock { get; set; }

    public string? ImageUrl { get; set; }

    public string? Series { get; set; }

    public double Rating { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}
