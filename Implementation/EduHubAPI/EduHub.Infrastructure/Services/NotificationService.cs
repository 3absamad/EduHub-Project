using EduHub.Application.Abstractions;
using EduHub.Application.Persistence;
using EduHub.Domain.Entities.UserManagment;

namespace EduHub.Infrastructure.Services;

/// <summary>Unit-of-Work backed implementation of <see cref="INotificationService"/>.</summary>
public sealed class NotificationService(IUnitOfWork unitOfWork) : INotificationService
{
    /// <inheritdoc />
    public async Task NotifyAsync(int userId, string title, string message, string? link = null, CancellationToken ct = default)
    {
        var notification = new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Link = link,
            Type = "General",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await unitOfWork.Repository<Notification>().AddAsync(notification, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
