using EduHub.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>
/// Manages in-app notifications for the current user.
/// </summary>
[ApiController]
[Route("api/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationQueryService _notifications;

    public NotificationsController(INotificationQueryService notifications)
    {
        _notifications = notifications;
    }

    /// <summary>
    /// Gets all notifications for a user (unread first).
    /// </summary>
    /// <remarks>
    /// TODO: replace the "userId" query parameter with the authenticated user's id
    /// once Identity/JWT (ICurrentUserService) is wired up by Person 1.
    /// </remarks>
    [HttpGet]
    public async Task<IActionResult> GetMine([FromQuery] int userId, CancellationToken ct)
    {
        var result = await _notifications.GetForUserAsync(userId, ct);
        return Ok(result);
    }

    /// <summary>
    /// Marks a single notification as read.
    /// </summary>
    [HttpPost("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id, [FromQuery] int userId, CancellationToken ct)
    {
        await _notifications.MarkAsReadAsync(id, userId, ct);
        return NoContent();
    }

    /// <summary>
    /// Marks all of the user's notifications as read.
    /// </summary>
    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllAsRead([FromQuery] int userId, CancellationToken ct)
    {
        await _notifications.MarkAllAsReadAsync(userId, ct);
        return NoContent();
    }
}