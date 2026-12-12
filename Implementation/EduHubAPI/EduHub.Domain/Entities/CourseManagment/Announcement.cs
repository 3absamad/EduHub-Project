using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    /// <summary>Represents an announcement published for a course.</summary>
    public class Announcement
    {
        /// <summary>Gets or sets the announcement identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the course identifier.</summary>
        public int CourseId { get; set; }
        /// <summary>Gets or sets the announcement title.</summary>
        public string Title { get; set; } = string.Empty;
        /// <summary>Gets or sets the announcement message.</summary>
        public string Message { get; set; } = string.Empty;
        /// <summary>Gets or sets when the announcement was created.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Gets or sets the associated course.</summary>
        public Course Course { get; set; } = null!;
    }
}
