using Koi.Web.Models;

namespace AnimeStore.Api.Drinks.Contracts;

public record DrinkOption(Guid Id, string Name, string Image, string Description, string CategoryName, decimal? Price);

public record DrinkCategoryOption(Guid Id, string Name);

public record DrinkStoreOption(Guid Id, string Name, string Address, string Hours);

public record DrinkMenuResponse(
    IReadOnlyList<DrinkOption> Drinks,
    IReadOnlyList<DrinkCategoryOption> Categories,
    IReadOnlyList<DrinkStoreOption> Stores,
    int Page,
    int DrinkCount,
    bool HasMoreDrinks);

public record DrinkCustomerToken(string CustomerToken);

public record DrinkReceipt(Guid OrderId, string ConfirmationUrl);

public record DrinkOrderLine(string Name, decimal Price, int Quantity);

public record DrinkOrderDetails(
    Guid Id,
    string StoreName,
    string StoreAddress,
    string CustomerName,
    string CustomerPhone,
    FulfillmentMethod Fulfillment,
    string DeliveryAddress,
    string Note,
    OrderStatus Status,
    DateTime CreatedAt,
    IReadOnlyList<DrinkOrderLine> Items)
{
    public decimal Total => Items.Sum(item => item.Price * item.Quantity);

    public static DrinkOrderDetails FromOrder(Order order) => new(
        order.Id,
        order.StoreName,
        order.StoreAddress,
        order.CustomerName,
        order.CustomerPhone,
        order.Fulfillment,
        order.DeliveryAddress,
        order.Note,
        order.Status,
        order.CreatedAt,
        order.Items.Select(item => new DrinkOrderLine(item.DrinkName, item.UnitPrice, item.Quantity)).ToList());
}

public record DrinkAdminOrders(
    IReadOnlyList<DrinkOrderDetails> Orders,
    IReadOnlyList<DrinkStoreOption> Stores,
    int Page,
    int PageCount);

public record DrinkStatusChange(OrderStatus Current, OrderStatus Next);

public record AdminDrink(
    Guid Id, Guid CategoryId, string Name, string Description, string Image,
    decimal? Price, int SortOrder, int Revision, string CategoryName);

public record AdminDrinkPage(IReadOnlyList<AdminDrink> Drinks, int Page, int PageCount);
