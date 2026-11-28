using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Koi.Web.Models;

[Table("Category")]
public class Category
{
    public Guid Id { get; set; }

    [Required, StringLength(200)]
    public string Name { get; set; } = "";

    [StringLength(500)]
    public string Icon { get; set; } = "";

    public List<Drink> Drinks { get; set; } = [];
}
