using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

/// <summary>Displays administrator pages.</summary>
/// <param name="api">The API client.</param>
[Authorize(Roles = "Admin")]
public class AdminController(ApiClient api) : Controller
{
    /// <summary>Displays the user administration page.</summary>
    public async Task<IActionResult> Users(string? search, string? role, bool? isActive, int page = 1) =>
        View(await api.SearchUsersAsync(search, role, isActive, page));

    /// <summary>Updates a user's active status.</summary>
    [HttpPost]
    public async Task<IActionResult> SetUserStatus(int id, bool isActive, string? search, string? role, int page = 1)
    {
        await api.SetUserStatusAsync(id, isActive);
        return RedirectToAction(nameof(Users), new { search, role, page });
    }

    /// <summary>Displays platform settings.</summary>
    public async Task<IActionResult> Settings() => View(await api.GetSettingsAsync());

    /// <summary>Updates a platform setting.</summary>
    [HttpPost]
    public async Task<IActionResult> UpdateSetting(string key, string value)
    {
        await api.UpdateSettingAsync(key, value);
        return RedirectToAction(nameof(Settings));
    }
}
