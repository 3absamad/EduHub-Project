using EduHub.Application.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduHubAPI.Controllers;

/// <summary>
/// Manages in-app notifications for the current authenticated user.
/// </summary>
[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationQueryService _notifications;

    /// <summary>Initializes a new instance of the controller.</summary>
    /// <param name="notifications">The notification query service.</param>
    public NotificationsController(INotificationQueryService notifications)
    {
        _notifications = notifications;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>
    /// Gets a page of notifications for the current user (unread first), optionally restricted to unread only.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetMine(
        [FromQuery] bool unreadOnly = false,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await _notifications.GetForUserAsync(CurrentUserId, unreadOnly, page, pageSize, ct);
        return Ok(result);
    }

    /// <summary>
    /// Gets the number of unread notifications for the current user.
    /// </summary>
    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount(CancellationToken ct)
    {
        var count = await _notifications.GetUnreadCountAsync(CurrentUserId, ct);
        return Ok(new { unreadCount = count });
    }

    /// <summary>
    /// Marks a single notification as read (only if it belongs to the current user).
    /// </summary>
    [HttpPost("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id, CancellationToken ct)
    {
        await _notifications.MarkAsReadAsync(id, CurrentUserId, ct);
        return NoContent();
    }

    /// <summary>
    /// Marks all of the current user's notifications as read.
    /// </summary>
    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken ct)
    {
        await _notifications.MarkAllAsReadAsync(CurrentUserId, ct);
        return NoContent();
    }
}
