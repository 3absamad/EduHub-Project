using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.UserManagment
{
    /// <summary>Represents an in-application notification.</summary>
    public class Notification
    {
        /// <summary>Gets or sets the notification identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the recipient user identifier.</summary>
        public int UserId { get; set; }
        /// <summary>Gets or sets the notification title.</summary>
        public string Title { get; set; } = string.Empty;
        /// <summary>Gets or sets the notification message.</summary>
        public string Message { get; set; } = string.Empty;
        /// <summary>Gets or sets the optional navigation link.</summary>
        public string? Link { get; set; }
        /// <summary>Gets or sets the notification type.</summary>
        public string Type { get; set; } = "General";
        /// <summary>Gets or sets whether the notification has been read.</summary>
        public bool IsRead { get; set; }
        /// <summary>Gets or sets when the notification was created.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Gets or sets the recipient user.</summary>
        public User User { get; set; } = null!;
    }
}
