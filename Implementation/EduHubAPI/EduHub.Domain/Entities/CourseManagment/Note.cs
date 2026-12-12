using EduHub.Domain.Entities.UserManagment;
using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    /// <summary>Represents a student's note for a lesson.</summary>
    public class Note
    {
        /// <summary>Gets or sets the note identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the student identifier.</summary>
        public int StudentId { get; set; }
        /// <summary>Gets or sets the lesson identifier.</summary>
        public int LessonId { get; set; }
        /// <summary>Gets or sets the note content.</summary>
        public string Content { get; set; } = string.Empty;
        /// <summary>Gets or sets when the note was created.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        /// <summary>Gets or sets when the note was last updated.</summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>Gets or sets the student who created the note.</summary>
        public Student Student { get; set; } = null!;
        /// <summary>Gets or sets the related lesson.</summary>
        public Lesson Lesson { get; set; } = null!;
    }
}
