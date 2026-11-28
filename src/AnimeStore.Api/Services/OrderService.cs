using System.Linq.Expressions;
using System.Text.RegularExpressions;
using AnimeStore.Api.Contracts;
using AnimeStore.Api.Data;
using AnimeStore.Api.Entities;
using AnimeStore.Api.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace AnimeStore.Api.Services;

public partial class OrderService(AnimeStoreDbContext db)
{
    public async Task<OrderDto> CreateAsync(
        CreateOrderRequest request,
        Guid? userId,
        CancellationToken cancellationToken)
    {
        var errors = Validate(request);
        if (errors.Count > 0)
        {
            throw new AppException(errors);
        }

        if (request.Items.Count == 0)
        {
            throw new AppException(StatusCodes.Status400BadRequest, "Đơn hàng phải có ít nhất một sản phẩm.");
        }

        var requestedItems = request.Items
            .GroupBy(item => item.ProductId)
            .Select(group => new CreateOrderItem(group.Key, group.Sum(item => item.Quantity)))
            .ToList();

        if (requestedItems.Any(item => item.Quantity <= 0))
        {
            throw new AppException(StatusCodes.Status400BadRequest, "Số lượng sản phẩm không hợp lệ.");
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
                throw new AppException(StatusCodes.Status400BadRequest, "Có sản phẩm không tồn tại hoặc đã ngừng bán.");
            }

            if (product.Stock < item.Quantity)
            {
                throw new AppException(
                    StatusCodes.Status409Conflict,
                    product.Stock == 0
                        ? $"Sản phẩm “{product.Name}” đã hết hàng."
                        : $"Sản phẩm “{product.Name}” chỉ còn {product.Stock} sản phẩm.");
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
            Code = $"AS{DateTime.UtcNow:yyMMdd}{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            CustomerName = request.CustomerName.Trim(),
            Phone = request.Phone.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            Address = request.Address.Trim(),
            Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim(),
            Total = orderItems.Sum(item => item.UnitPrice * item.Quantity),
            Status = OrderStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow,
            UserId = userId,
            Items = orderItems,
        };

        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);

        return MapOrder(order);
    }

    public Task<List<MyOrderSummaryDto>> GetMyOrdersAsync(Guid userId, CancellationToken cancellationToken) =>
        db.Orders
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

    public async Task<OrderDto> GetOrderAsync(string code, CancellationToken cancellationToken)
    {
        var normalizedCode = code.Trim().ToUpperInvariant();

        return await db.Orders
            .AsNoTracking()
            .Where(order => order.Code == normalizedCode)
            .Select(ToDto)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Không tìm thấy đơn hàng.");
    }

    public async Task<PagedResult<AdminOrderSummaryDto>> GetAdminOrdersAsync(
        string? status,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Orders.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var parsedStatus))
        {
            query = query.Where(order => order.Status == parsedStatus);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(order =>
                order.Code.ToLower().Contains(term) ||
                order.CustomerName.ToLower().Contains(term) ||
                order.Phone.Contains(term));
        }

        var totalItems = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(order => order.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(order => new AdminOrderSummaryDto(
                order.Id,
                order.Code,
                order.CustomerName,
                order.Phone,
                order.Total,
                order.Status.ToString(),
                order.CreatedAt,
                order.Items.Count))
            .ToListAsync(cancellationToken);

        return new PagedResult<AdminOrderSummaryDto>(items, page, pageSize, totalItems);
    }

    public async Task<AdminOrderDto> GetAdminOrderAsync(int id, CancellationToken cancellationToken) =>
        await db.Orders
            .AsNoTracking()
            .Where(order => order.Id == id)
            .Select(order => new AdminOrderDto(
                order.Id,
                order.Code,
                order.CustomerName,
                order.Phone,
                order.Email,
                order.Address,
                order.Note,
                order.Total,
                order.Status.ToString(),
                order.CreatedAt,
                order.User == null ? null : order.User.Email,
                order.Items
                    .Select(item => new OrderItemDto(
                        item.ProductName,
                        item.UnitPrice,
                        item.Quantity,
                        item.UnitPrice * item.Quantity))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw new AppException(StatusCodes.Status404NotFound);

    public async Task<(int Id, OrderStatus Status, bool Changed)> UpdateStatusAsync(
        int id,
        UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<OrderStatus>(request.Status, ignoreCase: true, out var newStatus) ||
            !Enum.IsDefined(newStatus))
        {
            throw new AppException(new Dictionary<string, string[]>
            {
                [nameof(request.Status)] = ["Trạng thái không hợp lệ."],
            });
        }

        var order = await db.Orders
            .Include(order => order.Items)
            .FirstOrDefaultAsync(order => order.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound);

        if (order.Status == newStatus)
        {
            return (order.Id, order.Status, false);
        }

        if (order.Status == OrderStatus.Cancelled || newStatus == OrderStatus.Cancelled)
        {
            var productIds = order.Items.Select(item => item.ProductId).Distinct().ToList();

            var products = await db.Products
                .Where(product => productIds.Contains(product.Id))
                .ToDictionaryAsync(product => product.Id, cancellationToken);

            if (newStatus == OrderStatus.Cancelled)
            {
                foreach (var item in order.Items)
                {
                    if (products.TryGetValue(item.ProductId, out var product))
                    {
                        product.Stock += item.Quantity;
                    }
                }
            }
            else
            {
                foreach (var item in order.Items)
                {
                    if (!products.TryGetValue(item.ProductId, out var product))
                    {
                        throw new AppException(
                            StatusCodes.Status409Conflict,
                            $"Sản phẩm “{item.ProductName}” không còn tồn tại để mở lại đơn.");
                    }

                    if (product.Stock < item.Quantity)
                    {
                        throw new AppException(
                            StatusCodes.Status409Conflict,
                            $"Sản phẩm “{item.ProductName}” chỉ còn {product.Stock} sản phẩm, không đủ để mở lại đơn.");
                    }
                }

                foreach (var item in order.Items)
                {
                    products[item.ProductId].Stock -= item.Quantity;
                }
            }
        }

        order.Status = newStatus;
        await db.SaveChangesAsync(cancellationToken);

        return (order.Id, order.Status, true);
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

    private static readonly Expression<Func<Order, OrderDto>> ToDto = order => new OrderDto(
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

    private static readonly Func<Order, OrderDto> MapOrder = ToDto.Compile();

    [GeneratedRegex(@"^0\d{9}$")]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();
}
