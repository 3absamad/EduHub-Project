namespace EduHub.Application.Abstractions;

/// <summary>Abstraction for sending in-app notifications to users.</summary>
public interface INotificationService
{
    /// <summary>Sends a notification to the specified user.</summary>
    Task NotifyAsync(int userId, string title, string message, string? link = null, CancellationToken ct = default);
}
