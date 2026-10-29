using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using AnimeStore.Api.Models;

namespace AnimeStore.Api.Services;

public interface IAdminApiClient
{
    Task<PagedResult<AdminProduct>> GetProductsAsync(
        string? search = null,
        int? categoryId = null,
        bool? active = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<AdminProduct?> GetProductAsync(int id, CancellationToken cancellationToken = default);

    Task<AdminProduct> CreateProductAsync(ProductFormModel form, CancellationToken cancellationToken = default);

    Task<AdminProduct> UpdateProductAsync(int id, ProductFormModel form, CancellationToken cancellationToken = default);

    Task UpdateStockAsync(int id, int stock, CancellationToken cancellationToken = default);

    Task DeleteProductAsync(int id, CancellationToken cancellationToken = default);

    Task<string> UploadImageAsync(
        Stream stream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AdminCategory>> GetCategoriesAsync(CancellationToken cancellationToken = default);

    Task<AdminCategory> CreateCategoryAsync(CategoryFormModel form, CancellationToken cancellationToken = default);

    Task<AdminCategory> UpdateCategoryAsync(int id, CategoryFormModel form, CancellationToken cancellationToken = default);

    Task DeleteCategoryAsync(int id, CancellationToken cancellationToken = default);

    Task<PagedResult<AdminOrderSummary>> GetOrdersAsync(
        string? status = null,
        string? search = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<AdminOrder?> GetOrderAsync(int id, CancellationToken cancellationToken = default);

    Task UpdateOrderStatusAsync(int id, string status, CancellationToken cancellationToken = default);
}

public class AdminApiClient(HttpClient httpClient) : IAdminApiClient
{
    public async Task<PagedResult<AdminProduct>> GetProductsAsync(
        string? search = null,
        int? categoryId = null,
        bool? active = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string> { $"page={page}", $"pageSize={pageSize}" };

        if (!string.IsNullOrWhiteSpace(search))
        {
            query.Add($"search={Uri.EscapeDataString(search.Trim())}");
        }

        if (categoryId is > 0)
        {
            query.Add($"categoryId={categoryId}");
        }

        if (active is not null)
        {
            query.Add($"active={active.Value.ToString().ToLowerInvariant()}");
        }

        return await GetAsync<PagedResult<AdminProduct>>(
            $"api/admin/products?{string.Join('&', query)}",
            cancellationToken)
            ?? new PagedResult<AdminProduct>([], page, pageSize, 0);
    }

    public Task<AdminProduct?> GetProductAsync(int id, CancellationToken cancellationToken = default)
        => GetAsync<AdminProduct>($"api/admin/products/{id}", cancellationToken);

    public Task<AdminProduct> CreateProductAsync(
        ProductFormModel form,
        CancellationToken cancellationToken = default)
        => SendAsync<AdminProduct>(HttpMethod.Post, "api/admin/products", ToRequest(form), cancellationToken);

    public Task<AdminProduct> UpdateProductAsync(
        int id,
        ProductFormModel form,
        CancellationToken cancellationToken = default)
        => SendAsync<AdminProduct>(HttpMethod.Put, $"api/admin/products/{id}", ToRequest(form), cancellationToken);

    public async Task UpdateStockAsync(int id, int stock, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PatchAsJsonAsync(
            $"api/admin/products/{id}/stock",
            new UpdateStockRequest(stock),
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task DeleteProductAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync($"api/admin/products/{id}", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task<string> UploadImageAsync(
        Stream stream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        using var content = new MultipartFormDataContent();
        var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        content.Add(fileContent, "file", fileName);

        using var response = await httpClient.PostAsync("api/admin/products/image", content, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        var payload = await response.Content.ReadFromJsonAsync<UploadImageResponse>(cancellationToken)
            ?? throw new ApiException("Không nhận được đường dẫn ảnh.", response.StatusCode);

        return payload.Url;
    }

    public async Task<IReadOnlyList<AdminCategory>> GetCategoriesAsync(
        CancellationToken cancellationToken = default)
        => await GetAsync<List<AdminCategory>>("api/admin/categories", cancellationToken) ?? [];

    public Task<AdminCategory> CreateCategoryAsync(
        CategoryFormModel form,
        CancellationToken cancellationToken = default)
        => SendAsync<AdminCategory>(HttpMethod.Post, "api/admin/categories", ToRequest(form), cancellationToken);

    public Task<AdminCategory> UpdateCategoryAsync(
        int id,
        CategoryFormModel form,
        CancellationToken cancellationToken = default)
        => SendAsync<AdminCategory>(HttpMethod.Put, $"api/admin/categories/{id}", ToRequest(form), cancellationToken);

    public async Task DeleteCategoryAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync($"api/admin/categories/{id}", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task<PagedResult<AdminOrderSummary>> GetOrdersAsync(
        string? status = null,
        string? search = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string> { $"page={page}", $"pageSize={pageSize}" };

        if (!string.IsNullOrWhiteSpace(status))
        {
            query.Add($"status={Uri.EscapeDataString(status)}");
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query.Add($"search={Uri.EscapeDataString(search.Trim())}");
        }

        return await GetAsync<PagedResult<AdminOrderSummary>>(
            $"api/admin/orders?{string.Join('&', query)}",
            cancellationToken)
            ?? new PagedResult<AdminOrderSummary>([], page, pageSize, 0);
    }

    public Task<AdminOrder?> GetOrderAsync(int id, CancellationToken cancellationToken = default)
        => GetAsync<AdminOrder>($"api/admin/orders/{id}", cancellationToken);

    public async Task UpdateOrderStatusAsync(
        int id,
        string status,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PatchAsJsonAsync(
            $"api/admin/orders/{id}/status",
            new UpdateOrderStatusRequest(status),
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    private async Task<T?> GetAsync<T>(string url, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(url, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return default;
        }

        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
    }

    private async Task<T> SendAsync<T>(
        HttpMethod method,
        string url,
        object payload,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, url)
        {
            Content = JsonContent.Create(payload),
        };

        using var response = await httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
            ?? throw new ApiException("Không nhận được dữ liệu từ máy chủ.", response.StatusCode);
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            throw await ApiException.CreateAsync(response, cancellationToken);
        }
    }

    private static object ToRequest(ProductFormModel form) => new
    {
        name = form.Name,
        slug = form.Slug,
        description = form.Description,
        price = form.Price,
        originalPrice = form.OriginalPrice,
        stock = form.Stock,
        imageUrl = form.ImageUrl,
        series = form.Series,
        rating = form.Rating,
        isFeatured = form.IsFeatured,
        isActive = form.IsActive,
        categoryId = form.CategoryId,
    };

    private static object ToRequest(CategoryFormModel form) => new
    {
        name = form.Name,
        slug = form.Slug,
        description = form.Description,
        displayOrder = form.DisplayOrder,
    };
}
