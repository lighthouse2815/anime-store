using AnimeStore.Api.Contracts;
using AnimeStore.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStore.Api.Controllers;

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/admin/categories")]
[Tags("Quản trị danh mục")]
public class AdminCategoryController(CategoryService categories) : ControllerBase
{
    [HttpGet("", Name = "AdminGetCategories")]
    [EndpointSummary("Danh sách danh mục cho quản trị")]
    public async Task<IActionResult> GetCategories(CancellationToken cancellationToken) =>
        Ok(await categories.GetAdminCategoriesAsync(cancellationToken));

    [HttpPost("", Name = "AdminCreateCategory")]
    [EndpointSummary("Thêm danh mục mới")]
    public async Task<IActionResult> CreateCategory(
        CategoryUpsertRequest request,
        CancellationToken cancellationToken)
    {
        var category = await categories.CreateAsync(request, cancellationToken);
        return Created($"/api/admin/categories/{category.Id}", category);
    }

    [HttpPut("{id:int}", Name = "AdminUpdateCategory")]
    [EndpointSummary("Cập nhật danh mục")]
    public async Task<IActionResult> UpdateCategory(
        int id,
        CategoryUpsertRequest request,
        CancellationToken cancellationToken) =>
        Ok(await categories.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:int}", Name = "AdminDeleteCategory")]
    [EndpointSummary("Xoá danh mục khi chưa có sản phẩm")]
    public async Task<IActionResult> DeleteCategory(int id, CancellationToken cancellationToken)
    {
        await categories.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
