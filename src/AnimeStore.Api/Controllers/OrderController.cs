using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Text.RegularExpressions;
using AnimeStore.Api.Contracts;
using AnimeStore.Api.Entities;
using AnimeStore.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimeStore.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Tags("Đơn hàng")]
public partial class OrderController : ControllerBase
{
    [HttpPost("", Name = "CreateOrder")]
    [EndpointSummary("Tạo đơn hàng mới từ giỏ hàng")]
    public async Task<IActionResult> CreateOrder(
        CreateOrderRequest request,
        [FromServices] AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var errors = Validate(request);
        if (errors.Count > 0)
        {
            return ValidationProblem(new ValidationProblemDetails(errors));
        }

        if (request.Items.Count == 0)
        {
            return BadRequest(new { message = "Đơn hàng phải có ít nhất một sản phẩm." });
        }

        var requestedItems = request.Items
            .GroupBy(item => item.ProductId)
            .Select(group => new CreateOrderItem(group.Key, group.Sum(item => item.Quantity)))
            .ToList();

        if (requestedItems.Any(item => item.Quantity <= 0))
        {
            return BadRequest(new { message = "Số lượng sản phẩm không hợp lệ." });
        }

        var productIds = requestedItems.Select(item => item.ProductId).ToList();

        var products = await db.Products
            .Where(product => productIds.Contains(product.Id) && product.IsActive)
            .ToDictionaryAsync(product => product.Id, cancellationToken);

        var orderItems = new List<OrderItem>();

        foreach (var item in requestedItems)
        {
            if (!products.TryGetValue(item.ProductId, out var product))
            {
                return BadRequest(new { message = "Có sản phẩm không tồn tại hoặc đã ngừng bán." });
            }

            if (product.Stock < item.Quantity)
            {
                return Conflict(new
                {
                    message = product.Stock == 0
                        ? $"Sản phẩm “{product.Name}” đã hết hàng."
                        : $"Sản phẩm “{product.Name}” chỉ còn {product.Stock} sản phẩm.",
                });
            }

            product.Stock -= item.Quantity;

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = item.Quantity,
            });
        }

        var order = new Order
        {
            Code = GenerateCode(),
            CustomerName = request.CustomerName.Trim(),
            Phone = request.Phone.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            Address = request.Address.Trim(),
            Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim(),
            Total = orderItems.Sum(item => item.UnitPrice * item.Quantity),
            Status = OrderStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow,
            UserId = GetUserId(User),
            Items = orderItems,
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);

        return Created($"/api/orders/{order.Code}", ToDto(order));
    }

    [HttpGet("mine", Name = "GetMyOrders")]
    [EndpointSummary("Lịch sử đơn hàng của tài khoản đang đăng nhập")]
    [Authorize]
    public async Task<IActionResult> GetMyOrders(
        [FromServices] AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId(User);

        if (userId is null)
        {
            return Unauthorized();
        }

        var orders = await db.Orders
            .AsNoTracking()
            .Where(order => order.UserId == userId)
            .OrderByDescending(order => order.CreatedAt)
            .Select(order => new MyOrderSummaryDto(
                order.Code,
                order.Total,
                order.Status.ToString(),
                order.CreatedAt,
                order.Items.Count))
            .ToListAsync(cancellationToken);

        return Ok(orders);
    }

    [HttpGet("{code}", Name = "GetOrder")]
    [EndpointSummary("Lấy thông tin đơn hàng theo mã")]
    public async Task<IActionResult> GetOrder(
        string code,
        [FromServices] AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var normalizedCode = code.Trim().ToUpperInvariant();

        var order = await db.Orders
            .AsNoTracking()
            .Where(order => order.Code == normalizedCode)
            .Select(order => new OrderDto(
                order.Code,
                order.CustomerName,
                order.Phone,
                order.Email,
                order.Address,
                order.Note,
                order.Total,
                order.Status.ToString(),
                order.CreatedAt,
                order.Items
                    .Select(item => new OrderItemDto(
                        item.ProductName,
                        item.UnitPrice,
                        item.Quantity,
                        item.UnitPrice * item.Quantity))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);

        return order is null
            ? NotFound(new { message = "Không tìm thấy đơn hàng." })
            : Ok(order);
    }

    private static Dictionary<string, string[]> Validate(CreateOrderRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.CustomerName))
        {
            errors[nameof(request.CustomerName)] = ["Vui lòng nhập họ tên người nhận."];
        }

        if (string.IsNullOrWhiteSpace(request.Phone) || !PhoneRegex().IsMatch(request.Phone.Trim()))
        {
            errors[nameof(request.Phone)] = ["Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0."];
        }

        if (string.IsNullOrWhiteSpace(request.Address) || request.Address.Trim().Length < 10)
        {
            errors[nameof(request.Address)] = ["Vui lòng nhập địa chỉ giao hàng chi tiết (ít nhất 10 ký tự)."];
        }

        if (!string.IsNullOrWhiteSpace(request.Email) && !EmailRegex().IsMatch(request.Email.Trim()))
        {
            errors[nameof(request.Email)] = ["Email không hợp lệ."];
        }

        return errors;
    }

    private static Guid? GetUserId(ClaimsPrincipal principal)
    {
        var id = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        return Guid.TryParse(id, out var userId) ? userId : null;
    }

    private static string GenerateCode()
        => $"AS{DateTime.UtcNow:yyMMdd}{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

    private static OrderDto ToDto(Order order) => new(
        order.Code,
        order.CustomerName,
        order.Phone,
        order.Email,
        order.Address,
        order.Note,
        order.Total,
        order.Status.ToString(),
        order.CreatedAt,
        order.Items
            .Select(item => new OrderItemDto(
                item.ProductName,
                item.UnitPrice,
                item.Quantity,
                item.UnitPrice * item.Quantity))
            .ToList());

    [GeneratedRegex(@"^0\d{9}$")]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();
}
