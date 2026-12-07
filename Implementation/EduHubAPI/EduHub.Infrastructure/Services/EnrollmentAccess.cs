using EduHub.Application.Abstractions;
using EduHub.Application.Persistence;
using EduHub.Domain.Constants;
using EduHub.Domain.Entities.CourseManagment;
using EduHub.Domain.Entities.Transactions;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Services;

/// <summary>Implements enrollment and content access checks (never granting access for PendingPayment).</summary>
public sealed class EnrollmentAccess(IUnitOfWork unitOfWork, ICurrentUserService currentUser) : IEnrollmentAccess
{
    /// <inheritdoc />
    public async Task<bool> HasContentAccessAsync(int courseId, CancellationToken ct = default)
    {
        if (currentUser.IsAdmin)
            return true;

        if (!currentUser.UserId.HasValue)
            return false;

        var userId = currentUser.UserId.Value;

        var isOwner = await unitOfWork.Repository<Course>()
            .Query()
            .AnyAsync(c => c.Id == courseId && c.InstructorId == userId, ct);

        if (isOwner)
            return true;

        return await IsEnrolledStudentAsync(userId, courseId, ct);
    }

    /// <inheritdoc />
    public async Task<bool> IsEnrolledStudentAsync(int studentId, int courseId, CancellationToken ct = default) =>
        await unitOfWork.Repository<Enrollment>()
            .Query()
            .AnyAsync(e => e.StudentId == studentId
                && e.CourseId == courseId
                && (e.Status == EnrollmentStatuses.Active || e.Status == EnrollmentStatuses.Completed), ct);
}
