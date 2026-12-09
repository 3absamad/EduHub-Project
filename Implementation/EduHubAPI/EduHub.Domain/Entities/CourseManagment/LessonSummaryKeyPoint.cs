using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    /// <summary>Represents an ordered key point in a lesson summary.</summary>
    public class LessonSummaryKeyPoint
    {
        /// <summary>Gets or sets the key-point identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the summary identifier.</summary>
        public int LessonSummaryId { get; set; }
        /// <summary>Gets or sets the key-point text.</summary>
        public string Text { get; set; } = string.Empty;
        /// <summary>Gets or sets the display order.</summary>
        public int OrderIndex { get; set; }

        /// <summary>Gets or sets the parent lesson summary.</summary>
        public LessonSummary LessonSummary { get; set; } = null!;
    }
}
