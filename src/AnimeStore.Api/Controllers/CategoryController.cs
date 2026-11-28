using Microsoft.AspNetCore.Mvc;
using AnimeStore.Api.Services;

namespace AnimeStore.Api.Controllers;

[ApiController]
[Route("api/categories")]
[Tags("Danh mục")]
public class CategoryController(CategoryService categories) : ControllerBase
{
    [HttpGet("", Name = "GetCategories")]
    [EndpointSummary("Lấy danh sách danh mục kèm số lượng sản phẩm")]
    public async Task<IActionResult> GetCategories(CancellationToken cancellationToken) =>
        Ok(await categories.GetCategoriesAsync(cancellationToken));
}
