using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.EnrollmentDtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.UserManagment;
using EduHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>Unit-of-Work backed implementation of <see cref="IEnrollmentService"/>.</summary>
public sealed class EnrollmentService(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    INotificationService notifications) : IEnrollmentService
{
    /// <inheritdoc />
    public async Task<Result<EnrollmentResponse>> EnrollFreeAsync(int courseId, CancellationToken ct = default)
    {
        if (!currentUser.UserId.HasValue)
            return Result<EnrollmentResponse>.Fail(Errors.Unauthorized);

        var studentId = currentUser.UserId.Value;

        if (!await unitOfWork.Repository<Student>().Query().AnyAsync(s => s.StudentId == studentId, ct))
            return Result<EnrollmentResponse>.Fail(Errors.Enrollment.StudentProfileMissing);

        var course = await unitOfWork.Repository<Course>()
            .Query()
            .Where(c => c.Id == courseId)
            .Select(c => new
            {
                c.Id,
                c.Title,
                c.ThumbnailUrl,
                c.Price,
                c.Status,
                c.InstructorId,
                InstructorName = (c.Instructor.User.FirstName + " " + c.Instructor.User.LastName).Trim()
            })
            .FirstOrDefaultAsync(ct);

        if (course is null)
            return Result<EnrollmentResponse>.Fail(Errors.Enrollment.CourseNotFound);

        if (course.Status != CourseStatus.Published)
            return Result<EnrollmentResponse>.Fail(Errors.Enrollment.CourseNotPublished);

        if (course.Price > 0)
            return Result<EnrollmentResponse>.Fail(Errors.Enrollment.PaidCourseRequiresCheckout);

        if (await unitOfWork.Repository<Enrollment>().Query().AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId, ct))
            return Result<EnrollmentResponse>.Fail(Errors.Enrollment.AlreadyEnrolled);

        var enrollment = new Enrollment
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrollmentDate = DateTime.UtcNow,
            ProgressPercentage = 0,
            Status = EnrollmentStatuses.Active
        };

        await unitOfWork.Repository<Enrollment>().AddAsync(enrollment, ct);
        await unitOfWork.SaveChangesAsync(ct);

        await notifications.NotifyAsync(
            studentId,
            "Enrolled in course",
            $"You are now enrolled in \"{course.Title}\".",
            $"/courses/{course.Id}",
            ct);

        await notifications.NotifyAsync(
            course.InstructorId,
            "New student enrolled",
            $"A student enrolled in your course \"{course.Title}\".",
            $"/courses/{course.Id}",
            ct);

        return Result<EnrollmentResponse>.Success(new EnrollmentResponse(
            enrollment.EnrollmentId,
            course.Id,
            course.Title,
            course.ThumbnailUrl,
            course.InstructorName,
            enrollment.ProgressPercentage,
            enrollment.Status,
            enrollment.EnrollmentDate));
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<EnrollmentResponse>>> GetMineAsync(CancellationToken ct = default)
    {
        if (!currentUser.UserId.HasValue)
            return Result<IReadOnlyList<EnrollmentResponse>>.Fail(Errors.Unauthorized);

        var studentId = currentUser.UserId.Value;

        var items = await unitOfWork.Repository<Enrollment>()
            .Query()
            .Where(e => e.StudentId == studentId)
            .OrderByDescending(e => e.EnrollmentDate)
            .Select(e => new EnrollmentResponse(
                e.EnrollmentId,
                e.CourseId,
                e.Course.Title,
                e.Course.ThumbnailUrl,
                (e.Course.Instructor.User.FirstName + " " + e.Course.Instructor.User.LastName).Trim(),
                e.ProgressPercentage,
                e.Status,
                e.EnrollmentDate))
            .ToListAsync(ct);

        return Result<IReadOnlyList<EnrollmentResponse>>.Success(items);
    }

    /// <inheritdoc />
    public async Task<Result<EnrollmentStatusResponse>> GetStatusAsync(int courseId, CancellationToken ct = default)
    {
        if (!currentUser.UserId.HasValue)
            return Result<EnrollmentStatusResponse>.Fail(Errors.Unauthorized);

        var studentId = currentUser.UserId.Value;

        var enrollment = await unitOfWork.Repository<Enrollment>()
            .Query()
            .Where(e => e.StudentId == studentId && e.CourseId == courseId)
            .Select(e => new { e.Status, e.ProgressPercentage })
            .FirstOrDefaultAsync(ct);

        if (enrollment is null)
            return Result<EnrollmentStatusResponse>.Success(new EnrollmentStatusResponse(courseId, false, null, 0));

        var isEnrolled = enrollment.Status == EnrollmentStatuses.Active || enrollment.Status == EnrollmentStatuses.Completed;
        return Result<EnrollmentStatusResponse>.Success(
            new EnrollmentStatusResponse(courseId, isEnrolled, enrollment.Status, enrollment.ProgressPercentage));
    }
}
