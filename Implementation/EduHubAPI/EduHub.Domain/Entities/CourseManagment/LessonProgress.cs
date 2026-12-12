using EduHub.Domain.Entities.UserManagment;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    /// <summary>Represents a student's completion of a lesson.</summary>
    public class LessonProgress
    {
        /// <summary>Gets or sets the progress identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the student identifier.</summary>
        public int StudentId { get; set; }
        /// <summary>Gets or sets the lesson identifier.</summary>
        public int LessonId { get; set; }
        /// <summary>Gets or sets when the lesson was completed.</summary>
        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Gets or sets the student.</summary>
        public Student Student { get; set; } = null!;
        /// <summary>Gets or sets the completed lesson.</summary>
        public Lesson Lesson { get; set; } = null!;
    }
}
