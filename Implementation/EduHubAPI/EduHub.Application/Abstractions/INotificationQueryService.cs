using EduHub.Application.Common;
using EduHub.Application.Notifications;

namespace EduHub.Application.Abstractions;

/// <summary>
/// Reads and updates notifications for a specific user
/// (listing, marking as read). Separate from <see cref="INotificationService"/>,
/// which is used by other modules to create/send notifications.
/// </summary>
public interface INotificationQueryService
{
    /// <summary>
    /// Returns a page of the user's notifications (unread first, then newest first),
    /// optionally restricted to unread notifications only.
    /// </summary>
    Task<PagedList<NotificationDto>> GetForUserAsync(
        int userId, bool unreadOnly = false, int page = 1, int pageSize = 20, CancellationToken ct = default);

    /// <summary>
    /// Returns the number of unread notifications for the user.
    /// </summary>
    Task<int> GetUnreadCountAsync(int userId, CancellationToken ct = default);

    Task MarkAsReadAsync(int notificationId, int userId, CancellationToken ct = default);
    Task MarkAllAsReadAsync(int userId, CancellationToken ct = default);
}