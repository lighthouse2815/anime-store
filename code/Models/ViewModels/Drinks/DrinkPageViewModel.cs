namespace Koi.Web.Models;

public class DrinkPageViewModel
{
    public Guid? CategoryId { get; set; }
    public string? Search { get; set; }
    public List<Category> Categories { get; set; } = [];
    public List<Drink> Drinks { get; set; } = [];
    public int Page { get; set; } = 1;
    public int DrinkCount { get; set; }
    public bool HasMoreDrinks { get; set; }
}
