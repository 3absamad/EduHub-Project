using EduHub.Application.Auth;
using EduHub.Application.Common;
using EduHub.Domain.Constants;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
namespace EduHub.Infrastructure.Auth;

/// <summary>Provides user registration, authentication, token refresh, and logout operations.</summary>
/// <param name="users">The ASP.NET Core Identity user manager.</param>
/// <param name="signInManager">The ASP.NET Core Identity sign-in manager.</param>
/// <param name="db">The application database context.</param>
/// <param name="tokens">The access-token service.</param>
/// <param name="jwt">The JWT configuration options.</param>
/// <param name="logger">The service logger.</param>
public class AuthService(UserManager<User> users, SignInManager<User> signInManager, AppDbContext db, ITokenService tokens,
                        IOptions<JwtOptions> jwt, ILogger<AuthService> logger) : IAuthService
{
    /// <inheritdoc />
    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        if (request.Role is not (Roles.Student or Roles.Instructor))
            return Result<AuthResponse>.Fail(ErrorType.Validation, "Role must be Student or Instructor.");

        if (await users.FindByEmailAsync(request.Email) is not null)
            return Result<AuthResponse>.Fail(ErrorType.Conflict, "Email already registered");

        var user = new User
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim()
        };
        var created = await users.CreateAsync(user, request.Password);
        if (!created.Succeeded)
            return Result<AuthResponse>.Fail(ErrorType.Validation,
                string.Join("; ", created.Errors.Select(e => e.Description)));

        await users.AddToRoleAsync(user, request.Role);

        if (request.Role == Roles.Student) 
            db.Students.Add(new Student { StudentId = user.Id });
        
        else 
            db.Instructors.Add(new Instructor { InstructorId = user.Id });
        
        await 
            db.SaveChangesAsync(ct);

        return Result<AuthResponse>.Success(await IssueAsync(user, ct));
    }

    /// <inheritdoc />
    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        const string invalidCredentialsMessage = "Invalid email or password";

        var user = await users.FindByEmailAsync(request.Email);

        // Same message whether the email doesn't exist or the password is wrong,
        // so a caller cannot use the response to find out which registered emails exist.
        if (user is null)
            return Result<AuthResponse>.Fail(ErrorType.Unauthorized, invalidCredentialsMessage);

        if (!user.IsActive)
            return Result<AuthResponse>.Fail(ErrorType.Forbidden, "This account is disabled");

        var passwordCheck = (await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true)).Succeeded; if (!passwordCheck)
        {
            if (await users.IsLockedOutAsync(user))
                return Result<AuthResponse>.Fail(ErrorType.Forbidden, "Too many failed attempts. Please try again later.");

            return Result<AuthResponse>.Fail(ErrorType.Unauthorized, invalidCredentialsMessage);
        }

        await users.ResetAccessFailedCountAsync(user);
        return Result<AuthResponse>.Success(await IssueAsync(user, ct));
    }

    /// <inheritdoc />
    public async Task<Result<AuthResponse>> RefreshAsync(RefreshTokenRequest request, CancellationToken ct)
    {
        var hash = Hash(request.RefreshToken);

        var stored = await db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        
        if (stored is null)
            return Result<AuthResponse>.Fail(ErrorType.Unauthorized, "Invalid refresh token");

        if (stored.RevokedAt is not null)
        {
            var now = DateTime.UtcNow;
            await db.RefreshTokens.Where(t => t.UserId == stored.UserId && t.RevokedAt == null)
                    .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now), ct);

            logger.LogWarning("Refresh token reuse detected for user {UserId}; all sessions revoked", stored.UserId);
            
            return Result<AuthResponse>.Fail(ErrorType.Unauthorized, "Refresh token has been revoked");
        }

        if (stored.ExpiresAt <= DateTime.UtcNow)
            return Result<AuthResponse>.Fail(ErrorType.Unauthorized, "Refresh token has expired");

        var user = await users.FindByIdAsync(stored.UserId.ToString());

        if (user is null || !user.IsActive)
            return Result<AuthResponse>.Fail(ErrorType.Forbidden, "This account is disabled");

        stored.RevokedAt = DateTime.UtcNow;
        return Result<AuthResponse>.Success(await IssueAsync(user, ct));
    }

    /// <inheritdoc />
    public async Task<Result> LogoutAsync(RefreshTokenRequest request, CancellationToken ct)
    {
        var hash = Hash(request.RefreshToken);
        var stored = await db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);

        if (stored is not null && stored.RevokedAt is null)
        {
            stored.RevokedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
        }
        return Result.Success();
    }

    private async Task<AuthResponse> IssueAsync(User user, CancellationToken ct)
    {
        var roles = await users.GetRolesAsync(user);
        var accessToken = tokens.CreateToken(user, roles);

        var raw = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var refreshExpires = DateTime.UtcNow.AddDays(jwt.Value.RefreshTokenDays);
        
        db.RefreshTokens.Add(new RefreshToken { UserId = user.Id, TokenHash = Hash(raw), ExpiresAt = refreshExpires });
        
        await db.SaveChangesAsync(ct);

        return new AuthResponse(accessToken, DateTime.UtcNow.AddMinutes(jwt.Value.ExpiryMinutes),
            raw, refreshExpires, user.Id, user.Email!, user.FullName, roles.ToList());
    }

    private static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
