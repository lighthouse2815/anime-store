namespace AnimeStore.Web.Services;

/// <summary>
/// Giữ JWT của phiên hiện tại để handler HTTP gắn vào header Authorization.
/// </summary>
public class TokenStore
{
    public string? Token { get; set; }
}

public record ApiSettings(string BaseUrl);
