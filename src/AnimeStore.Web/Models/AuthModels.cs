namespace AnimeStore.Web.Models;

public record UserProfile(
    string Id,
    string Email,
    string DisplayName,
    IReadOnlyList<string> Roles)
{
    public bool IsAdmin => Roles.Contains("Admin");
}

public record AuthResponse(string Token, DateTime ExpiresAt, UserProfile User);

public record AuthSession(string Token, DateTime ExpiresAt, UserProfile User);

public record LoginRequest(string Email, string Password);

public record RegisterRequest(string Email, string Password, string DisplayName);

public class LoginForm
{
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng nhập email.")]
    [System.ComponentModel.DataAnnotations.EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string Email { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    public string Password { get; set; } = string.Empty;
}

public class RegisterForm
{
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng nhập tên hiển thị.")]
    [System.ComponentModel.DataAnnotations.StringLength(80, ErrorMessage = "Tên hiển thị tối đa 80 ký tự.")]
    public string DisplayName { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng nhập email.")]
    [System.ComponentModel.DataAnnotations.EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    public string Email { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [System.ComponentModel.DataAnnotations.MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự.")]
    public string Password { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng xác nhận mật khẩu.")]
    [System.ComponentModel.DataAnnotations.Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
