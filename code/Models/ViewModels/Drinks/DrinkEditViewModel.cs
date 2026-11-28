using System.ComponentModel.DataAnnotations;

namespace Koi.Web.Models;

public class DrinkEditViewModel
{
    [Required(ErrorMessage = "Nhập tên đồ uống."), StringLength(250)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Chọn danh mục.")]
    public Guid? CategoryId { get; set; }

    [Range(typeof(long), "0", "999999999999", ErrorMessage = "Giá phải là số nguyên từ 0 đến 999.999.999.999 đồng.")]
    public long? Price { get; set; }

    [StringLength(4000)]
    public string? Description { get; set; }

    [Range(1, int.MaxValue)]
    public int Revision { get; set; }
}
