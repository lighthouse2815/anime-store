using System.Text.Json;
using Microsoft.JSInterop;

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

public class CartService(IJSRuntime js)
{
    private const string StorageKey = "anime-store-cart";

    private readonly List<CartItem> _items = [];
    private Task? _initializeTask;
    private bool _storageAvailable = true;

    public event Action? OnChange;

    public IReadOnlyList<CartItem> Items => _items;

    public int TotalQuantity => _items.Sum(item => item.Quantity);

    public decimal Subtotal => _items.Sum(item => item.LineTotal);

    public bool IsEmpty => _items.Count == 0;

    /// <summary>
    /// Nạp giỏ hàng đã lưu trong session của trình duyệt.
    /// Chỉ gọi được sau khi Blazor đã kết nối (OnAfterRenderAsync).
    /// </summary>
    public Task InitializeAsync() => _initializeTask ??= InitializeCoreAsync();

    private async Task InitializeCoreAsync()
    {
        try
        {
            var json = await js.InvokeAsync<string?>("sessionStorage.getItem", StorageKey);

            if (!string.IsNullOrWhiteSpace(json))
            {
                var items = JsonSerializer.Deserialize<List<CartItem>>(json);

                if (items is { Count: > 0 })
                {
                    _items.Clear();
                    _items.AddRange(items);
                    NotifyChanged();
                }
            }
        }
        catch (InvalidOperationException)
        {
            // Chưa có kết nối JS (đang prerender) — cho phép thử lại ở lần render sau.
            _initializeTask = null;
        }
        catch (Exception)
        {
            _storageAvailable = false;
        }
    }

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

    private void NotifyChanged()
    {
        OnChange?.Invoke();
        Persist();
    }

    private void Persist()
    {
        if (!_storageAvailable)
        {
            return;
        }

        _ = PersistAsync();
    }

    private async Task PersistAsync()
    {
        try
        {
            await js.InvokeVoidAsync(
                "sessionStorage.setItem",
                StorageKey,
                JsonSerializer.Serialize(_items));
        }
        catch (InvalidOperationException)
        {
            // JS chưa sẵn sàng — bỏ qua, lần thay đổi sau sẽ lưu lại.
        }
        catch (Exception)
        {
            _storageAvailable = false;
        }
    }
}
