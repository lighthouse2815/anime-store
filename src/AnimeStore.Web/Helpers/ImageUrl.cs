namespace AnimeStore.Web.Helpers;

public static class ImageUrl
{
    public static string Resolve(string? url, string apiBaseUrl)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return "/images/products/placeholder.svg";
        }

        if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            url.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
        {
            return url;
        }

        if (url.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            return $"{apiBaseUrl.TrimEnd('/')}{url}";
        }

        return url;
    }
}
