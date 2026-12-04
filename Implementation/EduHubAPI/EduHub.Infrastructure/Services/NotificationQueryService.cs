using EduHub.Application.Abstractions;
using EduHub.Application.Notifications;
using EduHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>
/// Default implementation of <see cref="INotificationQueryService"/> that reads
/// and updates notifications via <see cref="AppDbContext"/>.
/// </summary>
public class NotificationQueryService : INotificationQueryService
{
    private readonly AppDbContext _db;

    public NotificationQueryService(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<NotificationDto>> GetForUserAsync(int userId, CancellationToken ct = default)
    {
        return await _db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.IsRead == false)
            .ThenByDescending(n => n.CreatedAt)
            .Select(n => new NotificationDto(
                n.Id,
                n.UserId,
                n.Title,
                n.Message,
                n.Link,
                n.Type,
                n.IsRead,
                n.CreatedAt))
            .AsNoTracking()
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task MarkAsReadAsync(int notificationId, int userId, CancellationToken ct = default)
    {
        var notification = await _db.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId, ct);

        if (notification is null)
            return;

        notification.IsRead = true;
        await _db.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public async Task MarkAllAsReadAsync(int userId, CancellationToken ct = default)
    {
        // Loaded into memory (instead of ExecuteUpdateAsync) so this also works
        // against the in-memory provider used by unit tests, not just SQL Server.
        var unread = await _db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync(ct);

        foreach (var notification in unread)
            notification.IsRead = true;

        await _db.SaveChangesAsync(ct);
    }
}