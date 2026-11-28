using System.Security.Claims;
using AnimeStore.Api.Contracts;
using AnimeStore.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStore.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Tags("Đơn hàng")]
public class OrderController(OrderService orders) : ControllerBase
{
    [HttpPost("", Name = "CreateOrder")]
    [EndpointSummary("Tạo đơn hàng mới từ giỏ hàng")]
    public async Task<IActionResult> CreateOrder(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var order = await orders.CreateAsync(request, GetUserId(User), cancellationToken);
        return Created($"/api/orders/{order.Code}", order);
    }

    [HttpGet("mine", Name = "GetMyOrders")]
    [EndpointSummary("Lịch sử đơn hàng của tài khoản đang đăng nhập")]
    [Authorize]
    public async Task<IActionResult> GetMyOrders(CancellationToken cancellationToken)
    {
        var userId = GetUserId(User);
        if (userId is null)
        {
            return Unauthorized();
        }

        return Ok(await orders.GetMyOrdersAsync(userId.Value, cancellationToken));
    }

    [HttpGet("{code}", Name = "GetOrder")]
    [EndpointSummary("Lấy thông tin đơn hàng theo mã")]
    public async Task<IActionResult> GetOrder(string code, CancellationToken cancellationToken) =>
        Ok(await orders.GetOrderAsync(code, cancellationToken));

    private static Guid? GetUserId(ClaimsPrincipal principal)
    {
        var id = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        return Guid.TryParse(id, out var userId) ? userId : null;
    }
}
