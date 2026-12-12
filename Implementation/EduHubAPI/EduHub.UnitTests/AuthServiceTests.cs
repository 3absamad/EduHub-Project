using System.Security.Cryptography;
using System.Text;
using EduHub.Application.Auth;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Infrastructure.Auth;
using EduHub.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;

namespace EduHub.UnitTests;

/// <summary>
/// Unit tests for <see cref="AuthService"/> covering login validation, refresh token rotation, and reuse revocation.
/// </summary>
public sealed class AuthServiceTests : IDisposable
{
    private readonly SqliteConnection _conn = new("DataSource=:memory:");
    private readonly AppDbContext _db;
    private readonly Mock<UserManager<User>> _users;
    private readonly Mock<SignInManager<User>> _signInManager;
    private readonly AuthService _sut;

    /// <summary>
    /// Initializes an in-memory SQLite database and authentication service dependencies for testing.
    /// </summary>
    public AuthServiceTests()
    {
        _conn.Open();
        _db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_conn).Options);
        _db.Database.EnsureCreated();

        _users = new Mock<UserManager<User>>(new Mock<IUserStore<User>>().Object,
            null!, null!, null!, null!, null!, null!, null!, null!);
        _users.Setup(u => u.GetRolesAsync(It.IsAny<User>())).ReturnsAsync(new List<string> { "Student" });

        _signInManager = new Mock<SignInManager<User>>(_users.Object,
            new Mock<Microsoft.AspNetCore.Http.IHttpContextAccessor>().Object,
            new Mock<IUserClaimsPrincipalFactory<User>>().Object,
            null!, null!, null!, null!);

        var tokens = new Mock<ITokenService>();
        tokens.Setup(t => t.CreateToken(It.IsAny<User>(), It.IsAny<IList<string>>())).Returns("access");

        _sut = new AuthService(_users.Object, _signInManager.Object, _db, tokens.Object,
            Options.Create(new JwtOptions { ExpiryMinutes = 30, RefreshTokenDays = 15 }),
            NullLogger<AuthService>.Instance);
    }

    /// <summary>
    /// Disposes the test database context and SQLite connection.
    /// </summary>
    public void Dispose() { _db.Dispose(); _conn.Dispose(); }

    private static string Hash(string raw) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));

    private async Task<User> AddUser(string email = "u@test.com")
    {
        var u = new User { UserName = email, NormalizedUserName = email.ToUpper(), Email = email, NormalizedEmail = email.ToUpper(), FirstName = "A", LastName = "B" };
        _db.Users.Add(u);
        await _db.SaveChangesAsync();
        _users.Setup(m => m.FindByIdAsync(u.Id.ToString())).ReturnsAsync(u);
        return u;
    }

    private async Task AddToken(User u, string raw, bool revoked = false, int days = 1)
    {
        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = u.Id,
            TokenHash = Hash(raw),
            ExpiresAt = DateTime.UtcNow.AddDays(days),
            RevokedAt = revoked ? DateTime.UtcNow.AddMinutes(-1) : null
        });
        await _db.SaveChangesAsync();
    }

    /// <summary>
    /// Verifies that logging in with an incorrect password returns an unauthorized error.
    /// </summary>
    [Fact]
    public async Task Login_with_wrong_password_is_unauthorized()
    {
        var u = await AddUser();
        _users.Setup(m => m.FindByEmailAsync(u.Email!)).ReturnsAsync(u);
        _signInManager.Setup(m => m.CheckPasswordSignInAsync(u, "bad", true))
            .ReturnsAsync(SignInResult.Failed);
        _users.Setup(m => m.IsLockedOutAsync(u)).ReturnsAsync(false);

        var r = await _sut.LoginAsync(new LoginRequest { Email = u.Email!, Password = "bad" }, default);

        r.IsSuccess.Should().BeFalse();
        r.Type.Should().Be(ErrorType.Unauthorized);
    }

    /// <summary>
    /// Verifies that logging in with an unknown email returns the same error message as an incorrect password.
    /// </summary>
    [Fact]
    public async Task Login_with_unknown_email_returns_same_message_as_wrong_password()
    {
        _users.Setup(m => m.FindByEmailAsync("missing@test.com")).ReturnsAsync((User?)null);

        var r = await _sut.LoginAsync(new LoginRequest { Email = "missing@test.com", Password = "whatever" }, default);

        r.IsSuccess.Should().BeFalse();
        r.Type.Should().Be(ErrorType.Unauthorized);
        r.Error.Should().Be("Invalid email or password");
    }

    /// <summary>
    /// Verifies that refreshing a valid session rotates the refresh token.
    /// </summary>
    [Fact]
    public async Task Refresh_rotates_the_token()
    {
        var u = await AddUser();
        await AddToken(u, "old");

        var r = await _sut.RefreshAsync(new RefreshTokenRequest { RefreshToken = "old" }, default);

        r.IsSuccess.Should().BeTrue();
        var all = await _db.RefreshTokens.AsNoTracking().ToListAsync();
        all.Single(t => t.TokenHash == Hash("old")).RevokedAt.Should().NotBeNull();
        all.Single(t => t.TokenHash == Hash(r.Value!.RefreshToken)).RevokedAt.Should().BeNull();
    }

    /// <summary>
    /// Verifies that refreshing with an expired refresh token returns an unauthorized error.
    /// </summary>
    [Fact]
    public async Task Refresh_with_expired_token_is_unauthorized()
    {
        var u = await AddUser();
        await AddToken(u, "expired", days: -1);

        var r = await _sut.RefreshAsync(new RefreshTokenRequest { RefreshToken = "expired" }, default);

        r.Type.Should().Be(ErrorType.Unauthorized);
    }

    /// <summary>
    /// Verifies that replaying a revoked refresh token revokes all active sessions for that user.
    /// </summary>
    [Fact]
    public async Task Reusing_a_revoked_token_revokes_all_sessions_of_that_user()
    {
        var u = await AddUser();
        await AddToken(u, "stolen", revoked: true);
        await AddToken(u, "active");

        var r = await _sut.RefreshAsync(new RefreshTokenRequest { RefreshToken = "stolen" }, default);

        r.Type.Should().Be(ErrorType.Unauthorized);
        (await _db.RefreshTokens.AsNoTracking().ToListAsync()).Should().OnlyContain(t => t.RevokedAt != null);
    }
}