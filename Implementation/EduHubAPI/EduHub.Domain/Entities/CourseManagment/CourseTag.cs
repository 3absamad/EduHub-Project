using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    /// <summary>Represents a tag assigned to a course.</summary>
    public class CourseTag
    {
        /// <summary>Gets or sets the tag identifier.</summary>
        public int TagId { get; set; }
        /// <summary>Gets or sets the course identifier.</summary>
        public int CourseId { get; set; }
        /// <summary>Gets or sets the tag text.</summary>
        public string TagName { get; set; } = string.Empty;

        /// <summary>Gets or sets the tagged course.</summary>
        public Course Course { get; set; } = null!;
    }
}
