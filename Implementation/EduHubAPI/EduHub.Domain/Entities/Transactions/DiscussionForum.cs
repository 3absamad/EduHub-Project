using EduHub.Domain.Entities.CourseManagment;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.Transactions
{
    /// <summary>Represents a discussion forum associated with a course.</summary>
    public class DiscussionForum
    {
        /// <summary>Gets or sets the forum identifier.</summary>
        public int ForumId { get; set; }
        /// <summary>Gets or sets the course identifier.</summary>
        public int CourseId { get; set; }
        /// <summary>Gets or sets the discussion topic.</summary>
        public string Topic { get; set; } = string.Empty;

        /// <summary>Gets or sets the associated course.</summary>
        public Course Course { get; set; } = null!;
        /// <summary>Gets the posts in the forum.</summary>
        public ICollection<ForumPost> Posts { get; set; }  = new List<ForumPost>();
    }
}
