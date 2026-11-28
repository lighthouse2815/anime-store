using System.Net;

namespace AnimeStore.Api.Tests;

public class WebTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Trang_chu_va_api_cung_hoat_dong()
    {
        var client = factory.CreateClient();

        var page = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Contains("Thực đơn đồ uống", await page.Content.ReadAsStringAsync());

        var api = await client.GetAsync("/api/categories");
        Assert.Equal(HttpStatusCode.OK, api.StatusCode);

        var cart = await client.GetAsync("/js/drink-cart.js");
        Assert.Equal(HttpStatusCode.OK, cart.StatusCode);

        var css = await client.GetAsync("/drink-shop.css");
        Assert.Equal(HttpStatusCode.OK, css.StatusCode);
        Assert.StartsWith("text/css", css.Content.Headers.ContentType?.ToString());
    }
}
