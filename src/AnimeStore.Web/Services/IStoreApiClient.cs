using AnimeStore.Web.Models;

namespace AnimeStore.Web.Services;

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
}
