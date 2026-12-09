namespace EduHub.Application.Dtos.LearningDtos;

/// <summary>Contains data for creating or updating a lesson note.</summary>
/// <param name="LessonId">The lesson identifier.</param><param name="Content">The note content.</param>
public record NoteRequest(int LessonId, string Content);
/// <summary>Represents a lesson note returned to a client.</summary>
/// <param name="Id">The note identifier.</param><param name="LessonId">The lesson identifier.</param><param name="Content">The note content.</param><param name="CreatedAt">When the note was created.</param><param name="UpdatedAt">When the note was last updated.</param>
public record NoteResponse(int Id, int LessonId, string Content, DateTime CreatedAt, DateTime? UpdatedAt);
/// <summary>Represents a bookmarked lesson.</summary>
/// <param name="Id">The bookmark identifier.</param><param name="LessonId">The lesson identifier.</param><param name="CreatedAt">When the bookmark was created.</param>
public record BookmarkResponse(int Id, int LessonId, DateTime CreatedAt);
/// <summary>Represents a completed lesson.</summary>
/// <param name="LessonId">The lesson identifier.</param><param name="LessonTitle">The lesson title.</param><param name="CompletedAt">When the lesson was completed.</param>
public record LessonProgressResponse(int LessonId, string LessonTitle, DateTime CompletedAt);
/// <summary>Represents course progress and completed lessons.</summary>
/// <param name="CourseId">The course identifier.</param><param name="TotalLessons">The total lesson count.</param><param name="CompletedLessons">The completed lesson count.</param><param name="ProgressPercentage">The completion percentage.</param><param name="Completed">The completed lesson details.</param>
public record CourseProgressResponse(int CourseId, int TotalLessons, int CompletedLessons, decimal ProgressPercentage, IReadOnlyList<LessonProgressResponse> Completed);
