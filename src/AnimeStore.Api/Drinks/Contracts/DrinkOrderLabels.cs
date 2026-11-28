using Koi.Web.Models;

namespace AnimeStore.Api.Drinks.Contracts;

public static class DrinkOrderLabels
{
    public static string Status(OrderStatus status) => status switch
    {
        OrderStatus.New => "Đơn mới",
        OrderStatus.Preparing => "Đang chuẩn bị",
        OrderStatus.Completed => "Hoàn tất",
        OrderStatus.Cancelled => "Đã hủy",
        _ => status.ToString(),
    };

    public static string Fulfillment(FulfillmentMethod fulfillment) =>
        fulfillment == FulfillmentMethod.Pickup ? "Nhận tại quầy" : "Giao tận nơi";
}
