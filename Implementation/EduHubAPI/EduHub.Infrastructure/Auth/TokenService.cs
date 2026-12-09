
using System.Security.Claims;
using System.Text;
using EduHub.Application.Auth;
using EduHub.Domain.Entities.UserManagment;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace EduHub.Infrastructure.Auth;

/// <summary>Creates signed JWT access tokens.</summary>
public sealed class TokenService(IOptions<JwtOptions> options) : ITokenService
{
    /// <inheritdoc />
    public string CreateToken(User user, IList<string> roles)
    {
        var jwt = options.Value;

        if (string.IsNullOrWhiteSpace(jwt.Key))
            throw new InvalidOperationException("JWT Key is not configured.");

        if (string.IsNullOrWhiteSpace(jwt.Issuer) ||
            string.IsNullOrWhiteSpace(jwt.Audience))
            throw new InvalidOperationException(
                "JWT Issuer or Audience is not configured.");

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, user.FullName)
        };

        claims.AddRange(
            roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwt.Key));

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        return new JsonWebTokenHandler().CreateToken(
            new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = jwt.Issuer,
                Audience = jwt.Audience,
                Expires = DateTime.UtcNow.AddMinutes(jwt.ExpiryMinutes),
                SigningCredentials = credentials
            });
    }
}
