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
        Assert.Contains("Mang thế giới anime", await page.Content.ReadAsStringAsync());

        var api = await client.GetAsync("/api/categories");
        Assert.Equal(HttpStatusCode.OK, api.StatusCode);

        var bootstrap = await client.GetAsync("/lib/bootstrap/bootstrap.min.css");
        Assert.Equal(HttpStatusCode.OK, bootstrap.StatusCode);

        var css = await client.GetAsync("/app.css");
        Assert.Equal(HttpStatusCode.OK, css.StatusCode);
        Assert.StartsWith("text/css", css.Content.Headers.ContentType?.ToString());
    }
}
