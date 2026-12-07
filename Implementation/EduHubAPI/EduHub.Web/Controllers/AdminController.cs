using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(ApiClient api) : Controller
{
    public async Task<IActionResult> Users(string? search, string? role, bool? isActive, int page = 1) =>
        View(await api.SearchUsersAsync(search, role, isActive, page));

    [HttpPost]
    public async Task<IActionResult> SetUserStatus(int id, bool isActive, string? search, string? role, int page = 1)
    {
        await api.SetUserStatusAsync(id, isActive);
        return RedirectToAction(nameof(Users), new { search, role, page });
    }

    public async Task<IActionResult> Settings() => View(await api.GetSettingsAsync());

    [HttpPost]
    public async Task<IActionResult> UpdateSetting(string key, string value)
    {
        await api.UpdateSettingAsync(key, value);
        return RedirectToAction(nameof(Settings));
    }
}