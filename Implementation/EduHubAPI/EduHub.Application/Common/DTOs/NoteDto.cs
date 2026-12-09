namespace EduHub.Application.Common.DTOs
{
    /// <summary>Transfers lesson-note information between application layers.</summary>
    public class NoteDto
    {
        /// <summary>Gets or sets the note identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the lesson identifier.</summary>
        public int LessonId { get; set; }
        /// <summary>Gets or sets the note content.</summary>
        public string Content { get; set; } = string.Empty;
        /// <summary>Gets or sets when the note was created.</summary>
        public DateTime CreatedAt { get; set; }
        /// <summary>Gets or sets when the note was last updated.</summary>
        public DateTime? UpdatedAt { get; set; }
    }
}
