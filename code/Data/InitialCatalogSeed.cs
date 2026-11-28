using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Koi.Web.Data;

internal static class InitialCatalogSeed
{
    private record Catalog(SeedCategory[] Categories);
    private record SeedCategory(int Id, string Name, string Icon, SeedDrink[] Drinks);
    private record SeedDrink(int Id, string Name, string Description, string Image, decimal Price);

    public static void Insert(MigrationBuilder migration)
    {
        using var stream = typeof(InitialCatalogSeed).Assembly.GetManifestResourceStream("Koi.Web.Data.DrinksSeed.json")
            ?? throw new InvalidOperationException("Drink seed data is missing.");
        var catalog = JsonSerializer.Deserialize<Catalog>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))
            ?? throw new InvalidOperationException("Drink seed data is empty.");
        foreach (var category in catalog.Categories)
        {
            var categoryId = Id("DrinkCategories", category.Id);
            migration.InsertData("Category", ["Id", "Name", "Icon"],
                [categoryId, category.Name, category.Icon]);
            foreach (var drink in category.Drinks)
                migration.InsertData("Drinks", ["Id", "CategoryId", "Name", "Description", "Image", "Price"],
                    [Id("Drinks", drink.Id), categoryId, drink.Name, drink.Description, drink.Image, drink.Price]);
        }
    }

    private static Guid Id(string table, int value)
    {
        var prefix = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(table)))[..24];
        return Guid.ParseExact($"{prefix}{value:x8}", "N");
    }
}
