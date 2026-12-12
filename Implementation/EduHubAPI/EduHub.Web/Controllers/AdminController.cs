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

    /// <summary>Displays the full details of a single user.</summary>
    /// <param name="id">The user identifier.</param>
    public async Task<IActionResult> UserDetails(int id) =>
        View(await api.GetUserAsync(id));

    /// <summary>Updates a user's active status and reports the outcome.</summary>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetUserStatus(int id, bool isActive, string? search, string? role, int page = 1, bool fromDetails = false)
    {
        var result = await api.SetUserStatusAsync(id, isActive);

        if (result.Ok)
            TempData["Success"] = isActive ? "User activated." : "User deactivated.";
        else
            TempData["Error"] = result.Error ?? "Could not update the user's status.";

        return fromDetails
            ? RedirectToAction(nameof(UserDetails), new { id })
            : RedirectToAction(nameof(Users), new { search, role, page });
    }

    /// <summary>Displays platform settings.</summary>
    public async Task<IActionResult> Settings() => View(await api.GetSettingsAsync());

    /// <summary>Updates a platform setting and reports the outcome.</summary>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSetting(string key, string value)
    {
        var result = await api.UpdateSettingAsync(key, value);

        if (result.Ok)
            TempData["Success"] = $"Setting '{key}' saved.";
        else
            TempData["Error"] = result.Error ?? $"Could not save setting '{key}'.";

        return RedirectToAction(nameof(Settings));
    }
}
