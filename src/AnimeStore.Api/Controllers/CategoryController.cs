using Microsoft.AspNetCore.Mvc;
using AnimeStore.Api.Contracts;
using AnimeStore.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace AnimeStore.Api.Controllers;

[ApiController]
[Route("api/categories")]
[Tags("Danh mục")]
public class CategoryController : ControllerBase
{
    [HttpGet("", Name = "GetCategories")]
    [EndpointSummary("Lấy danh sách danh mục kèm số lượng sản phẩm")]
    public async Task<IActionResult> GetCategories(
        [FromServices] AnimeStoreDbContext db,
        CancellationToken cancellationToken)
    {
        var categories = await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryDto(
                c.Id,
                c.Name,
                c.Slug,
                c.Description,
                c.Products.Count(p => p.IsActive)))
            .ToListAsync(cancellationToken);

        return Ok(categories);
    }
}
