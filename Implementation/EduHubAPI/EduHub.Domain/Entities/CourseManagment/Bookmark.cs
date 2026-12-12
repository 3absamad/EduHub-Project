using EduHub.Domain.Entities.UserManagment;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    /// <summary>Represents a student's bookmark for a lesson.</summary>
    public class Bookmark
    {
        /// <summary>Gets or sets the bookmark identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the student identifier.</summary>
        public int StudentId { get; set; }
        /// <summary>Gets or sets the lesson identifier.</summary>
        public int LessonId { get; set; }
        /// <summary>Gets or sets when the bookmark was created.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Gets or sets the student who created the bookmark.</summary>
        public Student Student { get; set; } = null!;
        /// <summary>Gets or sets the bookmarked lesson.</summary>
        public Lesson Lesson { get; set; } = null!;
    }
}
