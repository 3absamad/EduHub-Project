using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.UserManagment
{
    public class AiUsageLog
    {
        public long Id { get; set; }
        public int? UserId { get; set; }
        public string Feature { get; set; } = string.Empty;
        public int Tokens { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
