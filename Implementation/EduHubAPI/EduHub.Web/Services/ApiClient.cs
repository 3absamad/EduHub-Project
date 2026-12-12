using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;

namespace EduHub.Web.Services;

/// <summary>Authentication response returned by the API.</summary>
public sealed record AuthResponse(string Token, DateTime ExpiresAtUtc, string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc, int UserId, string Email, string FullName, List<string> Roles);
/// <summary>Course summary returned by the API.</summary>
public sealed record Course(
    int Id,
    string Title,
    string Description,
    string? ThumbnailUrl,
    decimal Price,
    string InstructorName,
    string CategoryName,
    double AverageRating,
    int RatingCount,
    int Status = 0,
    string? RejectionReason = null,
    int SubCategoryId = 0,
    string? SubCategoryName = null,
    int Level = 0,
    int InstructorId = 0);
/// <summary>Paginated API response.</summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed record Paged<T>(List<T> Items, int Page, int PageSize, int TotalCount);
/// <summary>Represents an API operation result.</summary>
/// <typeparam name="T">The response data type.</typeparam>
public sealed record ApiResult<T>(int Status, T? Data, string? Error)
{
    /// <summary>Gets a value indicating whether the request succeeded.</summary>
    public bool Ok => Status is >= 200 and < 300;
}

/// <summary>Client for calling the EduHub API from the web application.</summary>
/// <param name="http">The HTTP client.</param>
/// <param name="accessor">The current HTTP context accessor.</param>
public sealed partial class ApiClient(HttpClient http, IHttpContextAccessor accessor)
{
    /// <summary>Authenticates a user.</summary>
    public Task<ApiResult<AuthResponse>> LoginAsync(string email, string password) =>
        Send<AuthResponse>(HttpMethod.Post, "api/auth/login", new { email, password });

    /// <summary>Registers a new user.</summary>
    public Task<ApiResult<AuthResponse>> RegisterAsync(string firstName, string lastName, string email, string password, string role) =>
        Send<AuthResponse>(HttpMethod.Post, "api/auth/register", new { email, password, firstName, lastName, role });

    /// <summary>Signs in with a Google ID token (the credential from Google Identity Services).</summary>
    public Task<ApiResult<AuthResponse>> GoogleLoginAsync(string idToken) =>
        Send<AuthResponse>(HttpMethod.Post, "api/auth/google", new { idToken });

    /// <summary>Refreshes an access token.</summary>
    public Task<ApiResult<AuthResponse>> RefreshAsync(string refreshToken) =>
        Send<AuthResponse>(HttpMethod.Post, "api/auth/refresh", new { refreshToken });

    /// <summary>Logs out a user using a refresh token.</summary>
    public Task<ApiResult<object>> LogoutAsync(string refreshToken) =>
        Send<object>(HttpMethod.Post, "api/auth/logout", new { refreshToken });

    /// <summary>Gets a paginated list of courses.</summary>
    public Task<ApiResult<Paged<Course>>> CoursesAsync() =>
        Send<Paged<Course>>(HttpMethod.Get, "api/courses");

    /// <summary>Gets courses owned by the current instructor.</summary>
    public Task<ApiResult<List<Course>>> MyCoursesAsync() =>
        Send<List<Course>>(HttpMethod.Get, "api/courses/mine", withToken: true);

    private async Task<ApiResult<T>> Send<T>(HttpMethod method, string url, object? body = null, bool withToken = false)
    {
        var req = new HttpRequestMessage(method, url);
        if (body is not null) req.Content = JsonContent.Create(body);
        if (withToken && await accessor.HttpContext!.GetTokenAsync("access_token") is { } token)
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            using var res = await http.SendAsync(req);
            if (!res.IsSuccessStatusCode) return new((int)res.StatusCode, default, await ErrorAsync(res));
            var data = typeof(T) == typeof(object) ? default : await res.Content.ReadFromJsonAsync<T>();
            return new((int)res.StatusCode, data, null);
        }
        catch (HttpRequestException)
        {
            return new(0, default, "The server could not be reached. Please try again in a moment.");
        }
        catch (TaskCanceledException)   // HttpClient timeout (e.g. a slow AI answer) - do not crash the page
        {
            return new(0, default, "The request took too long. Please try again.");
        }
    }

    private static async Task<string> ErrorAsync(HttpResponseMessage res)
    {
        try
        {
            var json = await res.Content.ReadFromJsonAsync<JsonElement>();
            if (json.TryGetProperty("detail", out var d) && d.GetString() is { Length: > 0 } detail) return detail;
            if (json.TryGetProperty("errors", out var e))
                return string.Join(" ", e.EnumerateObject().SelectMany(p => p.Value.EnumerateArray().Select(x => x.GetString())));
        }
        catch { }

        return res.StatusCode == System.Net.HttpStatusCode.TooManyRequests
            ? "Too many attempts. Please wait a minute and try again."
            : $"Request failed ({(int)res.StatusCode}).";
    }
}
