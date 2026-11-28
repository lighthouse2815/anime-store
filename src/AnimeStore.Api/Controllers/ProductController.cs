using AnimeStore.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStore.Api.Controllers;

[ApiController]
[Route("api/products")]
[Tags("Sản phẩm")]
public class ProductController(ProductService products) : ControllerBase
{
    [HttpGet("", Name = "GetProducts")]
    [EndpointSummary("Lấy danh sách sản phẩm có tìm kiếm, lọc và phân trang")]
    public async Task<IActionResult> GetProducts(
        string? search,
        string? category,
        bool? featured,
        int page = 1,
        int pageSize = 12,
        CancellationToken cancellationToken = default) =>
        Ok(await products.GetProductsAsync(search, category, featured, page, pageSize, cancellationToken));

    [HttpGet("{slug}", Name = "GetProductBySlug")]
    [EndpointSummary("Lấy chi tiết sản phẩm theo slug")]
    public async Task<IActionResult> GetProductBySlug(string slug, CancellationToken cancellationToken) =>
        Ok(await products.GetProductBySlugAsync(slug, cancellationToken));
}
