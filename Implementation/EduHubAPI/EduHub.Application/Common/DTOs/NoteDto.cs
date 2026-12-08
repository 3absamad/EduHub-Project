namespace EduHub.Application.Common.DTOs
{
    public class NoteDto
    {
        public int Id { get; set; }
        public int LessonId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
