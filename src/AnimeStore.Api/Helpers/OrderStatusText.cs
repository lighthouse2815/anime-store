namespace AnimeStore.Api.Helpers;

public static class OrderStatusText
{
    public static string Text(string? status) => status switch
    {
        "Pending" => "Chờ xác nhận",
        "Confirmed" => "Đã xác nhận",
        "Shipping" => "Đang giao hàng",
        "Completed" => "Hoàn thành",
        "Cancelled" => "Đã huỷ",
        _ => status ?? "Không rõ",
    };

    public static string CssClass(string? status) => status switch
    {
        "Pending" => "status-pending",
        "Confirmed" => "status-confirmed",
        "Shipping" => "status-shipping",
        "Completed" => "status-completed",
        "Cancelled" => "status-cancelled",
        _ => "status-pending",
    };

    public static readonly (string Value, string Label)[] All =
    [
        ("Pending", "Chờ xác nhận"),
        ("Confirmed", "Đã xác nhận"),
        ("Shipping", "Đang giao hàng"),
        ("Completed", "Hoàn thành"),
        ("Cancelled", "Đã huỷ"),
    ];
}
