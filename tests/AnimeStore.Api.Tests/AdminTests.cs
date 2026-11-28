using System.Net;
using System.Net.Http.Json;
using AnimeStore.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStore.Api.Tests;

public class AdminTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Quan_tri_vien_tao_danh_muc_va_san_pham()
    {
        var admin = await factory.CreateAdminClientAsync();
        var suffix = Guid.NewGuid().ToString("N")[..6];

        var categoryResponse = await admin.PostAsJsonAsync(
            "/api/admin/categories",
            new CategoryUpsertRequest($"Danh mục {suffix}", null, "Danh mục kiểm thử", 99));

        Assert.Equal(HttpStatusCode.Created, categoryResponse.StatusCode);
        var category = await categoryResponse.Content.ReadFromJsonAsync<AdminCategoryDto>();
        Assert.NotNull(category);

        var productRequest = new ProductUpsertRequest(
            $"Figure Test {suffix}",
            null,
            "Mô tả sản phẩm kiểm thử",
            199_000m,
            249_000m,
            10,
            "/uploads/test.png",
            "Test Series",
            4.5,
            true,
            true,
            category!.Id);
        var productResponse = await admin.PostAsJsonAsync("/api/admin/products", productRequest);

        Assert.Equal(HttpStatusCode.Created, productResponse.StatusCode);

        var product = await productResponse.Content.ReadFromJsonAsync<AdminProductDto>();
        Assert.NotNull(product);
        Assert.Equal(category.Id, product!.CategoryId);
        Assert.StartsWith($"figure-test-{suffix}", product.Slug);
        Assert.True(product.IsActive);

        var updatedName = $"Figure cập nhật {suffix}";
        var updateResponse = await admin.PutAsJsonAsync(
            $"/api/admin/products/{product.Id}",
            productRequest with { Name = updatedName, Slug = product.Slug });

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updatedProduct = await updateResponse.Content.ReadFromJsonAsync<AdminProductDto>();
        Assert.NotNull(updatedProduct);
        Assert.Equal(updatedName, updatedProduct.Name);
        Assert.Equal(product.Slug, updatedProduct.Slug);

        // Cập nhật tồn kho
        var stockResponse = await admin.PatchAsJsonAsync(
            $"/api/admin/products/{product.Id}/stock",
            new UpdateStockRequest(3));

        Assert.Equal(HttpStatusCode.OK, stockResponse.StatusCode);

        var detail = await admin.GetFromJsonAsync<AdminProductDto>($"/api/admin/products/{product.Id}");
        Assert.Equal(3, detail!.Stock);

        // Xoá mềm
        var deleteResponse = await admin.DeleteAsync($"/api/admin/products/{product.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var afterDelete = await admin.GetFromJsonAsync<AdminProductDto>($"/api/admin/products/{product.Id}");
        Assert.False(afterDelete!.IsActive);
    }

    [Fact]
    public async Task Khong_the_xoa_danh_muc_dang_co_san_pham()
    {
        var admin = await factory.CreateAdminClientAsync();

        var response = await admin.DeleteAsync("/api/admin/categories/1");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Danh_muc_tra_ve_loi_kiem_tra_du_lieu_va_khong_tim_thay()
    {
        var admin = await factory.CreateAdminClientAsync();

        var invalid = await admin.PostAsJsonAsync(
            "/api/admin/categories",
            new CategoryUpsertRequest(" ", null, null, 1));

        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        var validation = await invalid.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(validation);
        Assert.Equal("Vui lòng nhập tên danh mục.", Assert.Single(validation.Errors["Name"]));

        var missing = await admin.DeleteAsync("/api/admin/categories/2147483647");

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var problem = await missing.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(404, problem?.Status);
    }

    [Fact]
    public async Task Slug_trung_tra_ve_409()
    {
        var admin = await factory.CreateAdminClientAsync();
        var suffix = Guid.NewGuid().ToString("N")[..6];

        var request = new CategoryUpsertRequest($"Trùng {suffix}", $"slug-trung-{suffix}", null, 1);

        var first = await admin.PostAsJsonAsync("/api/admin/categories", request);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var second = await admin.PostAsJsonAsync("/api/admin/categories", request);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Upload_anh_luu_vao_thu_muc_uploads()
    {
        var admin = await factory.CreateAdminClientAsync();

        // File PNG 1x1 pixel hợp lệ.
        var pngBytes = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==");

        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(pngBytes);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/png");
        content.Add(fileContent, "file", "anh-test.png");

        var response = await admin.PostAsync("/api/admin/products/image", content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<UploadImageResponse>();
        Assert.NotNull(payload);
        Assert.StartsWith("/uploads/", payload!.Url);
        Assert.EndsWith(".png", payload.Url);

        var fileResponse = await admin.GetAsync(payload.Url);
        Assert.Equal(HttpStatusCode.OK, fileResponse.StatusCode);
    }
}
