using Koi.Web.Models;
using Koi.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStore.Api.Drinks.Controllers;

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/admin/drink-catalog")]
[TypeFilter(typeof(DrinkExceptionFilter))]
public class AdminDrinkCatalogController(
    CategoryService categories,
    DrinkService drinks,
    StoreService stores,
    StoreCityService cities) : ControllerBase
{
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories() => Ok(await categories.GetListAsync());

    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory(CategoryEditViewModel request)
    {
        await categories.CreateAsync(request);
        return NoContent();
    }

    [HttpPut("categories/{id:guid}")]
    public async Task<IActionResult> UpdateCategory(Guid id, CategoryEditViewModel request)
    {
        request.Id = id;
        await categories.UpdateAsync(request);
        return NoContent();
    }

    [HttpDelete("categories/{id:guid}")]
    public async Task<IActionResult> DeleteCategory(Guid id)
    {
        await categories.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("drinks")]
    public async Task<IActionResult> GetDrinks(string? search, Guid categoryId = default, int page = 1)
    {
        var result = await drinks.GetListAsync(search, categoryId, page);
        return Ok(new
        {
            Drinks = result.Drinks.Select(drink => new
            {
                drink.Id, drink.CategoryId, drink.Name, drink.Description, drink.Image,
                drink.Price, drink.SortOrder, drink.Revision,
                CategoryName = drink.Category.Name,
            }),
            result.Page,
            result.PageCount,
        });
    }

    [HttpPost("drinks")]
    public async Task<IActionResult> CreateDrink(DrinkEditViewModel request)
    {
        await drinks.CreateAsync(request);
        return NoContent();
    }

    [HttpPut("drinks/{id:guid}")]
    public async Task<IActionResult> UpdateDrink(Guid id, DrinkEditViewModel request)
    {
        await drinks.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("drinks/{id:guid}")]
    public async Task<IActionResult> DeleteDrink(Guid id)
    {
        await drinks.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("stores")]
    public async Task<IActionResult> GetStores(string? search, int page = 1) =>
        Ok(await stores.GetListAsync(search, page));

    [HttpPost("stores")]
    public async Task<IActionResult> CreateStore(StoreEditViewModel request)
    {
        await stores.CreateAsync(request);
        return NoContent();
    }

    [HttpPut("stores/{id:guid}")]
    public async Task<IActionResult> UpdateStore(Guid id, StoreEditViewModel request)
    {
        await stores.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("stores/{id:guid}")]
    public async Task<IActionResult> DeleteStore(Guid id) =>
        await stores.DeleteAsync(id) ? NoContent() : NotFound();

    [HttpGet("cities")]
    public async Task<IActionResult> GetCities() => Ok(await cities.GetListAsync());

    [HttpPost("cities")]
    public async Task<IActionResult> CreateCity(GeographyEditViewModel request)
    {
        await cities.CreateAsync(request);
        return NoContent();
    }

    [HttpPut("cities/{id:guid}")]
    public async Task<IActionResult> UpdateCity(Guid id, GeographyEditViewModel request)
    {
        await cities.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("cities/{id:guid}")]
    public async Task<IActionResult> DeleteCity(Guid id) =>
        await cities.DeleteAsync(id, "cities") ? NoContent() : NotFound();
}
