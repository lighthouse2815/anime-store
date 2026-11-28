using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AnimeStore.Api.Contracts;
using AnimeStore.Api.Entities;

namespace AnimeStore.Api.Tests;

public class OrderTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Dat_hang_gan_voi_tai_khoan_va_hien_trong_my_orders()
    {
        var customer = factory.CreateClient();
        var auth = await customer.RegisterCustomerAsync();
        customer.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.Token);

        var publicProduct = await customer.GetFromJsonAsync<ProductDetailDto>(
            "/api/products/figure-gojo-satoru-hidden-inventory");

        var orderResponse = await customer.PostAsJsonAsync(
            "/api/orders",
            new CreateOrderRequest(
                "Khách Kiểm Thử",
                "0901234567",
                auth.User.Email,
                "123 Nguyễn Trãi, Quận 1, TP. Hồ Chí Minh",
                "Giao giờ hành chính",
                [new CreateOrderItem(1, 1)]));

        Assert.Equal(HttpStatusCode.Created, orderResponse.StatusCode);
        var order = await orderResponse.Content.ReadFromJsonAsync<OrderDto>();
        Assert.NotNull(order);

        var mine = await customer.GetFromJsonAsync<List<MyOrderSummaryDto>>("/api/orders/mine");
        Assert.NotNull(mine);
        Assert.Contains(mine!, item => item.Code == order!.Code);

        var admin = await factory.CreateAdminClientAsync();
        var adminOrders = await admin.GetFromJsonAsync<PagedResult<AdminOrderSummaryDto>>(
            $"/api/admin/orders?search={order!.Code}");

        var summary = Assert.Single(adminOrders!.Items);
        Assert.Equal("Pending", summary.Status);

        var detail = await admin.GetFromJsonAsync<AdminOrderDto>($"/api/admin/orders/{summary.Id}");
        Assert.NotNull(detail);
        Assert.Equal(auth.User.Email, detail!.UserEmail);
        Assert.Single(detail.Items);

        var statusResponse = await admin.PatchAsJsonAsync(
            $"/api/admin/orders/{summary.Id}/status",
            new UpdateOrderStatusRequest("Confirmed"));

        Assert.Equal(HttpStatusCode.OK, statusResponse.StatusCode);

        var updated = await customer.GetFromJsonAsync<OrderDto>($"/api/orders/{order.Code}");
        Assert.Equal("Confirmed", updated!.Status);

        // Huỷ đơn phải hoàn lại tồn kho.
        var cancel = await admin.PatchAsJsonAsync(
            $"/api/admin/orders/{summary.Id}/status",
            new UpdateOrderStatusRequest("Cancelled"));

        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);

        var repeatedCancel = await admin.PatchAsJsonAsync(
            $"/api/admin/orders/{summary.Id}/status",
            new UpdateOrderStatusRequest("Cancelled"));

        Assert.Equal(HttpStatusCode.OK, repeatedCancel.StatusCode);
        var repeatedResult = await repeatedCancel.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal((int)OrderStatus.Cancelled, repeatedResult.GetProperty("status").GetInt32());

        var afterCancel = await customer.GetFromJsonAsync<ProductDetailDto>(
            "/api/products/figure-gojo-satoru-hidden-inventory");

        Assert.Equal(publicProduct!.Stock, afterCancel!.Stock);

        var reopen = await admin.PatchAsJsonAsync(
            $"/api/admin/orders/{summary.Id}/status",
            new UpdateOrderStatusRequest("Confirmed"));

        Assert.Equal(HttpStatusCode.OK, reopen.StatusCode);
        var afterReopen = await customer.GetFromJsonAsync<ProductDetailDto>(
            "/api/products/figure-gojo-satoru-hidden-inventory");
        Assert.Equal(publicProduct.Stock - 1, afterReopen!.Stock);
    }

    [Fact]
    public async Task My_orders_yeu_cau_dang_nhap()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/orders/mine");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
