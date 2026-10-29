using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AnimeStore.Api.Contracts;
using AnimeStore.Api.Entities;
using AnimeStore.Api.Data;
using AnimeStore.Api.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AnimeStore.Api.Controllers;

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/admin/orders")]
[Tags("Quản trị đơn hàng")]
public class AdminOrderController : ControllerBase
{
    [HttpGet("", Name = "AdminGetOrders")]
    [EndpointSummary("Danh sách đơn hàng có lọc theo trạng thái và tìm kiếm")]
    public async Task<IActionResult> GetOrders(
        [FromServices] AnimeStoreDbContext db,
        string? status,
        string? search,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Orders.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var parsedStatus))
        {
            query = query.Where(o => o.Status == parsedStatus);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(o =>
                o.Code.ToLower().Contains(term) ||
                o.CustomerName.ToLower().Contains(term) ||
                o.Phone.Contains(term));
        }

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new AdminOrderSummaryDto(
                o.Id,
                o.Code,
                o.CustomerName,
                o.Phone,
                o.Total,
                o.Status.ToString(),
                o.CreatedAt,
                o.Items.Count))
            .ToListAsync(cancellationToken);

        return Ok(new PagedResult<AdminOrderSummaryDto>(items, page, pageSize, totalItems));
    }

    [HttpGet("{id:int}", Name = "AdminGetOrder")]
    [EndpointSummary("Chi tiết đơn hàng")]
    public async Task<IActionResult> GetOrder(
        int id,
        [FromServices] AnimeStoreDbContext db,
        [FromServices] UserManager<ApplicationUser> userManager,
        CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .AsNoTracking()
            .Where(o => o.Id == id)
            .Select(o => new AdminOrderDto(
                o.Id,
                o.Code,
                o.CustomerName,
                o.Phone,
                o.Email,
                o.Address,
                o.Note,
                o.Total,
                o.Status.ToString(),
                o.CreatedAt,
                null,
                o.Items
                    .Select(item => new OrderItemDto(
                        item.ProductName,
                        item.UnitPrice,
                        item.Quantity,
                        item.UnitPrice * item.Quantity))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

        if (order is null)
        {
            return NotFound();
        }

        var userId = await db.Orders
            .Where(o => o.Id == id)
            .Select(o => o.UserId)
            .FirstOrDefaultAsync(cancellationToken);

        if (userId is not null)
        {
            var user = await userManager.FindByIdAsync(userId.Value.ToString());

            if (user?.Email is not null)
            {
                order = order with { UserEmail = user.Email };
            }
        }

        return Ok(order);
    }

    [HttpPatch("{id:int}/status", Name = "AdminUpdateOrderStatus")]
    [EndpointSummary("Cập nhật trạng thái đơn hàng")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateOrderStatusRequest request,
        [FromServices] AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<OrderStatus>(request.Status, ignoreCase: true, out var newStatus) ||
            !Enum.IsDefined(newStatus))
        {
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                [nameof(request.Status)] = ["Trạng thái không hợp lệ."],
            }));
        }

        var order = await db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order is null)
        {
            return NotFound();
        }

        if (order.Status == newStatus)
        {
            return Ok(new { order.Id, order.Status });
        }

        var wasCancelled = order.Status == OrderStatus.Cancelled;
        var willCancel = newStatus == OrderStatus.Cancelled;

        if (!wasCancelled && willCancel)
        {
            var productIds = order.Items.Select(item => item.ProductId).Distinct().ToList();

            var products = await db.Products
                .Where(product => productIds.Contains(product.Id))
                .ToDictionaryAsync(product => product.Id, cancellationToken);

            foreach (var item in order.Items)
            {
                if (products.TryGetValue(item.ProductId, out var product))
                {
                    product.Stock += item.Quantity;
                }
            }
        }
        else if (wasCancelled && !willCancel)
        {
            var productIds = order.Items.Select(item => item.ProductId).Distinct().ToList();

            var products = await db.Products
                .Where(product => productIds.Contains(product.Id))
                .ToDictionaryAsync(product => product.Id, cancellationToken);

            foreach (var item in order.Items)
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                {
                    return Conflict(new
                    {
                        message = $"Sản phẩm “{item.ProductName}” không còn tồn tại để mở lại đơn.",
                    });
                }

                if (product.Stock < item.Quantity)
                {
                    return Conflict(new
                    {
                        message = $"Sản phẩm “{item.ProductName}” chỉ còn {product.Stock} sản phẩm, không đủ để mở lại đơn.",
                    });
                }
            }

            foreach (var item in order.Items)
            {
                products[item.ProductId].Stock -= item.Quantity;
            }
        }

        order.Status = newStatus;
        await db.SaveChangesAsync(cancellationToken);

        return Ok(new { order.Id, Status = order.Status.ToString() });
    }
}
