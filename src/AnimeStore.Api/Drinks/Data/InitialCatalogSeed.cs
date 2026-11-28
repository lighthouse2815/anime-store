using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Koi.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Koi.Web.Data;

internal static class InitialCatalogSeed
{
    private record Catalog(SeedCategory[] Categories);
    private record SeedCategory(int Id, string Name, string Icon, string Image, bool ShowOnHome, int SortOrder, SeedDrink[] Drinks);
    private record SeedDrink(int Id, string Name, string Description, string Image, int SortOrder, decimal Price);

    public static void Apply(ModelBuilder builder)
    {
        using var stream = typeof(InitialCatalogSeed).Assembly.GetManifestResourceStream("Koi.Web.Data.DrinksSeed.json")
            ?? throw new InvalidOperationException("Drink seed data is missing.");
        var catalog = JsonSerializer.Deserialize<Catalog>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))
            ?? throw new InvalidOperationException("Drink seed data is empty.");

        foreach (var category in catalog.Categories)
        {
            var categoryId = Id("DrinkCategories", category.Id);
            builder.Entity<Category>().HasData(new
            {
                Id = categoryId,
                category.Name,
                category.Icon,
                category.Image,
                category.ShowOnHome,
                category.SortOrder,
                Revision = 1,
            });
            builder.Entity<Drink>().HasData(category.Drinks.Select(drink => new
            {
                Id = Id("Drinks", drink.Id),
                CategoryId = categoryId,
                drink.Name,
                drink.Description,
                drink.Image,
                drink.Price,
                drink.SortOrder,
                Revision = 1,
            }));
        }

        var snapshot = StoreCatalog.Snapshot;
        builder.Entity<StoreCity>().HasData(snapshot.Locations.Select((city, index) => new
        {
            Id = Id("StoreCities", city.Id),
            city.Name,
            SortOrder = index,
            Revision = 1,
        }));
        builder.Entity<Store>().HasData(snapshot.Stores.Select(store => new
        {
            Id = Id("Stores", store.Id),
            store.Name,
            store.Phone,
            store.Hours,
            store.Address,
            CityId = store.LocationId == 0 ? (Guid?)null : Id("StoreCities", store.LocationId),
            store.Photo,
            store.NavigationUrl,
            AcceptsOrders = true,
            SortOrder = store.Id,
            Revision = 1,
        }));
    }

    private static Guid Id(string table, int value)
    {
        var prefix = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(table)))[..24];
        return Guid.ParseExact($"{prefix}{value:x8}", "N");
    }
}
