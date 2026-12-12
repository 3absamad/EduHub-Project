using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.UserManagment
{
    /// <summary>Represents a persisted refresh token record.</summary>
    public class RefreshToken
    {
        /// <summary>Gets or sets the refresh-token identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the user identifier.</summary>
        public int UserId { get; set; }
        /// <summary>Gets or sets the SHA-256 hash of the token.</summary>
        public string TokenHash { get; set; } = string.Empty;      // SHA-256 hex, never the raw token
        /// <summary>Gets or sets when the token was created.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        /// <summary>Gets or sets when the token expires.</summary>
        public DateTime ExpiresAt { get; set; }
        /// <summary>Gets or sets when the token was revoked.</summary>
        public DateTime? RevokedAt { get; set; }
        /// <summary>Gets or sets the IP address that created the token.</summary>
        public string? CreatedByIp { get; set; }
        /// <summary>Gets or sets the IP address that revoked the token.</summary>
        public string? RevokedByIp { get; set; }

        /// <summary>Gets or sets the associated user.</summary>
        public User User { get; set; } = null!;
    }
}
