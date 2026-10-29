using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AnimeStore.Api.Contracts;
using AnimeStore.Api.Services;
using AnimeStore.Api.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStore.Api.Controllers;

[ApiController]
[Route("api/auth")]
[Tags("Xác thực")]
public class AuthController : ControllerBase
{
    [HttpPost("register", Name = "Register")]
    [EndpointSummary("Đăng ký tài khoản khách hàng mới")]
    public async Task<IActionResult> Register(
        RegisterRequest request,
        [FromServices] UserManager<ApplicationUser> userManager,
        [FromServices] JwtTokenService tokenService,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@'))
        {
            errors[nameof(request.Email)] = ["Email không hợp lệ."];
        }

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
        {
            errors[nameof(request.Password)] = ["Mật khẩu phải có ít nhất 6 ký tự."];
        }

        if (string.IsNullOrWhiteSpace(request.DisplayName))
        {
            errors[nameof(request.DisplayName)] = ["Vui lòng nhập tên hiển thị."];
        }

        if (errors.Count > 0)
        {
            return ValidationProblem(new ValidationProblemDetails(errors));
        }

        var email = request.Email.Trim().ToLowerInvariant();

        if (await userManager.FindByEmailAsync(email) is not null)
        {
            return Conflict(new { message = "Email này đã được đăng ký." });
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            DisplayName = request.DisplayName.Trim(),
            CreatedAt = DateTimeOffset.UtcNow,
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                [nameof(request.Password)] = result.Errors
                    .Select(error => TranslateError(error))
                    .ToArray(),
            }));
        }

        await userManager.AddToRoleAsync(user, IdentitySeeder.CustomerRole);

        var roles = await userManager.GetRolesAsync(user);
        var token = tokenService.CreateToken(user, roles);

        return Created(
            "/api/auth/me",
            new AuthResponse(
                token.Token,
                token.ExpiresAt,
                new UserDto(user.Id.ToString(), user.Email!, user.DisplayName, roles.ToList())));
    }

    [HttpPost("login", Name = "Login")]
    [EndpointSummary("Đăng nhập và nhận JWT")]
    public async Task<IActionResult> Login(
        LoginRequest request,
        [FromServices] UserManager<ApplicationUser> userManager,
        [FromServices] JwtTokenService tokenService)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Vui lòng nhập email và mật khẩu." });
        }

        var email = request.Email.Trim().ToLowerInvariant();
        var user = await userManager.FindByEmailAsync(email);

        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
        {
            return StatusCode(StatusCodes.Status401Unauthorized,
                new { message = "Email hoặc mật khẩu không đúng." });
        }

        var roles = await userManager.GetRolesAsync(user);
        var token = tokenService.CreateToken(user, roles);

        return Ok(new AuthResponse(
            token.Token,
            token.ExpiresAt,
            new UserDto(user.Id.ToString(), user.Email!, user.DisplayName, roles.ToList())));
    }

    [HttpGet("me", Name = "GetCurrentUser")]
    [EndpointSummary("Lấy thông tin tài khoản đang đăng nhập")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser(
        [FromServices] UserManager<ApplicationUser> userManager)
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (id is null || !Guid.TryParse(id, out var userId))
        {
            return Unauthorized();
        }

        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
        {
            return Unauthorized();
        }

        var roles = await userManager.GetRolesAsync(user);

        return Ok(new UserDto(user.Id.ToString(), user.Email!, user.DisplayName, roles.ToList()));
    }

    private static string TranslateError(IdentityError error) => error.Code switch
    {
        nameof(IdentityErrorDescriber.DuplicateEmail) => "Email này đã được đăng ký.",
        nameof(IdentityErrorDescriber.DuplicateUserName) => "Email này đã được đăng ký.",
        nameof(IdentityErrorDescriber.PasswordTooShort) => "Mật khẩu quá ngắn.",
        nameof(IdentityErrorDescriber.PasswordRequiresDigit) => "Mật khẩu phải có ít nhất một chữ số.",
        nameof(IdentityErrorDescriber.PasswordRequiresLower) => "Mật khẩu phải có ít nhất một chữ thường.",
        nameof(IdentityErrorDescriber.PasswordRequiresUpper) => "Mật khẩu phải có ít nhất một chữ in hoa.",
        nameof(IdentityErrorDescriber.PasswordRequiresNonAlphanumeric) => "Mật khẩu phải có ít nhất một ký tự đặc biệt.",
        _ => error.Description,
    };
}
