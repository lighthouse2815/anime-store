using AnimeStore.Api.Drinks.Contracts;
using Koi.Web.Models;
using Koi.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStore.Api.Drinks.Controllers;

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/admin/drink-orders")]
[TypeFilter(typeof(DrinkExceptionFilter))]
public class AdminDrinkOrdersController(OrderService orders) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DrinkAdminOrders>> GetOrders(Guid? storeId, OrderStatus? status, int page = 1)
    {
        if (status.HasValue && !Enum.IsDefined(status.Value))
        {
            return BadRequest();
        }

        var result = await orders.GetAdminListAsync(storeId, status, page);
        return new DrinkAdminOrders(
            result.Orders.Select(DrinkOrderDetails.FromOrder).ToList(),
            result.Branches.Select(store => new DrinkStoreOption(store.Id, store.Name, store.Address, store.Hours)).ToList(),
            result.Page,
            result.PageCount);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DrinkOrderDetails>> GetOrder(Guid id)
    {
        var order = await orders.GetDetailsAsync(id);
        return order is null ? NotFound() : DrinkOrderDetails.FromOrder(order);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, DrinkStatusChange request)
    {
        var updated = await orders.ChangeStatusAsync(id, request.Current, request.Next);
        return updated ? NoContent() : Conflict(new { message = "Đơn hàng đã thay đổi hoặc không còn tồn tại." });
    }
}
