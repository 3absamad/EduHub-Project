
using EduHub.Application.Abstractions;
using EduHub.Application.Persistence;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services
{
    /// <summary>Tracks lesson completion and course progress for students.</summary>
    public class ProgressService : IProgressService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        /// <summary>Initializes the progress service.</summary>
        /// <param name="unitOfWork">The unit-of-work instance.</param>
        /// <param name="currentUserService">The current-user service.</param>
        public ProgressService(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        /// <inheritdoc />
        public async Task<decimal> GetCourseProgressAsync(
            int courseId,
            CancellationToken ct = default)
        {
            int studentId = GetStudentId();

            bool isEnrolled = await IsEnrolledAsync(studentId, courseId, ct);

            if (!isEnrolled)
            {
                throw new InvalidOperationException(
                    "Student is not enrolled in this course.");
            }

            int totalLessons = await _unitOfWork.Repository<Lesson>()
                .Query()
                .CountAsync(
                    lesson => lesson.Module.CourseId == courseId,
                    ct);

            if (totalLessons == 0)
            {
                return 0;
            }

            int completedLessons = await _unitOfWork
                .Repository<LessonProgress>()
                .Query()
                .CountAsync(
                    progress =>
                        progress.StudentId == studentId &&
                        progress.Lesson.Module.CourseId == courseId,
                    ct);

            return Math.Round(
                (decimal)completedLessons / totalLessons * 100,
                2);
        }

        /// <inheritdoc />
        public async Task MarkCompleteAsync(
            int lessonId,
            CancellationToken ct = default)
        {
            int studentId = GetStudentId();

            var lesson = await _unitOfWork.Repository<Lesson>()
                .Query()
                .FirstOrDefaultAsync(
                    lesson => lesson.Id == lessonId,
                    ct);

            if (lesson == null)
            {
                throw new KeyNotFoundException("Lesson not found.");
            }

            bool isEnrolled = await IsEnrolledAsync(
                studentId,
                lesson.Module.CourseId,
                ct);

            if (!isEnrolled)
            {
                throw new InvalidOperationException(
                    "Student is not enrolled in this course.");
            }

            bool alreadyCompleted = await _unitOfWork
                .Repository<LessonProgress>()
                .Query()
                .AnyAsync(
                    progress =>
                        progress.StudentId == studentId &&
                        progress.LessonId == lessonId,
                    ct);

            if (alreadyCompleted)
            {
                return;
            }

            var progress = new LessonProgress
            {
                StudentId = studentId,
                LessonId = lessonId,
                CompletedAt = DateTime.UtcNow
            };

            await _unitOfWork.Repository<LessonProgress>()
                .AddAsync(progress, ct);

            await _unitOfWork.SaveChangesAsync(ct);
        }

        private async Task<bool> IsEnrolledAsync(
            int studentId,
            int courseId,
            CancellationToken ct)
        {
            return await _unitOfWork.Repository<Enrollment>()
                .Query()
                .AnyAsync(
                    enrollment =>
                        enrollment.StudentId == studentId &&
                        enrollment.CourseId == courseId,
                    ct);
        }

        private int GetStudentId()
        {
            return _currentUserService.UserId
                ?? throw new UnauthorizedAccessException(
                    "User is not authenticated.");
        }
    }
}
