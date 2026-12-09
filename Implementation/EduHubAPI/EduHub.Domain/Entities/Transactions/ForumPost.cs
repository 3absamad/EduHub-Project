using EduHub.Domain.Entities.UserManagment;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.Transactions
{
    /// <summary>Represents a post published in a discussion forum.</summary>
    public class ForumPost
    {
        /// <summary>Gets or sets the post identifier.</summary>
        public int PostId { get; set; }
        /// <summary>Gets or sets the forum identifier.</summary>
        public int ForumId { get; set; }
        /// <summary>Gets or sets the author user identifier.</summary>
        public int UserId { get; set; }
        /// <summary>Gets or sets the post message.</summary>
        public string Message { get; set; } = string.Empty;
        /// <summary>Gets or sets when the post was published.</summary>
        public DateTime PostedAt { get; set; }

        /// <summary>Gets or sets the containing forum.</summary>
        public DiscussionForum Forum { get; set; } = null!;
        /// <summary>Gets or sets the post author.</summary>
        public User User { get; set; } = null!;
    }
}
