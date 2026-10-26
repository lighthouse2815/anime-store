namespace AnimeStore.Api.Contracts;

public record RegisterRequest(string Email, string Password, string DisplayName);

public record LoginRequest(string Email, string Password);

public record UserDto(string Id, string Email, string DisplayName, IReadOnlyList<string> Roles);

public record AuthResponse(string Token, DateTime ExpiresAt, UserDto User);
