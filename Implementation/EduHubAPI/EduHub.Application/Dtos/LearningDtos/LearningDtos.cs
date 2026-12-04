namespace EduHub.Application.Dtos.LearningDtos;

public record NoteRequest(int LessonId, string Content);
public record NoteResponse(int Id, int LessonId, string Content, DateTime CreatedAt, DateTime? UpdatedAt);
public record BookmarkResponse(int Id, int LessonId, DateTime CreatedAt);
public record LessonProgressResponse(int LessonId, string LessonTitle, DateTime CompletedAt);
public record CourseProgressResponse(int CourseId, int TotalLessons, int CompletedLessons, decimal ProgressPercentage, IReadOnlyList<LessonProgressResponse> Completed);
