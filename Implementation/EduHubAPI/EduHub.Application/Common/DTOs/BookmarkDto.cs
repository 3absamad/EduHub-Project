namespace EduHub.Application.Common.DTOs
{
    /// <summary>Transfers bookmark information between application layers.</summary>
    public class BookmarkDto
    {
        /// <summary>Gets or sets the bookmark identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the bookmarked lesson identifier.</summary>
        public int LessonId { get; set; }
        /// <summary>Gets or sets when the bookmark was created.</summary>
        public DateTime CreatedAt { get; set; }
    }
}
