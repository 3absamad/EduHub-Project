namespace EduHub.Web.Services;

public sealed record AppNotification(int Id, int UserId, string Title, string Message, string? Link, string Type, bool IsRead, DateTime CreatedAt);

public sealed partial class ApiClient
{
    public Task<ApiResult<Paged<AppNotification>>> GetNotificationsAsync(int userId, bool unreadOnly = false, int page = 1, int pageSize = 20) =>
        Send<Paged<AppNotification>>(HttpMethod.Get,
            $"api/notifications?userId={userId}&unreadOnly={unreadOnly}&page={page}&pageSize={pageSize}", withToken: true);

    public Task<ApiResult<object>> GetUnreadCountAsync(int userId) =>
        Send<object>(HttpMethod.Get, $"api/notifications/unread-count?userId={userId}", withToken: true);

    public Task<ApiResult<object>> MarkNotificationReadAsync(int id, int userId) =>
        Send<object>(HttpMethod.Post, $"api/notifications/{id}/read?userId={userId}", withToken: true);

    public Task<ApiResult<object>> MarkAllNotificationsReadAsync(int userId) =>
        Send<object>(HttpMethod.Post, $"api/notifications/read-all?userId={userId}", withToken: true);
}