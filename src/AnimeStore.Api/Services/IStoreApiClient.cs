using AnimeStore.Api.Models;

namespace AnimeStore.Api.Services;

public interface IStoreApiClient
{
    Task<PagedResult<ProductSummary>> GetProductsAsync(
        string? search = null,
        string? category = null,
        bool? featured = null,
        int page = 1,
        int pageSize = 12,
        CancellationToken cancellationToken = default);

    Task<ProductDetails?> GetProductAsync(string slug, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default);

    Task<Order> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);

    Task<Order?> GetOrderAsync(string code, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MyOrderSummary>> GetMyOrdersAsync(CancellationToken cancellationToken = default);
}
