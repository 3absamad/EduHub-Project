using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    /// <summary>Represents an ordered module within a course.</summary>
    public class Module
    {
        /// <summary>Gets or sets the module identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the course identifier.</summary>
        public int CourseId { get; set; }
        /// <summary>Gets or sets the module title.</summary>
        public string Title { get; set; } = string.Empty;
        /// <summary>Gets or sets the module display order.</summary>
        public int OrderIndex { get; set; }

        /// <summary>Gets or sets the containing course.</summary>
        public Course Course { get; set; } = null!;
        /// <summary>Gets the lessons in the module.</summary>
        public ICollection<Lesson> Lessons { get; set; }  = new List<Lesson>();
    }
}
