using System.Security.Claims;
using System.Text.Json;
using AnimeStore.Api.Models;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace AnimeStore.Api.Services;

public class AuthService(
    IJSRuntime js,
    IServiceProvider services,
    TokenStore tokens) : AuthenticationStateProvider
{
    private const string StorageKey = "anime-store-auth";

    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());

    private AuthSession? _session;
    private bool _initializing;
    private bool _initialized;
    private bool _storageAvailable = true;

    /// <summary>
    /// True khi đã đọc xong phiên từ localStorage và trạng thái xác thực đã sẵn sàng.
    /// </summary>
    public bool IsInitialized => _initialized;

    public bool IsAuthenticated => _session is not null;

    public bool IsAdmin => _session?.User.IsAdmin == true;

    public UserProfile? User => _session?.User;

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
        => Task.FromResult(new AuthenticationState(BuildPrincipal()));

    /// <summary>
    /// Nạp phiên đăng nhập từ localStorage. Chỉ gọi được sau khi Blazor kết nối JS.
    /// </summary>
    public async Task InitializeAsync()
    {
        if (_initializing || _initialized)
        {
            return;
        }

        _initializing = true;

        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", StorageKey);

            if (!string.IsNullOrWhiteSpace(json))
            {
                var session = JsonSerializer.Deserialize<AuthSession>(json);

                if (session is not null && session.ExpiresAt.ToUniversalTime() > DateTime.UtcNow)
                {
                    _session = session;
                    tokens.Token = session.Token;
                }
                else
                {
                    await js.InvokeVoidAsync("localStorage.removeItem", StorageKey);
                }
            }
        }
        catch (InvalidOperationException)
        {
            // Chưa có JS (đang prerender) — thử lại ở lần render sau.
            _initializing = false;
            return;
        }
        catch (Exception)
        {
            _storageAvailable = false;
        }

        _initializing = false;
        _initialized = true;

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(BuildPrincipal())));
    }

    public async Task<AuthResult> LoginAsync(string email, string password)
    {
        try
        {
            var response = await services.GetRequiredService<IAuthApiClient>().LoginAsync(new LoginRequest(email.Trim(), password));
            await ApplySessionAsync(response);
            return AuthResult.Success;
        }
        catch (ApiException exception)
        {
            return AuthResult.Failure(exception.Message);
        }
        catch (Exception)
        {
            return AuthResult.Failure("Không kết nối được máy chủ. Vui lòng thử lại.");
        }
    }

    public async Task<AuthResult> RegisterAsync(string email, string password, string displayName)
    {
        try
        {
            var response = await services.GetRequiredService<IAuthApiClient>().RegisterAsync(
                new RegisterRequest(email.Trim(), password, displayName.Trim()));
            await ApplySessionAsync(response);
            return AuthResult.Success;
        }
        catch (ApiException exception)
        {
            return AuthResult.Failure(exception.Message);
        }
        catch (Exception)
        {
            return AuthResult.Failure("Không kết nối được máy chủ. Vui lòng thử lại.");
        }
    }

    public async Task LogoutAsync()
    {
        _session = null;
        tokens.Token = null;

        if (_storageAvailable)
        {
            try
            {
                await js.InvokeVoidAsync("localStorage.removeItem", StorageKey);
            }
            catch (Exception)
            {
                _storageAvailable = false;
            }
        }

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(Anonymous)));
    }

    private async Task ApplySessionAsync(AuthResponse response)
    {
        var session = new AuthSession(response.Token, response.ExpiresAt, response.User);
        _session = session;
        tokens.Token = response.Token;

        if (_storageAvailable)
        {
            try
            {
                await js.InvokeVoidAsync(
                    "localStorage.setItem",
                    StorageKey,
                    JsonSerializer.Serialize(session));
            }
            catch (Exception)
            {
                _storageAvailable = false;
            }
        }

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(BuildPrincipal())));
    }

    private ClaimsPrincipal BuildPrincipal()
    {
        if (_session is null)
        {
            return Anonymous;
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, _session.User.Id),
            new(ClaimTypes.Name, _session.User.DisplayName),
            new(ClaimTypes.Email, _session.User.Email),
        };

        claims.AddRange(_session.User.Roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var identity = new ClaimsIdentity(claims, "jwt", ClaimTypes.Name, ClaimTypes.Role);
        return new ClaimsPrincipal(identity);
    }
}

public record AuthResult(bool Succeeded, string? Error)
{
    public static AuthResult Success => new(true, null);

    public static AuthResult Failure(string error) => new(false, error);
}
