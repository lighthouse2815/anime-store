using System.Globalization;
using Koi.Web.Models;

namespace Koi.Web.Components.Pages.Admin;

internal static class AdminOrderDisplay
{
    private static readonly TimeZoneInfo Vietnam = TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

    internal static string CreatedAt(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(utc, Vietnam).ToString("dd/MM/yyyy HH:mm", Vietnamese);

    internal static string Status(OrderStatus status) => status switch
    {
        OrderStatus.New => "Đơn mới",
        OrderStatus.Preparing => "Đang chuẩn bị",
        OrderStatus.Completed => "Hoàn tất",
        OrderStatus.Cancelled => "Đã hủy",
        _ => "Không xác định",
    };
}
