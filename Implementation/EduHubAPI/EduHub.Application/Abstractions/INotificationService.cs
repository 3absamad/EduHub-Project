
namespace EduHub.Application.Abstractions
{
    public interface INotificationService
    {
        Task NotifyAsync(int userId, string title, string message, string? link = null, CancellationToken ct = default);
    }
}
