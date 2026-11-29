using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    public class LessonSummary
    {
        public int Id { get; set; }
        public int LessonId { get; set; }
        public string SummaryText { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

        public Lesson Lesson { get; set; } = null!;
        public ICollection<LessonSummaryKeyPoint> KeyPoints { get; set; } = new List<LessonSummaryKeyPoint>();
    }
}
