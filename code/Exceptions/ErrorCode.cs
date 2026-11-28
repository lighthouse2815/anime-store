namespace Koi.Web.Exceptions;

public record ErrorCode(string Code, string Message)
{
    public static readonly ErrorCode DATA_CONFLICT =
        new("DATA_CONFLICT", "Dữ liệu đã thay đổi. Vui lòng tải lại và thử lại.");

    public static readonly ErrorCode DRINK_NOT_FOUND =
        new("DRINK_NOT_FOUND", "Không tìm thấy đồ uống.");

    public static readonly ErrorCode DRINK_CATEGORY_INVALID =
        new("DRINK_CATEGORY_INVALID", "Danh mục đồ uống không hợp lệ.");

    public static readonly ErrorCode ORDER_FULFILLMENT_INVALID =
        new("ORDER_FULFILLMENT_INVALID", "Chọn cách nhận hàng hợp lệ.");

    public static readonly ErrorCode ORDER_ADDRESS_REQUIRED =
        new("ORDER_ADDRESS_REQUIRED", "Nhập địa chỉ giao hàng.");

    public static readonly ErrorCode ORDER_BRANCH_UNAVAILABLE =
        new("ORDER_BRANCH_UNAVAILABLE", "Chi nhánh không còn nhận đơn. Vui lòng chọn chi nhánh khác.");

    public static readonly ErrorCode ORDER_CART_EMPTY =
        new("ORDER_CART_EMPTY", "Giỏ hàng đang trống.");

    public static readonly ErrorCode ORDER_DRINK_UNAVAILABLE =
        new("ORDER_DRINK_UNAVAILABLE", "Có món không còn được bán. Vui lòng xóa món đó khỏi giỏ hàng.");

    public static readonly ErrorCode ORDER_CART_INVALID =
        new("ORDER_CART_INVALID", "Giỏ hàng chỉ hỗ trợ tối đa 20 món khác nhau. Vui lòng kiểm tra lại giỏ hàng.");

    public static readonly ErrorCode ORDER_PRICE_CHANGED =
        new("ORDER_PRICE_CHANGED", "Giá đã thay đổi. Vui lòng kiểm tra lại giỏ hàng và xác nhận đặt hàng lần nữa.");
}
