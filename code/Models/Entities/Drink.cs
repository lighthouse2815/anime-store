using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Koi.Web.Models;

public class Drink
{
    public Guid Id { get; set; }

    public Guid CategoryId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Category Category { get; set; } = null!;

    [Required, StringLength(250)]
    public string Name { get; set; } = "";

    [StringLength(4000)]
    public string Description { get; set; } = "";

    [StringLength(500)]
    public string Image { get; set; } = "";

    [Precision(12, 0)]
    public decimal? Price { get; set; }
}
