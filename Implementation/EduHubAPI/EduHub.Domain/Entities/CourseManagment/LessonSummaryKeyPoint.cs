using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.CourseManagment
{
    public class LessonSummaryKeyPoint
    {
        public int Id { get; set; }
        public int LessonSummaryId { get; set; }
        public string Text { get; set; } = string.Empty;
        public int OrderIndex { get; set; }

        public LessonSummary LessonSummary { get; set; } = null!;
    }
}
