using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;

namespace Koi.Web.Services;

internal static class AccountService
{
    internal static async Task<IResult> LogoutAsync(HttpContext context, IAntiforgery antiforgery,
        SignInManager<IdentityUser<Guid>> signIn)
    {
        if (!await antiforgery.IsRequestValidAsync(context))
            return Results.BadRequest();

        await signIn.SignOutAsync();
        return Results.LocalRedirect("/do-uong");
    }
}
