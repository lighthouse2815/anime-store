using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AnimeStore.Api.Entities;

/// <summary>
/// Sản phẩm bán trong cửa hàng anime.
/// </summary>
[Table("products")]
[Index(nameof(Slug), IsUnique = true)]
[Index(nameof(CategoryId), nameof(IsActive))]
public class Product
{
    public int Id { get; set; }

    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(220)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Description { get; set; }

    [Precision(12, 2)]
    public decimal Price { get; set; }

    [Precision(12, 2)]
    public decimal? OriginalPrice { get; set; }

    public int Stock { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(150)]
    public string? Series { get; set; }

    public double Rating { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public int CategoryId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Category? Category { get; set; }
}
