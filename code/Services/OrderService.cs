using Koi.Web.Data;
using Koi.Web.Exceptions;
using Koi.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Koi.Web.Services;

public class OrderService(ApplicationDbContext database)
{
    public async Task<(List<Order> Orders, int Page, int PageCount)> GetAdminListAsync(OrderStatus? status, int page)
    {
        var query = database.Orders.AsNoTracking();
        if (status.HasValue)
            query = query.Where(order => order.Status == status);

        return await GetPageAsync(query, page);
    }

    public Task<List<Order>> GetCustomerListAsync(Guid customerId) =>
        database.Orders.AsNoTracking()
            .Where(order => order.CustomerId == customerId)
            .Include(order => order.Items)
            .OrderByDescending(order => order.CreatedAt)
            .ThenBy(order => order.Id)
            .ToListAsync();

    private static async Task<(List<Order> Orders, int Page, int PageCount)> GetPageAsync(IQueryable<Order> query, int page)
    {
        const int pageSize = 25;
        var pageCount = Math.Max(1, (int)Math.Ceiling(await query.CountAsync() / (double)pageSize));
        page = Math.Clamp(page, 1, pageCount);

        var orders = await query.OrderByDescending(order => order.CreatedAt)
            .ThenBy(order => order.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (orders, page, pageCount);
    }

    public Task<Order?> GetDetailsAsync(Guid id) =>
        database.Orders.AsNoTracking().Include(order => order.Items)
            .SingleOrDefaultAsync(order => order.Id == id);

    public static IReadOnlyList<OrderStatus> NextStatuses(OrderStatus current) => current switch
    {
        OrderStatus.New => [OrderStatus.Preparing, OrderStatus.Cancelled],
        OrderStatus.Preparing => [OrderStatus.Completed, OrderStatus.Cancelled],
        _ => [],
    };

    public async Task<bool> ChangeStatusAsync(Guid id, OrderStatus current, OrderStatus next)
    {
        if (!NextStatuses(current).Contains(next))
            return false;

        var updated = await database.Orders.Where(order => order.Id == id && order.Status == current)
            .ExecuteUpdateAsync(setters => setters.SetProperty(order => order.Status, next));

        return updated == 1;
    }

    public Task<List<CartLine>> GetCartLinesAsync(Guid[] drinkIds) =>
        database.Drinks.AsNoTracking()
            .Where(drink => drinkIds.Contains(drink.Id) && drink.Price > 0)
            .Select(drink => new CartLine(drink.Id, drink.Name, drink.Price!.Value))
            .ToListAsync();

    public async Task<Guid> CheckoutAsync(CheckoutViewModel checkout, Guid customerId)
    {
        if (checkout.Items.Count == 0)
            throw new AppException(ErrorCode.ORDER_CART_EMPTY);

        var drinkIds = checkout.Items.Select(item => item.DrinkId)
                                     .Distinct()
                                     .ToArray();

        if (checkout.OrderId == Guid.Empty ||
            checkout.Items.Count > CheckoutViewModel.MaxItems ||
            drinkIds.Length != checkout.Items.Count ||
            checkout.Items.Any(item => item.Quantity is < 1 or > CartItem.MaxQuantity))
            throw new AppException(ErrorCode.ORDER_CART_INVALID);

        var previousOrder = await database.Orders
            .Where(order => order.Id == checkout.OrderId)
            .Select(order => new { order.CustomerId })
            .SingleOrDefaultAsync();

        if (previousOrder != null)
        {
            if (previousOrder.CustomerId != customerId)
                throw new AppException(ErrorCode.DATA_CONFLICT);
            return checkout.OrderId;
        }

        if (!Enum.IsDefined(checkout.Fulfillment))
            throw new AppException( ErrorCode.ORDER_FULFILLMENT_INVALID);

        if (checkout.Fulfillment == FulfillmentMethod.Delivery && string.IsNullOrWhiteSpace(checkout.DeliveryAddress))
            throw new AppException(ErrorCode.ORDER_ADDRESS_REQUIRED);

        var drinks = (await GetCartLinesAsync(drinkIds)).ToDictionary(drink => drink.DrinkId);

        if (drinks.Count != drinkIds.Length)
            throw new AppException( ErrorCode.ORDER_DRINK_UNAVAILABLE);

        if (checkout.Items.Any(item => item.Price != drinks[item.DrinkId].Price))
            throw new AppException( ErrorCode.ORDER_PRICE_CHANGED);

        var order = new Order
        {
            Id = checkout.OrderId,
            CustomerId = customerId,
            CustomerName = checkout.CustomerName.Trim(),
            CustomerPhone = checkout.CustomerPhone.Trim(),
            Fulfillment = checkout.Fulfillment,
            DeliveryAddress = checkout.Fulfillment == FulfillmentMethod.Delivery ? checkout.DeliveryAddress!.Trim() : "",
            Note = checkout.Note?.Trim() ?? "",
            Items = checkout.Items.Select(item =>
            {
                var drink = drinks[item.DrinkId];
                return new OrderItem
                {
                    DrinkId = item.DrinkId,
                    DrinkName = drink.Name,
                    UnitPrice = drink.Price,
                    Quantity = item.Quantity
                };
            }).ToList()
        };

        database.Orders.Add(order);

        await database.SaveChangesAsync();

        return order.Id;
    }
}
