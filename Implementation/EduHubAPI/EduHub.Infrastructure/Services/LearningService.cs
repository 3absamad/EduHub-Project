using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.LearningDtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

public sealed class LearningService(IUnitOfWork unitOfWork, ICurrentUserService currentUser, INotificationService notifications) : ILearningService
{
    private int? StudentId => currentUser.UserId;

    private async Task<bool> IsEnrolledAsync(int courseId, CancellationToken ct) =>
        StudentId.HasValue && await unitOfWork.Repository<Enrollment>().Query()
            .AnyAsync(e => e.StudentId == StudentId.Value && e.CourseId == courseId, ct);

    public async Task<Result<CourseProgressResponse>> GetCourseProgressAsync(int courseId, CancellationToken ct = default)
    {
        if (!StudentId.HasValue) return Result<CourseProgressResponse>.Fail(ErrorType.Unauthorized, "Authentication is required.");
        if (!await IsEnrolledAsync(courseId, ct)) return Result<CourseProgressResponse>.Fail(ErrorType.Forbidden, "You must be enrolled in this course.");
        var lessonIds = await unitOfWork.Repository<Lesson>().Query().Where(l => l.Module.CourseId == courseId).Select(l => l.Id).ToListAsync(ct);
        var completed = await unitOfWork.Repository<LessonProgress>().Query().Where(p => p.StudentId == StudentId && lessonIds.Contains(p.LessonId))
            .Select(p => new LessonProgressResponse(p.LessonId, p.Lesson.Title, p.CompletedAt)).ToListAsync(ct);
        var percentage = lessonIds.Count == 0 ? 0 : Math.Round((decimal)completed.Count / lessonIds.Count * 100, 2);
        var enrollment = await unitOfWork.Repository<Enrollment>().Query().FirstOrDefaultAsync(e => e.StudentId == StudentId && e.CourseId == courseId, ct);
        if (enrollment is not null) { enrollment.ProgressPercentage = percentage; unitOfWork.Repository<Enrollment>().Update(enrollment); await unitOfWork.SaveChangesAsync(ct); }
        return Result<CourseProgressResponse>.Success(new(courseId, lessonIds.Count, completed.Count, percentage, completed));
    }

    public async Task<Result> MarkCompleteAsync(int lessonId, CancellationToken ct = default)
    {
        if (!StudentId.HasValue) return Result.Fail(ErrorType.Unauthorized, "Authentication is required.");
        var lesson = await unitOfWork.Repository<Lesson>().Query().Where(l => l.Id == lessonId).Select(l => new { l.Id, CourseId = l.Module.CourseId }).FirstOrDefaultAsync(ct);
        if (lesson is null) return Result.Fail(ErrorType.NotFound, "Lesson not found.");
        if (!await IsEnrolledAsync(lesson.CourseId, ct)) return Result.Fail(ErrorType.Forbidden, "You must be enrolled in this course.");
        var exists = await unitOfWork.Repository<LessonProgress>().Query().AnyAsync(p => p.StudentId == StudentId && p.LessonId == lessonId, ct);
        if (!exists)
        {
            await unitOfWork.Repository<LessonProgress>().AddAsync(new LessonProgress { StudentId = StudentId.Value, LessonId = lessonId, CompletedAt = DateTime.UtcNow }, ct);
            await unitOfWork.SaveChangesAsync(ct);
            await NotifyProgressMilestonesAsync(lesson.CourseId, ct);
        }
        return Result.Success();
    }

