
using EduHub.Application.Abstractions;
using EduHub.Application.Common.DTOs;
using EduHub.Application.Persistence;
using EduHub.Domain.Entities.CourseManagment;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services
{
    public class BookmarkService : IBookmarkService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public BookmarkService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<IEnumerable<BookmarkDto>> GetMyBookmarksAsync(
            CancellationToken ct = default)
        {
            int studentId = GetStudentId();

            return await _unitOfWork.Repository<Bookmark>()
                .Query()
                .Where(bookmark => bookmark.StudentId == studentId)
                .Select(bookmark => new BookmarkDto
                {
                    Id = bookmark.Id,
                    LessonId = bookmark.LessonId,
                    CreatedAt = bookmark.CreatedAt
                })
                .ToListAsync(ct);
        }

        public async Task AddBookmarkAsync(
            int lessonId,
            CancellationToken ct = default)
        {
            int studentId = GetStudentId();

            bool lessonExists = await _unitOfWork.Repository<Lesson>()
                .Query()
                .AnyAsync(lesson => lesson.Id == lessonId, ct);

            if (!lessonExists)
            {
                throw new KeyNotFoundException("Lesson not found.");
            }

            bool alreadyExists = await _unitOfWork.Repository<Bookmark>()
                .Query()
                .AnyAsync(
                    bookmark =>
                        bookmark.StudentId == studentId &&
                        bookmark.LessonId == lessonId,
                    ct);

            if (alreadyExists)
            {
                return;
            }

            var bookmark = new Bookmark
            {
                StudentId = studentId,
                LessonId = lessonId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Bookmark>()
                .AddAsync(bookmark, ct);

            await _unitOfWork.SaveChangesAsync(ct);
        }

        public async Task RemoveBookmarkAsync(
            int lessonId,
            CancellationToken ct = default)
        {
            int studentId = GetStudentId();

            var bookmark = await _unitOfWork.Repository<Bookmark>()
                .Query()
                .FirstOrDefaultAsync(
                    bookmark =>
                        bookmark.StudentId == studentId &&
                        bookmark.LessonId == lessonId,
                    ct);

            if (bookmark == null)
            {
                throw new KeyNotFoundException("Bookmark not found.");
            }

            _unitOfWork.Repository<Bookmark>().Remove(bookmark);

            await _unitOfWork.SaveChangesAsync(ct);
        }

        private int GetStudentId()
        {
            return _currentUserService.UserId
                ?? throw new UnauthorizedAccessException(
                    "User is not authenticated.");
        }
    }
}
