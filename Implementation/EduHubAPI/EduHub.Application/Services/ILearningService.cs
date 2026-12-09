using EduHub.Application.Common;
using EduHub.Application.Dtos.LearningDtos;

namespace EduHub.Application.Services;

/// <summary>Provides course learning progress, notes, and bookmark operations.</summary>
public interface ILearningService
{
    /// <summary>Gets progress for a course.</summary>
    Task<Result<CourseProgressResponse>> GetCourseProgressAsync(int courseId, CancellationToken ct = default);
    /// <summary>Marks a lesson as complete.</summary>
    Task<Result> MarkCompleteAsync(int lessonId, CancellationToken ct = default);
    /// <summary>Gets notes for a lesson.</summary>
    Task<Result<IReadOnlyList<NoteResponse>>> GetNotesAsync(int lessonId, CancellationToken ct = default);
    /// <summary>Adds a lesson note.</summary>
    Task<Result<NoteResponse>> AddNoteAsync(NoteRequest request, CancellationToken ct = default);
    /// <summary>Updates a lesson note.</summary>
    Task<Result<NoteResponse>> UpdateNoteAsync(int id, NoteRequest request, CancellationToken ct = default);
    /// <summary>Deletes a lesson note.</summary>
    Task<Result> DeleteNoteAsync(int id, CancellationToken ct = default);
    /// <summary>Gets the current user's bookmarks.</summary>
    Task<Result<IReadOnlyList<BookmarkResponse>>> GetBookmarksAsync(CancellationToken ct = default);
    /// <summary>Adds a lesson bookmark.</summary>
    Task<Result<BookmarkResponse>> AddBookmarkAsync(int lessonId, CancellationToken ct = default);
    /// <summary>Deletes a bookmark.</summary>
    Task<Result> DeleteBookmarkAsync(int id, CancellationToken ct = default);
}
