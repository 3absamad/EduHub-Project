using EduHub.Application.Dtos.CourseDtos;

namespace EduHub.Application.Services;

/// <summary>Manages course creation, search, retrieval, updates, submission, and deletion.</summary>
public interface ICourseService
{
    /// <summary>Searches, filters, sorts, and paginates published courses.</summary>
    Task<Result<PagedList<GetCourseResponse>>> SearchAsync(CourseFilterRequest filter, CancellationToken ct = default);

    /// <summary>Retrieves course details including ordered sections and lessons.</summary>
    Task<Result<GetCourseDetailsResponse>> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>Retrieves all courses owned by the current instructor across all statuses.</summary>
    Task<Result<IReadOnlyList<GetCourseResponse>>> GetMineAsync(CancellationToken ct = default);

    /// <summary>Creates a new course in <see cref="CourseStatus.Draft"/> status for the current instructor.</summary>
    Task<Result<GetCourseResponse>> CreateAsync(CreateCourseRequest request, CancellationToken ct = default);

    /// <summary>Updates an existing course after verifying ownership.</summary>
    Task<Result<GetCourseResponse>> UpdateAsync(int id, UpdateCourseRequest request, CancellationToken ct = default);

    /// <summary>Validates course completeness and submits it for admin approval.</summary>
    Task<Result<GetCourseResponse>> SubmitForApprovalAsync(int id, CancellationToken ct = default);

    /// <summary>Deletes a course without enrollments after verifying ownership.</summary>
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
