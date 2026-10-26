using System.Net;
using System.Net.Http.Json;
using AnimeStore.Web.Models;

namespace AnimeStore.Web.Services;

public class StoreApiClient(HttpClient httpClient) : IStoreApiClient
{
    public async Task<PagedResult<ProductSummary>> GetProductsAsync(
        string? search = null,
        string? category = null,
        bool? featured = null,
        int page = 1,
        int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>
        {
            $"page={page}",
            $"pageSize={pageSize}",
        };

        if (!string.IsNullOrWhiteSpace(search))
        {
            query.Add($"search={Uri.EscapeDataString(search.Trim())}");
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query.Add($"category={Uri.EscapeDataString(category.Trim())}");
        }

        if (featured is not null)
        {
            query.Add($"featured={featured.Value.ToString().ToLowerInvariant()}");
        }

        var url = $"api/products?{string.Join('&', query)}";

        return await httpClient.GetFromJsonAsync<PagedResult<ProductSummary>>(url, cancellationToken)
            ?? new PagedResult<ProductSummary>([], page, pageSize, 0);
    }

    public async Task<ProductDetails?> GetProductAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            $"api/products/{Uri.EscapeDataString(slug)}",
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductDetails>(cancellationToken);
    }

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<Category>>("api/categories", cancellationToken)
            ?? [];
    }
}
