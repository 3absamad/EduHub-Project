using EduHub.Application.Dtos.EnrollmentDtos;

namespace EduHub.Application.Services;

/// <summary>Manages student course enrollments.</summary>
public interface IEnrollmentService
{
    /// <summary>Enrolls the current student in a published free course.</summary>
    Task<Result<EnrollmentResponse>> EnrollFreeAsync(int courseId, CancellationToken ct = default);

    /// <summary>Retrieves all enrollments for the current student.</summary>
    Task<Result<IReadOnlyList<EnrollmentResponse>>> GetMineAsync(CancellationToken ct = default);

    /// <summary>Checks the current student's enrollment status for a course.</summary>
    Task<Result<EnrollmentStatusResponse>> GetStatusAsync(int courseId, CancellationToken ct = default);
}
