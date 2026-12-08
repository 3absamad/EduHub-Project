using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace EduHub.Web.Services;

public static class Session
{
    public static ClaimsPrincipal Principal(AuthResponse a)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, a.UserId.ToString()),
            new(ClaimTypes.Email, a.Email),
            new(ClaimTypes.Name, a.FullName)
        };
        claims.AddRange(a.Roles.Select(r => new Claim(ClaimTypes.Role, r)));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
    }

    public static AuthenticationToken[] Tokens(AuthResponse a) =>
    [
        new() { Name = "access_token", Value = a.Token },
        new() { Name = "refresh_token", Value = a.RefreshToken },
        new() { Name = "expires_at", Value = DateTime.SpecifyKind(a.ExpiresAtUtc, DateTimeKind.Utc).ToString("o", CultureInfo.InvariantCulture) }
    ];

    public static AuthenticationProperties Props(AuthResponse a)
    {
        var p = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = new DateTimeOffset(DateTime.SpecifyKind(a.RefreshTokenExpiresAtUtc, DateTimeKind.Utc))
        };
        p.StoreTokens(Tokens(a));
        return p;
    }
}


public sealed class AuthCookieEvents(ApiClient api) : CookieAuthenticationEvents
{
    public override async Task ValidatePrincipal(CookieValidatePrincipalContext ctx)
    {
        if (DateTime.TryParse(ctx.Properties.GetTokenValue("expires_at"), CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out var exp) && exp > DateTime.UtcNow.AddSeconds(30))
            return;

        var refresh = ctx.Properties.GetTokenValue("refresh_token");
        var result = refresh is null ? null : await api.RefreshAsync(refresh);

        if (result is { Ok: true, Data: { } fresh })
        {
            ctx.Properties.StoreTokens(Session.Tokens(fresh));
            ctx.ReplacePrincipal(Session.Principal(fresh));
            ctx.ShouldRenew = true;
            return;
        }

        ctx.RejectPrincipal();
        await ctx.HttpContext.SignOutAsync();
    }
}