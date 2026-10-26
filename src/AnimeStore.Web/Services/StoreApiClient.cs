using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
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

    public async Task<Order> CreateOrderAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("api/orders", request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                await ReadErrorMessageAsync(response, cancellationToken));
        }

        return await response.Content.ReadFromJsonAsync<Order>(cancellationToken)
            ?? throw new InvalidOperationException("Không nhận được thông tin đơn hàng.");
    }

    public async Task<Order?> GetOrderAsync(
        string code,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            $"api/orders/{Uri.EscapeDataString(code)}",
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Order>(cancellationToken);
    }

    public async Task<IReadOnlyList<MyOrderSummary>> GetMyOrdersAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("api/orders/mine", cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return [];
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<MyOrderSummary>>(cancellationToken)
            ?? [];
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {        try
        {
            using var document = JsonDocument.Parse(
                await response.Content.ReadAsStringAsync(cancellationToken));

            var root = document.RootElement;

            if (root.TryGetProperty("message", out var message) &&
                message.GetString() is { Length: > 0 } text)
            {
                return text;
            }

            if (root.TryGetProperty("errors", out var errors) &&
                errors.ValueKind == JsonValueKind.Object)
            {
                var firstError = errors
                    .EnumerateObject()
                    .SelectMany(property => property.Value.EnumerateArray())
                    .Select(value => value.GetString())
                    .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));

                if (firstError is not null)
                {
                    return firstError;
                }
            }
        }
        catch (JsonException)
        {
            // Bỏ qua và dùng thông báo mặc định bên dưới.
        }

        return "Không thể tạo đơn hàng. Vui lòng thử lại.";
    }
}
