using EduHub.Application.Common;
using EduHub.Application.Dtos.LearningDtos;

namespace EduHub.Application.Services;

public interface ILearningService
{
    Task<Result<CourseProgressResponse>> GetCourseProgressAsync(int courseId, CancellationToken ct = default);
    Task<Result> MarkCompleteAsync(int lessonId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<NoteResponse>>> GetNotesAsync(int lessonId, CancellationToken ct = default);
    Task<Result<NoteResponse>> AddNoteAsync(NoteRequest request, CancellationToken ct = default);
    Task<Result<NoteResponse>> UpdateNoteAsync(int id, NoteRequest request, CancellationToken ct = default);
    Task<Result> DeleteNoteAsync(int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<BookmarkResponse>>> GetBookmarksAsync(CancellationToken ct = default);
    Task<Result<BookmarkResponse>> AddBookmarkAsync(int lessonId, CancellationToken ct = default);
    Task<Result> DeleteBookmarkAsync(int id, CancellationToken ct = default);
}
