namespace EduHub.Application.Common.DTOs
{
    public class ProgressDto
    {
        public int CourseId { get; set; }
        public decimal ProgressPercentage { get; set; }
        public int CompletedLessons { get; set; }
        public int TotalLessons { get; set; }
    }
}
