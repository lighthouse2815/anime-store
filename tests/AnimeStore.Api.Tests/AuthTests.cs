using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using AnimeStore.Api.Contracts;

namespace AnimeStore.Api.Tests;

public class AuthTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Dang_ky_tra_ve_token_va_quyen_customer()
    {
        var client = factory.CreateClient();

        var auth = await client.RegisterCustomerAsync();

        Assert.False(string.IsNullOrWhiteSpace(auth.Token));
        Assert.Contains("Customer", auth.User.Roles);
        Assert.True(auth.ExpiresAt > DateTime.UtcNow);
    }

    [Fact]
    public async Task Dang_nhap_admin_seed_san_tra_ve_quyen_admin()
    {
        var client = factory.CreateClient();

        var auth = await TestHelpers.LoginAsync(
            client,
            TestHelpers.AdminEmail,
            TestHelpers.AdminPassword);

        Assert.Contains("Admin", auth.User.Roles);
    }

    [Fact]
    public async Task Dang_nhap_sai_mat_khau_tra_ve_401()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest(TestHelpers.AdminEmail, "sai-mat-khau"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_tra_ve_thong_tin_nguoi_dang_dang_nhap()
    {
        var client = factory.CreateClient();
        var auth = await client.RegisterCustomerAsync();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.Token);

        var me = await client.GetFromJsonAsync<UserDto>("/api/auth/me");

        Assert.NotNull(me);
        Assert.Equal(auth.User.Email, me!.Email);
        Assert.Contains("Customer", me.Roles);
    }

    [Fact]
    public async Task Endpoint_admin_khong_co_token_tra_ve_401()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/admin/products");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Khach_hang_thuong_khong_vao_duoc_khu_admin()
    {
        var client = factory.CreateClient();
        var auth = await client.RegisterCustomerAsync();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", auth.Token);

        var response = await client.GetAsync("/api/admin/products");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
