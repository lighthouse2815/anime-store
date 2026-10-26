using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using AnimeStore.Api.Contracts;

namespace AnimeStore.Api.Tests;

public static class TestHelpers
{
    public const string AdminEmail = "admin@animestore.vn";
    public const string AdminPassword = "Admin@123";

    public static async Task<AuthResponse> LoginAsync(HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<AuthResponse>())!;
    }

    public static async Task<HttpClient> CreateAdminClientAsync(this ApiFactory factory)
    {
        var client = factory.CreateClient();
        var auth = await LoginAsync(client, AdminEmail, AdminPassword);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.Token);
        return client;
    }

    public static async Task<AuthResponse> RegisterCustomerAsync(this HttpClient client)
    {
        var email = $"khach-{Guid.NewGuid():N}@example.com";

        var response = await client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest(email, "Customer@123", "Khách Test"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        return (await response.Content.ReadFromJsonAsync<AuthResponse>())!;
    }
}
