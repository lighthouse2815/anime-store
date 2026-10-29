using System.Net.Http.Json;
using AnimeStore.Api.Models;

namespace AnimeStore.Api.Services;

public interface IAuthApiClient
{
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    Task<UserProfile?> GetMeAsync(CancellationToken cancellationToken = default);
}

public class AuthApiClient(HttpClient httpClient) : IAuthApiClient
{
    public async Task<AuthResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "api/auth/login",
            request,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw await ApiException.CreateAsync(response, cancellationToken);
        }

        return await response.Content.ReadFromJsonAsync<AuthResponse>(cancellationToken)
            ?? throw new ApiException("Không nhận được thông tin đăng nhập.", response.StatusCode);
    }

    public async Task<AuthResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "api/auth/register",
            request,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw await ApiException.CreateAsync(response, cancellationToken);
        }

        return await response.Content.ReadFromJsonAsync<AuthResponse>(cancellationToken)
            ?? throw new ApiException("Không nhận được thông tin đăng ký.", response.StatusCode);
    }

    public async Task<UserProfile?> GetMeAsync(CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync("api/auth/me", cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<UserProfile>(cancellationToken);
    }
}
