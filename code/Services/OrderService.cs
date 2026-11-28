using Koi.Web.Data;
using Koi.Web.Exceptions;
using Koi.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Koi.Web.Services;

public class OrderService(
    ApplicationDbContext database,
    StoreService storeService
)
{
    public async Task<(List<Order> Orders, int Page, int PageCount)> GetAdminListAsync(OrderStatus? status, int page)
    {
        var query = database.Orders.AsNoTracking();
        if (status.HasValue)
            query = query.Where(order => order.Status == status);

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

        var store = await storeService.GetStoreAcceptingOrdersAsync(checkout.StoreId);

        if (store == null)
            throw new AppException( ErrorCode.ORDER_BRANCH_UNAVAILABLE);

        var drinks = (await GetCartLinesAsync(drinkIds)).ToDictionary(drink => drink.DrinkId);

        if (drinks.Count != drinkIds.Length)
            throw new AppException( ErrorCode.ORDER_DRINK_UNAVAILABLE);

        if (checkout.Items.Any(item => drinks.TryGetValue(item.DrinkId, out var drink) && item.Price != drink.Price))
            throw new AppException( ErrorCode.ORDER_PRICE_CHANGED);

        var order = new Order
        {
            Id = checkout.OrderId,
            CustomerId = customerId,
            StoreId = store!.Id,
            StoreName = store.Name,
            StoreAddress = store.Address,
            CustomerName = checkout.CustomerName.Trim(),
            CustomerPhone = checkout.CustomerPhone.Trim(),
            Fulfillment = checkout.Fulfillment,
            DeliveryAddress = checkout.Fulfillment == FulfillmentMethod.Delivery ? checkout.DeliveryAddress!.Trim() : "",
            Note = checkout.Note?.Trim() ?? "",
            Items = checkout.Items.Select(item => new OrderItem
            {
                DrinkId = item.DrinkId,
                DrinkName = drinks[item.DrinkId].Name,
                UnitPrice = drinks[item.DrinkId].Price,
                Quantity = item.Quantity
            }).ToList()
        };

        database.Orders.Add(order);

        await database.SaveChangesAsync();

        return order.Id;
    }

    public async Task<OrderingPageViewModel> GetPageAsync(Guid? categoryId, int page, string? search)
    {
        var stores = await storeService.GetStoresAcceptingOrdersAsync();

        var query = database.Drinks.AsNoTracking();

        if (categoryId.HasValue)
            query = query.Where(value => value.CategoryId == categoryId);

        search = search?.Trim();

        if (!string.IsNullOrEmpty(search))
        {
            var keyword = search.ToLowerInvariant();
            query = query.Where(value => value.Name.ToLower().Contains(keyword));
        }

        const int pageSize = 12;
        var drinkCount = await query.CountAsync();
        var pageCount = Math.Max(1, (int)Math.Ceiling(drinkCount / (double)pageSize));
        page = Math.Clamp(page, 1, pageCount);

        var drinks = await query
            .Include(value => value.Category)
            .OrderBy(value => value.Category.SortOrder)
            .ThenBy(value => value.CategoryId)
            .ThenBy(value => value.SortOrder)
            .ThenBy(value => value.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var categories = await database.Categories.AsNoTracking()
            .Where(value => value.Drinks.Any())
            .OrderBy(value => value.SortOrder)
            .ThenBy(value => value.Id)
            .ToListAsync();

        return new OrderingPageViewModel
        {
            Stores = stores,
            Drinks = drinks,
            CategoryId = categoryId,
            Search = search,
            Categories = categories,
            Page = page,
            DrinkCount = drinkCount,
            HasMoreDrinks = page < pageCount
        };
    }
}
