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
    /// <param name="userId">The user identifier.</param>
    /// <param name="unreadOnly">Whether to return only unread notifications.</param>
    /// <param name="page">The one-based page number.</param>
    /// <param name="pageSize">The number of notifications per page.</param>
    /// <param name="ct">A token for cancelling the operation.</param>
    /// <returns>A paged notification result.</returns>
    Task<PagedList<NotificationDto>> GetForUserAsync(
        int userId, bool unreadOnly = false, int page = 1, int pageSize = 20, CancellationToken ct = default);

    /// <summary>
    /// Returns the number of unread notifications for the user.
    /// </summary>
    /// <param name="userId">The user identifier.</param>
    /// <param name="ct">A token for cancelling the operation.</param>
    /// <returns>The unread notification count.</returns>
    Task<int> GetUnreadCountAsync(int userId, CancellationToken ct = default);

    /// <summary>Marks one notification as read for a user.</summary>
    /// <param name="notificationId">The notification identifier.</param>
    /// <param name="userId">The user identifier.</param>
    /// <param name="ct">A token for cancelling the operation.</param>
    Task MarkAsReadAsync(int notificationId, int userId, CancellationToken ct = default);

    /// <summary>Marks all notifications as read for a user.</summary>
    /// <param name="userId">The user identifier.</param>
    /// <param name="ct">A token for cancelling the operation.</param>
    Task MarkAllAsReadAsync(int userId, CancellationToken ct = default);
}
