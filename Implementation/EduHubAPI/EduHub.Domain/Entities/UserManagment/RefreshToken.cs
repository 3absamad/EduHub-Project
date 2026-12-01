using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.UserManagment
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string TokenHash { get; set; } = string.Empty;      // SHA-256 hex, never the raw token
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public string? CreatedByIp { get; set; }
        public string? RevokedByIp { get; set; }

        public User User { get; set; } = null!;
    }
}
