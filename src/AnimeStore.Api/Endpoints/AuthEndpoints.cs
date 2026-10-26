using System.Security.Claims;
using AnimeStore.Api.Contracts;
using AnimeStore.Api.Services;
using AnimeStore.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStore.Api.Endpoints;

public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuthEndpoints(this RouteGroupBuilder group)
    {
        var auth = group.MapGroup("/auth").WithTags("Xác thực");

        auth.MapPost("/register", Register)
            .WithName("Register")
            .WithSummary("Đăng ký tài khoản khách hàng mới");

        auth.MapPost("/login", Login)
            .WithName("Login")
            .WithSummary("Đăng nhập và nhận JWT");

        auth.MapGet("/me", GetCurrentUser)
            .RequireAuthorization()
            .WithName("GetCurrentUser")
            .WithSummary("Lấy thông tin tài khoản đang đăng nhập");

        return group;
    }

    private static async Task<IResult> Register(
        RegisterRequest request,
        UserManager<ApplicationUser> userManager,
        JwtTokenService tokenService,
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
            return Results.ValidationProblem(errors);
        }

        var email = request.Email.Trim().ToLowerInvariant();

        if (await userManager.FindByEmailAsync(email) is not null)
        {
            return Results.Conflict(new { message = "Email này đã được đăng ký." });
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
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(request.Password)] = result.Errors
                    .Select(error => TranslateError(error))
                    .ToArray(),
            });
        }

        await userManager.AddToRoleAsync(user, IdentitySeeder.CustomerRole);

        var roles = await userManager.GetRolesAsync(user);
        var token = tokenService.CreateToken(user, roles);

        return Results.Created(
            "/api/auth/me",
            new AuthResponse(
                token.Token,
                token.ExpiresAt,
                new UserDto(user.Id.ToString(), user.Email!, user.DisplayName, roles.ToList())));
    }

    private static async Task<IResult> Login(
        LoginRequest request,
        UserManager<ApplicationUser> userManager,
        JwtTokenService tokenService)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return Results.BadRequest(new { message = "Vui lòng nhập email và mật khẩu." });
        }

        var email = request.Email.Trim().ToLowerInvariant();
        var user = await userManager.FindByEmailAsync(email);

        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
        {
            return Results.Json(
                new { message = "Email hoặc mật khẩu không đúng." },
                statusCode: StatusCodes.Status401Unauthorized);
        }

        var roles = await userManager.GetRolesAsync(user);
        var token = tokenService.CreateToken(user, roles);

        return Results.Ok(new AuthResponse(
            token.Token,
            token.ExpiresAt,
            new UserDto(user.Id.ToString(), user.Email!, user.DisplayName, roles.ToList())));
    }

    private static async Task<IResult> GetCurrentUser(
        ClaimsPrincipal principal,
        UserManager<ApplicationUser> userManager)
    {
        var id = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        if (id is null || !Guid.TryParse(id, out var userId))
        {
            return Results.Unauthorized();
        }

        var user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
        {
            return Results.Unauthorized();
        }

        var roles = await userManager.GetRolesAsync(user);

        return Results.Ok(new UserDto(user.Id.ToString(), user.Email!, user.DisplayName, roles.ToList()));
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
