
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EduHub.Application.Auth;
using EduHub.Domain.Entities.UserManagment;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EduHub.Infrastructure.Auth
{
    public class TokenService : ITokenService
    {
        private readonly JwtOptions _jwtOptions;

        public TokenService(IOptions<JwtOptions> jwtOptions)
        {
            _jwtOptions = jwtOptions.Value;
        }

        public string CreateToken(User user, IList<string> roles)
        {
            if (string.IsNullOrWhiteSpace(_jwtOptions.Key))
                throw new InvalidOperationException("JWT Key is not configured.");

            if (string.IsNullOrWhiteSpace(_jwtOptions.Issuer) ||
                string.IsNullOrWhiteSpace(_jwtOptions.Audience))
                throw new InvalidOperationException("JWT Issuer or Audience is not configured.");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtOptions.Key));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
