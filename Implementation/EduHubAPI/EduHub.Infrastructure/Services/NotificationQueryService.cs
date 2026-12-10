using EduHub.Application.Abstractions;
using EduHub.Application.Common;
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

    /// <summary>Initializes a new instance of <see cref="NotificationQueryService"/>.</summary>
    /// <param name="db">The application database context.</param>
    public NotificationQueryService(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<PagedList<NotificationDto>> GetForUserAsync(
        int userId, bool unreadOnly = false, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;

        var query = _db.Notifications.Where(n => n.UserId == userId);
        if (unreadOnly)
            query = query.Where(n => !n.IsRead);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(n => n.IsRead == false)
            .ThenByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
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

        return new PagedList<NotificationDto>(items, page, pageSize, totalCount);
    }

    /// <inheritdoc />
    public async Task<int> GetUnreadCountAsync(int userId, CancellationToken ct = default)
    {
        return await _db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead, ct);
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