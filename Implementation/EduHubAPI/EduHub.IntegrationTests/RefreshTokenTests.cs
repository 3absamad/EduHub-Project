using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using EduHub.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EduHub.IntegrationTests;

/// <summary>Advanced refresh-token scenarios that require direct database verification.</summary>
public sealed class RefreshTokenTests(AppFactory factory) : IClassFixture<AppFactory>
{
    private const string Password = "Passw0rd123";
    private readonly HttpClient _client = factory.CreateClient();

    private static string Hash(string raw) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));

    private async Task<(string Email, AuthResponse Auth)> RegisterAsync()
    {
        var email = $"u{Guid.NewGuid():N}@test.local";
        var res = await _client.PostAsJsonAsync("/api/auth/register",
            new { email, password = Password, firstName = "T", lastName = "U", role = "Student" });
        res.EnsureSuccessStatusCode();
        return (email, (await res.Content.ReadFromJsonAsync<AuthResponse>())!);
    }

    private async Task<AuthResponse> LoginAsync(string email)
    {
        var res = await _client.PostAsJsonAsync("/api/auth/login", new { email, password = Password });
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<AuthResponse>())!;
    }

    private Task<HttpResponseMessage> Refresh(string token) =>
        _client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken = token });

    private async Task WithDb(Func<AppDbContext, Task> action)
    {
        using var scope = factory.Services.CreateScope();
        await action(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    /// <summary>Verifies an empty refresh request returns 400 Bad Request.</summary>
    [Fact]
    public async Task Missing_token_is_400()
    {
        var res = await _client.PostAsJsonAsync("/api/auth/refresh", new { });
        res.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    /// <summary>Verifies an unrecognized refresh token returns 401 Unauthorized.</summary>
    [Fact]
    public async Task Unknown_token_is_401() =>
        (await Refresh("definitely-not-a-real-token")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

    /// <summary>Verifies an expired refresh token returns 401 Unauthorized.</summary>
    [Fact]
    public async Task Expired_refresh_token_is_401()
    {
        var (_, auth) = await RegisterAsync();
        var hash = Hash(auth.RefreshToken);
        await WithDb(db => db.RefreshTokens.Where(t => t.TokenHash == hash)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.ExpiresAt, DateTime.UtcNow.AddMinutes(-1))));

        (await Refresh(auth.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    /// <summary>Verifies logout revokes only the logged-out device's refresh token.</summary>
    [Fact]
    public async Task Logout_ends_only_that_session()
    {
        var (email, phone) = await RegisterAsync();
        var laptop = await LoginAsync(email);

        await _client.PostAsJsonAsync("/api/auth/logout", new { refreshToken = phone.RefreshToken });

        (await Refresh(laptop.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.OK);

        (await Refresh(phone.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    /// <summary>Verifies replaying a logged-out refresh token revokes all remaining sessions for that user.</summary>
    [Fact]
    public async Task Replaying_a_logged_out_token_revokes_all_other_sessions()
    {
        var (email, phone) = await RegisterAsync();
        var laptop = await LoginAsync(email);

        await _client.PostAsJsonAsync("/api/auth/logout", new { refreshToken = phone.RefreshToken });
        await Refresh(phone.RefreshToken);                       

        (await Refresh(laptop.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    /// <summary>Verifies disabled users receive 403 Forbidden when refreshing tokens.</summary>
    [Fact]
    public async Task Disabled_user_cannot_refresh_403()
    {
        var (email, auth) = await RegisterAsync();
        await WithDb(db => db.Users.Where(u => u.Email == email)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.IsActive, false)));

        (await Refresh(auth.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    /// <summary>Verifies refresh tokens are stored as SHA-256 hashes rather than plain text.</summary>
    [Fact]
    public async Task Refresh_token_is_stored_hashed_never_in_plain_text()
    {
        var (_, auth) = await RegisterAsync();

        await WithDb(async db =>
        {
            var hashes = await db.RefreshTokens.AsNoTracking().Select(t => t.TokenHash).ToListAsync();
            hashes.Should().Contain(Hash(auth.RefreshToken));
            hashes.Should().NotContain(auth.RefreshToken);
        });
    }

    /// <summary>Verifies token rotation marks the prior token as revoked in the database.</summary>
    [Fact]
    public async Task Rotation_marks_the_old_token_revoked_in_the_database()
    {
        var (_, auth) = await RegisterAsync();
        await Refresh(auth.RefreshToken);

        await WithDb(async db =>
        {
            var old = await db.RefreshTokens.AsNoTracking().SingleAsync(t => t.TokenHash == Hash(auth.RefreshToken));
            old.RevokedAt.Should().NotBeNull();
        });
    }
}