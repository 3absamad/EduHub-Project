using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.UserManagment
{
    /// <summary>Records artificial intelligence usage for a user or system operation.</summary>
    public class AiUsageLog
    {
        /// <summary>Gets or sets the usage-log identifier.</summary>
        public long Id { get; set; }
        /// <summary>Gets or sets the optional user identifier.</summary>
        public int? UserId { get; set; }
        /// <summary>Gets or sets the AI feature name.</summary>
        public string Feature { get; set; } = string.Empty;
        /// <summary>Gets or sets the number of tokens used.</summary>
        public int Tokens { get; set; }
        /// <summary>Gets or sets when the usage occurred.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
