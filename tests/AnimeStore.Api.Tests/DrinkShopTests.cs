using System.Net;
using System.Net.Http.Json;
using AnimeStore.Api.Drinks.Contracts;
using Koi.Web.Models;

namespace AnimeStore.Api.Tests;

public class DrinkShopTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Gui_lai_don_cung_ma_chi_tao_mot_don()
    {
        using var client = factory.CreateClient();
        var menu = await client.GetFromJsonAsync<DrinkMenuResponse>("/api/drinks/menu");
        var drink = menu!.Drinks.First(drink => drink.Price > 0);
        var token = await client.GetFromJsonAsync<DrinkCustomerToken>("/api/drinks/token");

        var order = new CheckoutViewModel
        {
            OrderId = Guid.NewGuid(),
            StoreId = menu.Stores[0].Id,
            CustomerToken = token!.CustomerToken,
            CustomerName = "Khách kiểm thử",
            CustomerPhone = "0901234567",
            Fulfillment = FulfillmentMethod.Pickup,
            Items = [new CartItem { DrinkId = drink.Id, Quantity = 2, Price = drink.Price!.Value - 1 }],
        };

        using var wrongPrice = await client.PostAsJsonAsync("/api/drinks/checkout", order);
        Assert.Equal(HttpStatusCode.BadRequest, wrongPrice.StatusCode);
        Assert.Contains("ORDER_PRICE_CHANGED", await wrongPrice.Content.ReadAsStringAsync());

        order.Items[0].Price = drink.Price.Value;

        using var first = await client.PostAsJsonAsync("/api/drinks/checkout", order);
        using var repeated = await client.PostAsJsonAsync("/api/drinks/checkout", order);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, repeated.StatusCode);
        Assert.Equal(order.OrderId, (await first.Content.ReadFromJsonAsync<DrinkReceipt>())!.OrderId);
        Assert.Equal(order.OrderId, (await repeated.Content.ReadFromJsonAsync<DrinkReceipt>())!.OrderId);

        using var response = await client.PostAsJsonAsync("/api/drinks/history", token);
        var history = await response.Content.ReadFromJsonAsync<List<DrinkOrderDetails>>();
        var saved = Assert.Single(history!);
        Assert.Equal(order.OrderId, saved.Id);
        Assert.Equal(drink.Price * 2, saved.Total);

        using var admin = await factory.CreateAdminClientAsync();
        var statusUrl = $"/api/admin/drink-orders/{saved.Id}/status";
        using var invalid = await admin.PatchAsJsonAsync(statusUrl, new DrinkStatusChange(OrderStatus.New, OrderStatus.Completed));
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        using var accepted = await admin.PatchAsJsonAsync(statusUrl, new DrinkStatusChange(OrderStatus.New, OrderStatus.Preparing));
        Assert.Equal(HttpStatusCode.NoContent, accepted.StatusCode);
        using var stale = await admin.PatchAsJsonAsync(statusUrl, new DrinkStatusChange(OrderStatus.New, OrderStatus.Cancelled));
        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
    }
}