    /// <summary>
    /// Recomputes the student's progress for the course and sends a one-time notification
    /// the first time progress reaches 50%, and again the first time it reaches 100%.
    /// </summary>
    private async Task NotifyProgressMilestonesAsync(int courseId, CancellationToken ct)
    {
        var enrollment = await unitOfWork.Repository<Enrollment>().Query()
            .FirstOrDefaultAsync(e => e.StudentId == StudentId && e.CourseId == courseId, ct);
        if (enrollment is null) return;

        var lessonIds = await unitOfWork.Repository<Lesson>().Query()
            .Where(l => l.Module.CourseId == courseId).Select(l => l.Id).ToListAsync(ct);
        if (lessonIds.Count == 0) return;

        var completedCount = await unitOfWork.Repository<LessonProgress>().Query()
            .CountAsync(p => p.StudentId == StudentId && lessonIds.Contains(p.LessonId), ct);

        var oldPercentage = enrollment.ProgressPercentage;
        var newPercentage = Math.Round((decimal)completedCount / lessonIds.Count * 100, 2);

        enrollment.ProgressPercentage = newPercentage;
        unitOfWork.Repository<Enrollment>().Update(enrollment);
        await unitOfWork.SaveChangesAsync(ct);

        if (oldPercentage < 50 && newPercentage >= 50)
        {
            await notifications.NotifyAsync(StudentId!.Value, "Halfway there!",
                "You've completed 50% of this course.", $"/courses/{courseId}", ct);
        }

        if (oldPercentage < 100 && newPercentage >= 100)
        {
            await notifications.NotifyAsync(StudentId!.Value, "Course completed!",
                "You've completed 100% of this course. Great job!", $"/courses/{courseId}", ct);
        }
    }

    public async Task<Result<IReadOnlyList<NoteResponse>>> GetNotesAsync(int lessonId, CancellationToken ct = default)
    {
        if (!StudentId.HasValue) return Result<IReadOnlyList<NoteResponse>>.Fail(ErrorType.Unauthorized, "Authentication is required.");
        var lesson = await unitOfWork.Repository<Lesson>().Query().Where(l => l.Id == lessonId).Select(l => new { l.Id, CourseId = l.Module.CourseId }).FirstOrDefaultAsync(ct);
        if (lesson is null) return Result<IReadOnlyList<NoteResponse>>.Fail(ErrorType.NotFound, "Lesson not found.");
        if (!await IsEnrolledAsync(lesson.CourseId, ct)) return Result<IReadOnlyList<NoteResponse>>.Fail(ErrorType.Forbidden, "You must be enrolled in this course.");
        var notes = await unitOfWork.Repository<Note>().Query().Where(n => n.StudentId == StudentId && n.LessonId == lessonId)
            .OrderByDescending(n => n.CreatedAt).Select(n => new NoteResponse(n.Id, n.LessonId, n.Content, n.CreatedAt, n.UpdatedAt)).ToListAsync(ct);
        return Result<IReadOnlyList<NoteResponse>>.Success(notes);
    }

    public async Task<Result<NoteResponse>> AddNoteAsync(NoteRequest request, CancellationToken ct = default)
    {
        if (!StudentId.HasValue) return Result<NoteResponse>.Fail(ErrorType.Unauthorized, "Authentication is required.");
        if (string.IsNullOrWhiteSpace(request.Content)) return Result<NoteResponse>.Fail(ErrorType.Validation, "Note content is required.");
        var lesson = await unitOfWork.Repository<Lesson>().Query().Where(l => l.Id == request.LessonId).Select(l => new { l.Id, CourseId = l.Module.CourseId }).FirstOrDefaultAsync(ct);
        if (lesson is null) return Result<NoteResponse>.Fail(ErrorType.NotFound, "Lesson not found.");
        if (!await IsEnrolledAsync(lesson.CourseId, ct)) return Result<NoteResponse>.Fail(ErrorType.Forbidden, "You must be enrolled in this course.");
        var note = new Note { StudentId = StudentId.Value, LessonId = request.LessonId, Content = request.Content.Trim(), CreatedAt = DateTime.UtcNow };
        await unitOfWork.Repository<Note>().AddAsync(note, ct); await unitOfWork.SaveChangesAsync(ct);
        return Result<NoteResponse>.Success(new(note.Id, note.LessonId, note.Content, note.CreatedAt, note.UpdatedAt));
    }

