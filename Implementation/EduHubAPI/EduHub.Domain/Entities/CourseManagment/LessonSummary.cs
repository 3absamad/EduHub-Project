using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    /// <summary>Represents an AI-generated summary for a lesson.</summary>
    public class LessonSummary
    {
        /// <summary>Gets or sets the summary identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the lesson identifier.</summary>
        public int LessonId { get; set; }
        /// <summary>Gets or sets the summary text.</summary>
        public string SummaryText { get; set; } = string.Empty;
        /// <summary>Gets or sets when the summary was generated.</summary>
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Gets or sets the summarized lesson.</summary>
        public Lesson Lesson { get; set; } = null!;
        /// <summary>Gets the key points extracted from the summary.</summary>
        public ICollection<LessonSummaryKeyPoint> KeyPoints { get; set; } = new List<LessonSummaryKeyPoint>();
    }
}
