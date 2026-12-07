namespace EduHub.Web.Services;

public sealed record AdminUser(int Id, string Email, string FullName, bool IsActive, List<string> Roles);
public sealed record AdminUserDetail(int Id, string Email, string FullName, bool IsActive, DateTime CreatedAt, List<string> Roles);
public sealed record PlatformSetting(string Key, string Value, string? Description);

public sealed partial class ApiClient
{
    public Task<ApiResult<Paged<AdminUser>>> SearchUsersAsync(string? search, string? role, bool? isActive, int page = 1, int pageSize = 20)
    {
        var qs = new List<string> { $"page={page}", $"pageSize={pageSize}" };
        if (!string.IsNullOrWhiteSpace(search)) qs.Add($"search={Uri.EscapeDataString(search)}");
        if (!string.IsNullOrWhiteSpace(role)) qs.Add($"role={Uri.EscapeDataString(role)}");
        if (isActive.HasValue) qs.Add($"isActive={isActive.Value}");
        return Send<Paged<AdminUser>>(HttpMethod.Get, $"api/admin/users?{string.Join("&", qs)}", withToken: true);
    }

    public Task<ApiResult<AdminUserDetail>> GetUserAsync(int id) =>
        Send<AdminUserDetail>(HttpMethod.Get, $"api/admin/users/{id}", withToken: true);

    public Task<ApiResult<object>> SetUserStatusAsync(int id, bool isActive) =>
        Send<object>(HttpMethod.Put, $"api/admin/users/{id}/status", isActive, withToken: true);

    public Task<ApiResult<List<PlatformSetting>>> GetSettingsAsync() =>
        Send<List<PlatformSetting>>(HttpMethod.Get, "api/admin/settings", withToken: true);

    public Task<ApiResult<object>> UpdateSettingAsync(string key, string value) =>
        Send<object>(HttpMethod.Put, $"api/admin/settings/{key}", value, withToken: true);
}