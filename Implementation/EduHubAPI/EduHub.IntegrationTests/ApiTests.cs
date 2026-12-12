using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;

namespace EduHub.IntegrationTests;

/// <summary>Integration tests covering authentication, refresh tokens, role authorization, and admin seeding.</summary>
public sealed class ApiTests(AppFactory factory) : IClassFixture<AppFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static string NewEmail() => $"u{Guid.NewGuid():N}@test.local";

    private static async Task<AuthResponse> Auth(HttpResponseMessage res) =>
        (await res.Content.ReadFromJsonAsync<AuthResponse>())!;

    private Task<HttpResponseMessage> Register(string email, string role = "Student") =>
        _client.PostAsJsonAsync("/api/auth/register",
            new { email, password = "Passw0rd123", firstName = "T", lastName = "U", role });

    private Task<HttpResponseMessage> Refresh(string token) =>
        _client.PostAsJsonAsync("/api/auth/refresh", new { refreshToken = token });

    private Task<HttpResponseMessage> Get(string url, string? token)
    {
        var req = new HttpRequestMessage(HttpMethod.Get, url);
        if (token is not null) req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return _client.SendAsync(req);
    }

    // ---------- Authentication ----------
    /// <summary>Verifies user registration returns a token accepted by /api/auth/me.</summary>
    [Fact]
    public async Task Register_then_me_returns_the_user()
    {
        var email = NewEmail();
        var reg = await Register(email);
        reg.StatusCode.Should().Be(HttpStatusCode.Created);

        var me = await Get("/api/auth/me", (await Auth(reg)).Token);

        me.StatusCode.Should().Be(HttpStatusCode.OK);
        (await me.Content.ReadAsStringAsync()).Should().Contain(email);
    }

    /// <summary>Verifies /api/auth/me returns 401 when no token is provided.</summary>
    [Fact]
    public async Task Me_without_token_is_401() =>
        (await Get("/api/auth/me", null)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

    /// <summary>Verifies /api/auth/me returns 401 for an invalid JWT string.</summary>
    [Fact]
    public async Task Me_with_garbage_token_is_401() =>
        (await Get("/api/auth/me", "not.a.jwt")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

    /// <summary>Verifies login with an incorrect password returns 401.</summary>
    [Fact]
    public async Task Login_with_wrong_password_is_401()
    {
        var email = NewEmail();
        await Register(email);

        var res = await _client.PostAsJsonAsync("/api/auth/login", new { email, password = "Wrong123456" });

        res.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    /// <summary>Verifies duplicate registration returns 409 Conflict.</summary>
    [Fact]
    public async Task Duplicate_email_is_409()
    {
        var email = NewEmail();
        await Register(email);
        (await Register(email)).StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    // ---------- Refresh tokens ----------
    /// <summary>Verifies refresh rotates tokens and invalidates the previous refresh token.</summary>
    [Fact]
    public async Task Refresh_returns_new_tokens_and_old_one_stops_working()
    {
        var first = await Auth(await Register(NewEmail()));

        var res = await Refresh(first.RefreshToken);
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        (await Auth(res)).RefreshToken.Should().NotBe(first.RefreshToken);

        (await Refresh(first.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    /// <summary>Verifies replaying a rotated refresh token revokes the entire token family.</summary>
    [Fact]
    public async Task Replaying_an_old_refresh_token_kills_the_newest_one_too()
    {
        var first = await Auth(await Register(NewEmail()));
        var second = await Auth(await Refresh(first.RefreshToken));

        await Refresh(first.RefreshToken);                                   // replay

        (await Refresh(second.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    /// <summary>Verifies logging out revokes the provided refresh token.</summary>
    [Fact]
    public async Task Logout_revokes_the_refresh_token()
    {
        var auth = await Auth(await Register(NewEmail()));

        await _client.PostAsJsonAsync("/api/auth/logout", new { refreshToken = auth.RefreshToken });

        (await Refresh(auth.RefreshToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ---------- Authorization ----------
    /// <summary>Verifies unauthenticated access to admin endpoints returns 401.</summary>
    [Fact]
    public async Task Admin_endpoint_without_token_is_401() =>
        (await Get("/api/admin/courses/pending", null)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

    /// <summary>Verifies students are forbidden from accessing admin endpoints.</summary>
    [Fact]
    public async Task Student_on_admin_endpoint_is_403()
    {
        var student = await Auth(await Register(NewEmail(), "Student"));
        (await Get("/api/admin/courses/pending", student.Token)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    /// <summary>Verifies instructors are forbidden from accessing student-only endpoints.</summary>
    [Fact]
    public async Task Instructor_on_student_endpoint_is_403()
    {
        var instructor = await Auth(await Register(NewEmail(), "Instructor"));
        (await Get("/api/bookmarks", instructor.Token)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    /// <summary>Verifies public registration rejects the Admin role.</summary>
    [Fact]
    public async Task Cannot_register_as_admin() =>
        (await Register(NewEmail(), "Admin")).StatusCode.Should().Be(HttpStatusCode.BadRequest);

    // ---------- Seeding ----------
    /// <summary>Verifies the seeded administrator account can authenticate and access admin endpoints.</summary>
    [Fact]
    public async Task Seeded_admin_can_login_and_reach_admin_endpoint()
    {
        var res = await _client.PostAsJsonAsync("/api/auth/login",
            new { email = AppFactory.AdminEmail, password = AppFactory.AdminPassword });
        res.StatusCode.Should().Be(HttpStatusCode.OK);

        var admin = await Auth(res);
        admin.Roles.Should().Contain("Admin");
        (await Get("/api/admin/courses/pending", admin.Token)).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}

/// <summary>Integration tests verifying authentication rate limiting.</summary>
public class RateLimitTests
{
    /// <summary>Verifies exceeding the login rate limit returns 429 with a Retry-After header.</summary>
    [Fact]
    public async Task Fourth_login_attempt_in_a_minute_is_429_with_retry_after()
    {
        await using var factory = new LowLimitAppFactory();   // limit = 3
        var client = factory.CreateClient();

        for (var i = 0; i < 3; i++)
            (await client.PostAsJsonAsync("/api/auth/login", new { email = "x@test.com", password = "Wrong123456" }))
                .StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var blocked = await client.PostAsJsonAsync("/api/auth/login", new { email = "x@test.com", password = "Wrong123456" });

        blocked.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        blocked.Headers.RetryAfter.Should().NotBeNull();
    }
}