using System.Net;
using System.Net.Http.Json;
using AnimeStore.Api.Contracts;

namespace AnimeStore.Api.Tests;

public class CatalogTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Danh_sach_san_pham_phan_trang_va_loc_theo_danh_muc()
    {
        var client = factory.CreateClient();

        var result = await client.GetFromJsonAsync<PagedResult<ProductSummaryDto>>(
            "/api/products?category=figure-mo-hinh&page=1&pageSize=2");

        Assert.NotNull(result);
        Assert.NotEmpty(result.Items);
        Assert.True(result.Items.Count <= 2);
        Assert.All(result.Items, item => Assert.Equal("figure-mo-hinh", item.CategorySlug));
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/products/khong-ton-tai")).StatusCode);
    }
}
