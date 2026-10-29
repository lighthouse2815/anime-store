using System.Net;
using System.Text.Json;

namespace AnimeStore.Api.Services;

public class ApiException(string message, HttpStatusCode statusCode) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;

    public static async Task<ApiException> CreateAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken = default)
    {
        var message = "Đã xảy ra lỗi. Vui lòng thử lại.";

        try
        {
            using var document = JsonDocument.Parse(
                await response.Content.ReadAsStringAsync(cancellationToken));

            var root = document.RootElement;

            if (root.TryGetProperty("message", out var messageElement) &&
                messageElement.GetString() is { Length: > 0 } text)
            {
                message = text;
            }
            else if (root.TryGetProperty("title", out var titleElement) &&
                     titleElement.GetString() is { Length: > 0 } title)
            {
                message = title;
            }
            else if (root.TryGetProperty("errors", out var errors) &&
                     errors.ValueKind == JsonValueKind.Object)
            {
                var firstError = errors
                    .EnumerateObject()
                    .SelectMany(property => property.Value.EnumerateArray())
                    .Select(value => value.GetString())
                    .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));

                if (firstError is not null)
                {
                    message = firstError;
                }
            }
        }
        catch (JsonException)
        {
            // Giữ thông báo mặc định.
        }

        return new ApiException(message, response.StatusCode);
    }
}
