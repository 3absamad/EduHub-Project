using System.Security.Claims;
using System.Text.RegularExpressions;
using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

/// <summary>Displays the current user's notifications.</summary>
/// <param name="api">The API client.</param>
[Authorize]
public class NotificationsController(ApiClient api) : Controller
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Lists the current user's notifications.</summary>
    public async Task<IActionResult> Index(bool unreadOnly = false, int page = 1) =>
        View(await api.GetNotificationsAsync(CurrentUserId, unreadOnly, page));

    /// <summary>Marks a notification as read and opens the page it points to.</summary>
    /// <param name="id">The notification identifier.</param>
    /// <param name="link">The link stored on the notification (API-style path).</param>
    public async Task<IActionResult> Open(int id, string? link)
    {
        await api.MarkNotificationReadAsync(id, CurrentUserId);

        if (string.IsNullOrWhiteSpace(link))
            return RedirectToAction(nameof(Index));

        // "/courses/5/announcements" -> the course announcements page
        var announcements = Regex.Match(link, @"^/courses/(\d+)/announcements/?$", RegexOptions.IgnoreCase);
        if (announcements.Success)
            return RedirectToAction("Announcements", "CourseCommunity", new { courseId = int.Parse(announcements.Groups[1].Value) });

        // "/courses/5" -> the course details page
        var course = Regex.Match(link, @"^/courses/(\d+)/?$", RegexOptions.IgnoreCase);
        if (course.Success)
            return RedirectToAction("Details", "Courses", new { id = int.Parse(course.Groups[1].Value) });

        // Unknown link format: stay on the notifications page.
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Marks a single notification as read.</summary>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int id)
    {
        await api.MarkNotificationReadAsync(id, CurrentUserId);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Marks all of the current user's notifications as read.</summary>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead()
    {
        await api.MarkAllNotificationsReadAsync(CurrentUserId);
        TempData["Success"] = "All notifications marked as read.";
        return RedirectToAction(nameof(Index));
    }
}