    public async Task<Result<NoteResponse>> UpdateNoteAsync(int id, NoteRequest request, CancellationToken ct = default)
    {
        if (!StudentId.HasValue) return Result<NoteResponse>.Fail(ErrorType.Unauthorized, "Authentication is required.");
        if (string.IsNullOrWhiteSpace(request.Content)) return Result<NoteResponse>.Fail(ErrorType.Validation, "Note content is required.");
        var note = await unitOfWork.Repository<Note>().Query().FirstOrDefaultAsync(n => n.Id == id && n.StudentId == StudentId, ct);
        if (note is null) return Result<NoteResponse>.Fail(ErrorType.NotFound, "Note not found.");
        note.Content = request.Content.Trim(); note.UpdatedAt = DateTime.UtcNow;
        unitOfWork.Repository<Note>().Update(note); await unitOfWork.SaveChangesAsync(ct);
        return Result<NoteResponse>.Success(new(note.Id, note.LessonId, note.Content, note.CreatedAt, note.UpdatedAt));
    }

    public async Task<Result> DeleteNoteAsync(int id, CancellationToken ct = default)
    {
        if (!StudentId.HasValue) return Result.Fail(ErrorType.Unauthorized, "Authentication is required.");
        var note = await unitOfWork.Repository<Note>().Query().FirstOrDefaultAsync(n => n.Id == id && n.StudentId == StudentId, ct);
        if (note is null) return Result.Fail(ErrorType.NotFound, "Note not found.");
        unitOfWork.Repository<Note>().Remove(note); await unitOfWork.SaveChangesAsync(ct); return Result.Success();
    }

    public async Task<Result<IReadOnlyList<BookmarkResponse>>> GetBookmarksAsync(CancellationToken ct = default)
    {
        if (!StudentId.HasValue) return Result<IReadOnlyList<BookmarkResponse>>.Fail(ErrorType.Unauthorized, "Authentication is required.");
        var items = await unitOfWork.Repository<Bookmark>().Query().Where(b => b.StudentId == StudentId)
            .OrderByDescending(b => b.CreatedAt).Select(b => new BookmarkResponse(b.Id, b.LessonId, b.CreatedAt)).ToListAsync(ct);
        return Result<IReadOnlyList<BookmarkResponse>>.Success(items);
    }

    public async Task<Result<BookmarkResponse>> AddBookmarkAsync(int lessonId, CancellationToken ct = default)
    {
        if (!StudentId.HasValue) return Result<BookmarkResponse>.Fail(ErrorType.Unauthorized, "Authentication is required.");
        var lesson = await unitOfWork.Repository<Lesson>().Query().Where(l => l.Id == lessonId).Select(l => new { l.Id, CourseId = l.Module.CourseId }).FirstOrDefaultAsync(ct);
        if (lesson is null) return Result<BookmarkResponse>.Fail(ErrorType.NotFound, "Lesson not found.");
        if (!await IsEnrolledAsync(lesson.CourseId, ct)) return Result<BookmarkResponse>.Fail(ErrorType.Forbidden, "You must be enrolled in this course.");
        var existing = await unitOfWork.Repository<Bookmark>().Query().FirstOrDefaultAsync(b => b.StudentId == StudentId && b.LessonId == lessonId, ct);
        if (existing is not null) return Result<BookmarkResponse>.Fail(ErrorType.Conflict, "Lesson is already bookmarked.");
        var bookmark = new Bookmark { StudentId = StudentId.Value, LessonId = lessonId, CreatedAt = DateTime.UtcNow };
        await unitOfWork.Repository<Bookmark>().AddAsync(bookmark, ct); await unitOfWork.SaveChangesAsync(ct);
        return Result<BookmarkResponse>.Success(new(bookmark.Id, bookmark.LessonId, bookmark.CreatedAt));
    }

    public async Task<Result> DeleteBookmarkAsync(int id, CancellationToken ct = default)
    {
        if (!StudentId.HasValue) return Result.Fail(ErrorType.Unauthorized, "Authentication is required.");
        var bookmark = await unitOfWork.Repository<Bookmark>().Query().FirstOrDefaultAsync(b => b.Id == id && b.StudentId == StudentId, ct);
        if (bookmark is null) return Result.Fail(ErrorType.NotFound, "Bookmark not found.");
        unitOfWork.Repository<Bookmark>().Remove(bookmark); await unitOfWork.SaveChangesAsync(ct); return Result.Success();
    }
}