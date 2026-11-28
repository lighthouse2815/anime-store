using Koi.Web.Data;
using Koi.Web.Exceptions;
using Koi.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Koi.Web.Services;

public class DrinkService(ApplicationDbContext database)
{
    public async Task<DrinkPageViewModel> GetPageAsync(Guid? categoryId, int page, string? search)
    {
        var query = database.Drinks.AsNoTracking();

        if (categoryId.HasValue)
            query = query.Where(value => value.CategoryId == categoryId);

        search = search?.Trim();

        if (!string.IsNullOrEmpty(search))
        {
            var keyword = search.ToLowerInvariant();
            query = query.Where(value => value.Name.ToLower().Contains(keyword));
        }

        const int pageSize = 12;
        var drinkCount = await query.CountAsync();
        var pageCount = Math.Max(1, (int)Math.Ceiling(drinkCount / (double)pageSize));
        page = Math.Clamp(page, 1, pageCount);

        var drinks = await query
            .Include(value => value.Category)
            .OrderBy(value => value.Category.SortOrder)
            .ThenBy(value => value.CategoryId)
            .ThenBy(value => value.SortOrder)
            .ThenBy(value => value.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var categories = await Categories().Where(value => value.Drinks.Any())
            .ToListAsync();

        return new DrinkPageViewModel
        {
            Drinks = drinks,
            CategoryId = categoryId,
            Search = search,
            Categories = categories,
            Page = page,
            DrinkCount = drinkCount,
            HasMoreDrinks = page < pageCount
        };
    }

    public Task<List<Category>> GetCategoriesAsync() => Categories().ToListAsync();

    public Task<Drink?> FindAsync(Guid id) =>
        database.Drinks.AsNoTracking().SingleOrDefaultAsync(drink => drink.Id == id);

    public async Task SaveAsync(Guid? id, DrinkEditViewModel input)
    {
        if (input.CategoryId is not Guid categoryId || !await database.Categories.AnyAsync(category => category.Id == categoryId))
            throw new AppException(ErrorCode.DRINK_CATEGORY_INVALID);

        Drink drink;
        if (id is Guid drinkId)
        {
            drink = await database.Drinks.FindAsync(drinkId) ?? throw new AppException(ErrorCode.DRINK_NOT_FOUND);
            database.Entry(drink).Property(item => item.Revision).OriginalValue = input.Revision;
            drink.Revision++;
        }
        else
        {
            drink = new Drink();
            database.Drinks.Add(drink);
        }

        drink.Name = input.Name.Trim();
        drink.CategoryId = categoryId;
        drink.Price = input.Price;
        drink.Description = input.Description?.Trim() ?? "";
        await database.SaveChangesAsync();
    }

    private IOrderedQueryable<Category> Categories() =>
        database.Categories.AsNoTracking().OrderBy(category => category.SortOrder).ThenBy(category => category.Id);
}
