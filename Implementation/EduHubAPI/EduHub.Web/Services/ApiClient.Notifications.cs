namespace EduHub.Web.Services;

/// <summary>Represents an application notification.</summary>
public sealed record AppNotification(int Id, int UserId, string Title, string Message, string? Link, string Type, bool IsRead, DateTime CreatedAt);

public sealed partial class ApiClient
{
    /// <summary>Gets a paginated notification list.</summary>
    public Task<ApiResult<Paged<AppNotification>>> GetNotificationsAsync(int userId, bool unreadOnly = false, int page = 1, int pageSize = 20) =>
        Send<Paged<AppNotification>>(HttpMethod.Get,
            $"api/notifications?userId={userId}&unreadOnly={unreadOnly}&page={page}&pageSize={pageSize}", withToken: true);

    /// <summary>Gets the number of unread notifications for a user.</summary>
    /// <param name="userId">The user identifier.</param>
    public Task<ApiResult<System.Text.Json.JsonElement>> GetUnreadCountAsync(int userId) =>
        Send<System.Text.Json.JsonElement>(HttpMethod.Get, $"api/notifications/unread-count?userId={userId}", withToken: true);

    /// <summary>Marks one notification as read.</summary>
    /// <param name="id">The notification identifier.</param>
    /// <param name="userId">The user identifier.</param>
    public Task<ApiResult<object>> MarkNotificationReadAsync(int id, int userId) =>
        Send<object>(HttpMethod.Post, $"api/notifications/{id}/read?userId={userId}", withToken: true);

    /// <summary>Marks all notifications for a user as read.</summary>
    /// <param name="userId">The user identifier.</param>
    public Task<ApiResult<object>> MarkAllNotificationsReadAsync(int userId) =>
        Send<object>(HttpMethod.Post, $"api/notifications/read-all?userId={userId}", withToken: true);
}
