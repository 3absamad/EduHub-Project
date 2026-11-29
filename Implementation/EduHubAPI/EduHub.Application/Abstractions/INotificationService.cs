namespace EduHub.Application.Abstractions
{
    /// <summary>
    /// Sends in-app notifications to users (e.g. payment success, course approval, new announcement).
    /// </summary>
    public interface INotificationService
    {
        /// <summary>
        /// Creates and stores a notification for the given user.
        /// </summary>
        /// <param name="userId">The id of the user to notify.</param>
        /// <param name="title">Short notification title.</param>
        /// <param name="message">Notification body text.</param>
        /// <param name="link">Optional relative link the user is taken to when clicking the notification.</param>
        Task NotifyAsync(int userId, string title, string message, string? link = null);
    }
}