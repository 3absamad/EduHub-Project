using EduHub.Application.Auth;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace EduHub.Infrastructure.Auth;

/// <summary>Provides dependency-injection registration for authentication services.</summary>
public static class AuthExtensions
{
    /// <summary>Registers Identity, JWT authentication, authorization, and token services.</summary>
    /// <param name="services">The application service collection.</param>
    /// <returns>The configured service collection.</returns>
    public static IServiceCollection AddAuthModule(this IServiceCollection services)
    {
        services.AddOptions<JwtOptions>().BindConfiguration("Jwt");

        services.AddIdentityCore<User>(o =>
        {
            o.User.RequireUniqueEmail = true;
            o.Password.RequiredLength = 8;
            o.Password.RequireNonAlphanumeric = false;

            o.Lockout.MaxFailedAccessAttempts = 5;
            o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            o.Lockout.AllowedForNewUsers = true;
        })
                .AddRoles<Role>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddSignInManager();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, opt) =>
            {
                var jwt = opt.Value;
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = ClaimTypes.NameIdentifier,
                    RoleClaimType = ClaimTypes.Role
                };
            });
        services.AddAuthorization();

        // Google sign-in (disabled until Google:ClientId is set)
        services.AddOptions<GoogleAuthOptions>().BindConfiguration("Google");
        services.AddHttpClient<IGoogleAuthService, GoogleAuthService>(c =>
        {
            c.BaseAddress = new Uri("https://oauth2.googleapis.com/");
            c.Timeout = TimeSpan.FromSeconds(10);
        });

        services.AddSingleton<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
