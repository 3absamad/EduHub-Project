namespace EduHub.Application.Abstractions;

/// <summary>Abstraction for sending in-app notifications to users.</summary>
public interface INotificationService
{
    /// <summary>Sends a notification to the specified user.</summary>
    /// <param name="userId">The recipient user identifier.</param>
    /// <param name="title">The notification title.</param>
    /// <param name="message">The notification message.</param>
    /// <param name="link">An optional navigation link.</param>
    /// <param name="ct">A token for cancelling the operation.</param>
    Task NotifyAsync(int userId, string title, string message, string? link = null, CancellationToken ct = default);
}
