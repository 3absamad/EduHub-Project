namespace EduHub.Application.Common.DTOs
{
    /// <summary>Transfers course-progress information.</summary>
    public class ProgressDto
    {
        /// <summary>Gets or sets the course identifier.</summary>
        public int CourseId { get; set; }
        /// <summary>Gets or sets the completion percentage.</summary>
        public decimal ProgressPercentage { get; set; }
        /// <summary>Gets or sets the number of completed lessons.</summary>
        public int CompletedLessons { get; set; }
        /// <summary>Gets or sets the total number of lessons.</summary>
        public int TotalLessons { get; set; }
    }
}
