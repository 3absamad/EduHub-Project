using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using EduHub.Application.Auth;
using EduHub.Application.Common;
using EduHub.Domain.Constants;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EduHub.Infrastructure.Auth;

/// <summary>
/// Google sign-in. The browser obtains an ID token from Google Identity Services; this service asks Google
/// to verify it (tokeninfo endpoint), checks it was issued for OUR client id and that the email is verified,
/// then finds or creates the user and issues the normal access + refresh tokens.
/// </summary>
public sealed class GoogleAuthService(HttpClient http, UserManager<User> users, AppDbContext db, ITokenService tokens,
    IOptions<JwtOptions> jwt, IOptions<GoogleAuthOptions> google, ILogger<GoogleAuthService> logger) : IGoogleAuthService
{
    private static readonly string[] Issuers = ["accounts.google.com", "https://accounts.google.com"];

    /// <inheritdoc />
    public async Task<Result<AuthResponse>> LoginAsync(GoogleLoginRequest request, CancellationToken ct)
    {
        var clientId = google.Value.ClientId;
        if (string.IsNullOrWhiteSpace(clientId))
            return Result<AuthResponse>.Fail(ErrorType.Unprocessable, "Google sign-in is not configured on this server.");
        if (string.IsNullOrWhiteSpace(request.IdToken))
            return Result<AuthResponse>.Fail(ErrorType.Validation, "Google token is required.");

        JsonElement info;
        try
        {
            using var res = await http.GetAsync($"tokeninfo?id_token={Uri.EscapeDataString(request.IdToken)}", ct);
            if (!res.IsSuccessStatusCode)
                return Result<AuthResponse>.Fail(ErrorType.Unauthorized, "Invalid Google token.");
            info = await res.Content.ReadFromJsonAsync<JsonElement>(ct);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning("Google token verification failed: {Reason}", e.Message);
            return Result<AuthResponse>.Fail(ErrorType.Unprocessable, "Could not verify the Google token. Please try again.");
        }

        if (Str(info, "aud") != clientId || !Issuers.Contains(Str(info, "iss")))
            return Result<AuthResponse>.Fail(ErrorType.Unauthorized, "This Google token was not issued for EduHub.");

        var email = Str(info, "email");
        if (string.IsNullOrWhiteSpace(email) || !string.Equals(Str(info, "email_verified"), "true", StringComparison.OrdinalIgnoreCase))
            return Result<AuthResponse>.Fail(ErrorType.Unauthorized, "Your Google email is not verified.");

        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            var first = Str(info, "given_name");
            if (string.IsNullOrWhiteSpace(first)) first = Str(info, "name");
            if (string.IsNullOrWhiteSpace(first)) first = email.Split('@')[0];

            user = new User
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = first.Trim(),
                LastName = Str(info, "family_name").Trim(),
                ProfilePictureUrl = Str(info, "picture") is { Length: > 0 } pic ? pic : null
            };

            var created = await users.CreateAsync(user);   // no password: this account signs in with Google
            if (!created.Succeeded)
                return Result<AuthResponse>.Fail(ErrorType.Validation, string.Join("; ", created.Errors.Select(e => e.Description)));

            await users.AddToRoleAsync(user, Roles.Student);
            db.Students.Add(new Student { StudentId = user.Id });
            await db.SaveChangesAsync(ct);
        }
        else if (!user.IsActive)
        {
            return Result<AuthResponse>.Fail(ErrorType.Forbidden, "This account is disabled");
        }

        return Result<AuthResponse>.Success(await IssueAsync(user, ct));
    }

    // Google returns "email_verified" as the string "true"; be tolerant of a real boolean too.
    private static string Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v)
            ? v.ValueKind switch
            {
                JsonValueKind.String => v.GetString() ?? string.Empty,
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                _ => v.ToString()
            }
            : string.Empty;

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
