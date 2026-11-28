using AnimeStore.Api.Contracts;
using AnimeStore.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStore.Api.Controllers;

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/admin/orders")]
[Tags("Quản trị đơn hàng")]
public class AdminOrderController(OrderService orders) : ControllerBase
{
    [HttpGet("", Name = "AdminGetOrders")]
    [EndpointSummary("Danh sách đơn hàng có lọc theo trạng thái và tìm kiếm")]
    public async Task<IActionResult> GetOrders(
        string? status,
        string? search,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        Ok(await orders.GetAdminOrdersAsync(status, search, page, pageSize, cancellationToken));

    [HttpGet("{id:int}", Name = "AdminGetOrder")]
    [EndpointSummary("Chi tiết đơn hàng")]
    public async Task<IActionResult> GetOrder(int id, CancellationToken cancellationToken) =>
        Ok(await orders.GetAdminOrderAsync(id, cancellationToken));

    [HttpPatch("{id:int}/status", Name = "AdminUpdateOrderStatus")]
    [EndpointSummary("Cập nhật trạng thái đơn hàng")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        var order = await orders.UpdateStatusAsync(id, request, cancellationToken);

        // Giữ định dạng trạng thái cho các client đang dùng endpoint này.
        return order.Changed
            ? Ok(new { order.Id, Status = order.Status.ToString() })
            : Ok(new { order.Id, order.Status });
    }
}
