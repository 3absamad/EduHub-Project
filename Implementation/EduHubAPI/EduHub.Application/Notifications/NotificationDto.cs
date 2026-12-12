namespace EduHub.Application.Notifications
{
    /// <summary>
    /// Represents a notification returned to the client.
    /// </summary>
    /// <param name="Id">The notification identifier.</param>
    /// <param name="UserId">The recipient user identifier.</param>
    /// <param name="Title">The notification title.</param>
    /// <param name="Message">The notification message.</param>
    /// <param name="Link">An optional navigation link.</param>
    /// <param name="Type">The notification type.</param>
    /// <param name="IsRead">Whether the notification has been read.</param>
    /// <param name="CreatedAt">The notification creation time.</param>
    public record NotificationDto(
        int Id,
        int UserId,
        string Title,
        string Message,
        string? Link,
        string Type,
        bool IsRead,
        DateTime CreatedAt
    );
}
