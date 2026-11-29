namespace EduHub.Application.Notifications
{
    /// <summary>
    /// Represents a notification returned to the client.
    /// </summary>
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