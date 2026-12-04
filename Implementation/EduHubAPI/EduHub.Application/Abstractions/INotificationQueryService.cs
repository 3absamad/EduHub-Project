using EduHub.Application.Notifications;

namespace EduHub.Application.Abstractions;

/// <summary>
/// Reads and updates notifications for a specific user
/// (listing, marking as read). Separate from <see cref="INotificationService"/>,
/// which is used by other modules to create/send notifications.
/// </summary>
public interface INotificationQueryService
{
    Task<IReadOnlyList<NotificationDto>> GetForUserAsync(int userId, CancellationToken ct = default);
    Task MarkAsReadAsync(int notificationId, int userId, CancellationToken ct = default);
    Task MarkAllAsReadAsync(int userId, CancellationToken ct = default);
}