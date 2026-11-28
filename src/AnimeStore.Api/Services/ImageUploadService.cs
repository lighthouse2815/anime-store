using AnimeStore.Api.Contracts;
using AnimeStore.Api.Exceptions;

namespace AnimeStore.Api.Services;

public class ImageUploadService(IWebHostEnvironment environment)
{
    private const long MaxImageBytes = 5 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".svg" };

    public async Task<UploadImageResponse> UploadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            throw new AppException(StatusCodes.Status400BadRequest, "File ảnh rỗng.");
        }

        if (file.Length > MaxImageBytes)
        {
            throw new AppException(StatusCodes.Status400BadRequest, "Ảnh không được lớn hơn 5 MB.");
        }

        var extension = Path.GetExtension(file.FileName);

        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            throw new AppException(
                StatusCodes.Status400BadRequest,
                "Chỉ hỗ trợ ảnh .jpg, .jpeg, .png, .webp, .gif hoặc .svg.");
        }

        if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException(StatusCodes.Status400BadRequest, "File tải lên không phải là ảnh.");
        }

        var webRoot = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
        var uploadFolder = Path.Combine(webRoot, "uploads");

        Directory.CreateDirectory(uploadFolder);

        var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..8]}{extension.ToLowerInvariant()}";
        var destination = Path.Combine(uploadFolder, fileName);

        await using (var stream = File.Create(destination))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        return new UploadImageResponse($"/uploads/{fileName}");
    }
}
