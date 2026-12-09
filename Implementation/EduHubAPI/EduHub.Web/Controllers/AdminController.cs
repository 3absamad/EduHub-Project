using EduHub.Web.Models;
using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

/// <summary>Displays administrator pages.</summary>
/// <param name="api">The API client.</param>
[Authorize(Roles = "Admin")]
public class AdminController(ApiClient api) : Controller
{
    /// <summary>Displays the unified administrator dashboard.</summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var pendingTask = api.PendingCoursesAsync(1, 5);
        var usersTask = api.SearchUsersAsync(null, null, null, 1, 1);
        var couponsTask = api.CouponsAsync(1, 1);
        var settingsTask = api.GetSettingsAsync();

        await Task.WhenAll(pendingTask, usersTask, couponsTask, settingsTask);

        return View(new AdminDashboardViewModel
        {
            PendingCoursesCount = pendingTask.Result.Ok ? pendingTask.Result.Data?.TotalCount ?? 0 : 0,
            PendingCourses = pendingTask.Result.Ok ? pendingTask.Result.Data?.Items ?? [] : [],
            TotalUsersCount = usersTask.Result.Ok ? usersTask.Result.Data?.TotalCount ?? 0 : 0,
            TotalCouponsCount = couponsTask.Result.Ok ? couponsTask.Result.Data?.TotalCount ?? 0 : 0,
            SettingsCount = settingsTask.Result.Ok ? settingsTask.Result.Data?.Count ?? 0 : 0
        });
    }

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
