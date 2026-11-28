namespace AnimeStore.Api.Exceptions;

internal sealed class AppException(int statusCode, string? errorMessage = null) : Exception(errorMessage)
{
    public int StatusCode { get; } = statusCode;

    public string? ErrorMessage { get; } = errorMessage;

    public Dictionary<string, string[]>? Errors { get; }

    public AppException(Dictionary<string, string[]> errors) : this(StatusCodes.Status400BadRequest)
    {
        Errors = errors;
    }
}
