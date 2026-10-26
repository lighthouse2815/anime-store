using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AnimeStore.Infrastructure.Identity;
using Microsoft.IdentityModel.Tokens;

namespace AnimeStore.Api.Services;

public record AuthToken(string Token, DateTime ExpiresAt);

public class JwtTokenService(IConfiguration configuration)
{
    public AuthToken CreateToken(ApplicationUser user, IEnumerable<string> roles)
    {
        var jwt = configuration.GetSection("Jwt");

        var key = jwt["Key"]
            ?? throw new InvalidOperationException("Thiếu cấu hình Jwt:Key.");
        var issuer = jwt["Issuer"] ?? "AnimeStore.Api";
        var audience = jwt["Audience"] ?? "AnimeStore.Web";
        var expiryMinutes = double.TryParse(jwt["ExpiryMinutes"], out var minutes) ? minutes : 1440;

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new("name", user.DisplayName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        claims.AddRange(roles.Select(role => new Claim("role", role)));

        var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256));

        return new AuthToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
