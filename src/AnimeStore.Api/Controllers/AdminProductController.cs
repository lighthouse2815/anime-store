using AnimeStore.Api.Contracts;
using AnimeStore.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStore.Api.Controllers;

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/admin/products")]
[Tags("Quản trị sản phẩm")]
public class AdminProductController(ProductService products, ImageUploadService images) : ControllerBase
{
    [HttpGet("", Name = "AdminGetProducts")]
    [EndpointSummary("Danh sách sản phẩm cho quản trị (gồm cả ngừng bán)")]
    public async Task<IActionResult> GetProducts(
        string? search,
        int? categoryId,
        bool? active,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        Ok(await products.GetAdminProductsAsync(search, categoryId, active, page, pageSize, cancellationToken));

    [HttpGet("{id:int}", Name = "AdminGetProduct")]
    [EndpointSummary("Chi tiết sản phẩm theo id")]
    public async Task<IActionResult> GetProduct(int id, CancellationToken cancellationToken) =>
        Ok(await products.GetAdminProductAsync(id, cancellationToken));

    [HttpPost("", Name = "AdminCreateProduct")]
    [EndpointSummary("Thêm sản phẩm mới")]
    public async Task<IActionResult> CreateProduct(ProductUpsertRequest request, CancellationToken cancellationToken)
    {
        var product = await products.CreateAsync(request, cancellationToken);
        return Created($"/api/admin/products/{product.Id}", product);
    }

    [HttpPut("{id:int}", Name = "AdminUpdateProduct")]
    [EndpointSummary("Cập nhật sản phẩm")]
    public async Task<IActionResult> UpdateProduct(
        int id,
        ProductUpsertRequest request,
        CancellationToken cancellationToken) =>
        Ok(await products.UpdateAsync(id, request, cancellationToken));

    [HttpPatch("{id:int}/stock", Name = "AdminUpdateStock")]
    [EndpointSummary("Cập nhật nhanh tồn kho")]
    public async Task<IActionResult> UpdateStock(
        int id,
        UpdateStockRequest request,
        CancellationToken cancellationToken)
    {
        var product = await products.UpdateStockAsync(id, request, cancellationToken);
        return Ok(new { product.Id, product.Stock });
    }

    [HttpDelete("{id:int}", Name = "AdminDeleteProduct")]
    [EndpointSummary("Ngừng bán sản phẩm (xoá mềm)")]
    public async Task<IActionResult> DeleteProduct(int id, CancellationToken cancellationToken)
    {
        await products.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("image", Name = "AdminUploadProductImage")]
    [EndpointSummary("Tải ảnh sản phẩm lên thư mục wwwroot/uploads")]
    public async Task<IActionResult> UploadImage([FromForm] IFormFile file, CancellationToken cancellationToken) =>
        Ok(await images.UploadAsync(file, cancellationToken));
}
