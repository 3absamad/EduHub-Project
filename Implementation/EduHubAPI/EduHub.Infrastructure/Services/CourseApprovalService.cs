using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.CourseDtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>Unit-of-Work backed implementation of <see cref="ICourseApprovalService"/>.</summary>
public sealed class CourseApprovalService(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    INotificationService notifications) : ICourseApprovalService
{
    /// <inheritdoc />
    public async Task<Result<PagedList<GetCourseResponse>>> GetPendingAsync(int page = 1, int pageSize = 12, CancellationToken ct = default)
    {
        var normalizedPage = Math.Max(1, page);
        var normalizedPageSize = Math.Clamp(pageSize, 1, 50);

        var query = unitOfWork.Repository<Course>()
            .Query()
            .Where(c => c.Status == CourseStatus.PendingApproval)
            .OrderBy(c => c.CreatedAt);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(CourseMappings.ToCourseResponse)
            .ToListAsync(ct);

        return Result<PagedList<GetCourseResponse>>.Success(
            new PagedList<GetCourseResponse>(items, normalizedPage, normalizedPageSize, totalCount));
    }

    /// <inheritdoc />
    public async Task<Result<GetCourseResponse>> ApproveAsync(int courseId, CancellationToken ct = default)
    {
        if (currentUser.UserId is null)
            return Result<GetCourseResponse>.Fail(Errors.Unauthorized);

        if (!currentUser.IsAdmin)
            return Result<GetCourseResponse>.Fail(Errors.Forbidden);

        var courseRepo = unitOfWork.Repository<Course>();
        var course = await courseRepo.GetByIdAsync(courseId, ct);
        if (course is null)
            return Result<GetCourseResponse>.Fail(Errors.Course.NotFound);

        if (course.Status != CourseStatus.PendingApproval)
            return Result<GetCourseResponse>.Fail(Errors.Course.InvalidStatusTransition);

        var now = DateTime.UtcNow;
        course.Status = CourseStatus.Published;
        course.PublishedAt = now;
        course.ReviewedByAdminId = currentUser.UserId.Value;
        course.ReviewedAt = now;
        course.RejectionReason = null;

        courseRepo.Update(course);
        await unitOfWork.SaveChangesAsync(ct);

        await notifications.NotifyAsync(
            course.InstructorId,
            "Course approved",
            $"Your course \"{course.Title}\" has been approved and published.",
            $"/courses/{course.Id}",
            ct);

        var approved = await courseRepo
            .Query()
            .Where(c => c.Id == courseId)
            .Select(CourseMappings.ToCourseResponse)
            .FirstAsync(ct);

        return Result<GetCourseResponse>.Success(approved);
    }

    /// <inheritdoc />
    public async Task<Result<GetCourseResponse>> RejectAsync(int courseId, RejectCourseRequest request, CancellationToken ct = default)
    {
        if (currentUser.UserId is null)
            return Result<GetCourseResponse>.Fail(Errors.Unauthorized);

        if (!currentUser.IsAdmin)
            return Result<GetCourseResponse>.Fail(Errors.Forbidden);

        var courseRepo = unitOfWork.Repository<Course>();
        var course = await courseRepo.GetByIdAsync(courseId, ct);
        if (course is null)
            return Result<GetCourseResponse>.Fail(Errors.Course.NotFound);

        if (course.Status != CourseStatus.PendingApproval)
            return Result<GetCourseResponse>.Fail(Errors.Course.InvalidStatusTransition);

        var now = DateTime.UtcNow;
        course.Status = CourseStatus.Rejected;
        course.RejectionReason = request.Reason.Trim();
        course.ReviewedByAdminId = currentUser.UserId.Value;
        course.ReviewedAt = now;

        courseRepo.Update(course);
        await unitOfWork.SaveChangesAsync(ct);

        await notifications.NotifyAsync(
            course.InstructorId,
            "Course rejected",
            $"Your course \"{course.Title}\" was rejected: {course.RejectionReason}",
            $"/instructor/courses/{course.Id}",
            ct);

        var rejected = await courseRepo
            .Query()
            .Where(c => c.Id == courseId)
            .Select(CourseMappings.ToCourseResponse)
            .FirstAsync(ct);

        return Result<GetCourseResponse>.Success(rejected);
    }
}
