using System.ComponentModel.DataAnnotations;

namespace AnimeStore.Web.Models;

public record CreateOrderItem(int ProductId, int Quantity);

public record CreateOrderRequest(
    string CustomerName,
    string Phone,
    string? Email,
    string Address,
    string? Note,
    IReadOnlyList<CreateOrderItem> Items);

public record OrderItem(string ProductName, decimal UnitPrice, int Quantity, decimal LineTotal);

public record Order(
    string Code,
    string CustomerName,
    string Phone,
    string? Email,
    string Address,
    string? Note,
    decimal Total,
    string Status,
    DateTimeOffset CreatedAt,
    IReadOnlyList<OrderItem> Items);

public class CheckoutForm
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận.")]
    [StringLength(120, ErrorMessage = "Họ tên không được dài quá 120 ký tự.")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [StringLength(200, ErrorMessage = "Email không được dài quá 200 ký tự.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng.")]
    [StringLength(300, MinimumLength = 10, ErrorMessage = "Địa chỉ cần chi tiết hơn (ít nhất 10 ký tự).")]
    public string Address { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Ghi chú không được dài quá 500 ký tự.")]
    public string? Note { get; set; }
}
