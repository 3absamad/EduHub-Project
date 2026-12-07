using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduHub.Web.Controllers;

[Authorize]
public class NotificationsController(ApiClient api) : Controller
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index(bool unreadOnly = false, int page = 1) =>
        View(await api.GetNotificationsAsync(CurrentUserId, unreadOnly, page));

    [HttpPost]
    public async Task<IActionResult> MarkRead(int id)
    {
        await api.MarkNotificationReadAsync(id, CurrentUserId);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> MarkAllRead()
    {
        await api.MarkAllNotificationsReadAsync(CurrentUserId);
        return RedirectToAction(nameof(Index));
    }
}