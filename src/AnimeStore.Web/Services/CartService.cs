namespace AnimeStore.Web.Services;

public record CartItem(
    int ProductId,
    string Name,
    string Slug,
    decimal Price,
    string? ImageUrl,
    string? Series,
    int Quantity,
    int Stock)
{
    public decimal LineTotal => Price * Quantity;

    public string ImageUrlOrDefault => string.IsNullOrWhiteSpace(ImageUrl)
        ? "/images/products/placeholder.svg"
        : ImageUrl;
}

public class CartService
{
    private readonly List<CartItem> _items = [];

    public event Action? OnChange;

    public IReadOnlyList<CartItem> Items => _items;

    public int TotalQuantity => _items.Sum(item => item.Quantity);

    public decimal Subtotal => _items.Sum(item => item.LineTotal);

    public bool IsEmpty => _items.Count == 0;

    public void Add(
        int productId,
        string name,
        string slug,
        decimal price,
        string? imageUrl,
        string? series,
        int stock,
        int quantity = 1)
    {
        if (stock <= 0 || quantity <= 0)
        {
            return;
        }

        var existing = _items.FirstOrDefault(item => item.ProductId == productId);

        if (existing is null)
        {
            _items.Add(new CartItem(
                productId,
                name,
                slug,
                price,
                imageUrl,
                series,
                Math.Min(quantity, stock),
                stock));
        }
        else
        {
            var newQuantity = Math.Min(existing.Quantity + quantity, existing.Stock);
            var index = _items.IndexOf(existing);
            _items[index] = existing with { Quantity = newQuantity };
        }

        NotifyChanged();
    }

    public void SetQuantity(int productId, int quantity)
    {
        var existing = _items.FirstOrDefault(item => item.ProductId == productId);

        if (existing is null)
        {
            return;
        }

        if (quantity <= 0)
        {
            Remove(productId);
            return;
        }

        var index = _items.IndexOf(existing);
        _items[index] = existing with { Quantity = Math.Min(quantity, existing.Stock) };
        NotifyChanged();
    }

    public void Increase(int productId)
    {
        var existing = _items.FirstOrDefault(item => item.ProductId == productId);
        if (existing is not null)
        {
            SetQuantity(productId, existing.Quantity + 1);
        }
    }

    public void Decrease(int productId)
    {
        var existing = _items.FirstOrDefault(item => item.ProductId == productId);
        if (existing is not null)
        {
            SetQuantity(productId, existing.Quantity - 1);
        }
    }

    public void Remove(int productId)
    {
        var existing = _items.FirstOrDefault(item => item.ProductId == productId);
        if (existing is null)
        {
            return;
        }

        _items.Remove(existing);
        NotifyChanged();
    }

    public void Clear()
    {
        if (_items.Count == 0)
        {
            return;
        }

        _items.Clear();
        NotifyChanged();
    }

    private void NotifyChanged() => OnChange?.Invoke();
}
