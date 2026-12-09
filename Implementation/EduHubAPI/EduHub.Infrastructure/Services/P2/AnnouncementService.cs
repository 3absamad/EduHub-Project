using EduHub.Application.Abstractions;
using EduHub.Application.Common;
using EduHub.Application.Dtos.P2Dtos;
using EduHub.Application.Persistence;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using EduHub.Domain.Entities.UserManagment;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services.P2;

/// <summary>
/// Publishes course announcements and notifies eligible enrolled students.
/// </summary>
public sealed class AnnouncementService(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IEnrollmentAccess enrollmentAccess)
    : EduHub.Application.Services.IAnnouncementService
{
    /// <summary>
    /// Publishes an announcement for a course owned by the instructor or accessible to an administrator.
    /// </summary>
    public async Task<Result<AnnouncementResponse>> CreateAsync(int courseId, AnnouncementRequest request, CancellationToken ct = default)
    {
        if (currentUser.UserId is not int userId) return Result<AnnouncementResponse>.Fail(Errors.Unauthorized);
        if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Length > 200 || string.IsNullOrWhiteSpace(request.Message) || request.Message.Length > 4000)
            return Result<AnnouncementResponse>.Fail(ErrorType.Validation, "Title and message are required; maximum lengths are 200 and 4000.");
        var course = await unitOfWork.Repository<Course>().Query().FirstOrDefaultAsync(c=>c.Id==courseId,ct);
        if (course is null) return Result<AnnouncementResponse>.Fail(ErrorType.NotFound,"Course not found.");
        if (!currentUser.IsAdmin && course.InstructorId != userId) return Result<AnnouncementResponse>.Fail(Errors.Forbidden);
        var announcement = new Announcement { CourseId=courseId, Title=request.Title.Trim(), Message=request.Message.Trim(), CreatedAt=DateTime.UtcNow };
        await unitOfWork.Repository<Announcement>().AddAsync(announcement,ct);
        var studentIds = await unitOfWork.Repository<Enrollment>().Query()
            .Where(e=>e.CourseId==courseId && (e.Status==EnrollmentStatuses.Active || e.Status==EnrollmentStatuses.Completed))
            .Select(e=>e.StudentId).Distinct().ToListAsync(ct);
        foreach (var studentId in studentIds)
            await unitOfWork.Repository<Notification>().AddAsync(new Notification { UserId=studentId, Title=announcement.Title, Message=announcement.Message, Link=$"/Courses/Details/{courseId}", Type="Announcement", CreatedAt=DateTime.UtcNow },ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Result<AnnouncementResponse>.Success(new(announcement.Id,courseId,announcement.Title,announcement.Message,announcement.CreatedAt));
    }

    /// <summary>
    /// Gets announcements when the current user has access to the course content.
    /// </summary>
    public async Task<Result<IReadOnlyList<AnnouncementResponse>>> GetByCourseAsync(int courseId, CancellationToken ct = default)
    {
        var courseExists=await unitOfWork.Repository<Course>().Query().AnyAsync(c=>c.Id==courseId,ct);
        if (!courseExists) return Result<IReadOnlyList<AnnouncementResponse>>.Fail(ErrorType.NotFound,"Course not found.");
        if (!await enrollmentAccess.HasContentAccessAsync(courseId,ct)) return Result<IReadOnlyList<AnnouncementResponse>>.Fail(Errors.Forbidden);
        var items=await unitOfWork.Repository<Announcement>().Query().Where(a=>a.CourseId==courseId).OrderByDescending(a=>a.CreatedAt)
            .Select(a=>new AnnouncementResponse(a.Id,a.CourseId,a.Title,a.Message,a.CreatedAt)).ToListAsync(ct);
        return Result<IReadOnlyList<AnnouncementResponse>>.Success(items);
    }
}
