using EduHub.Application.Common.Result;
using EduHub.Application.Dtos.CourseDtos;

namespace EduHub.Application.Services;

/// <summary>Manages course creation, retrieval, updates, and deletion.</summary>
public interface ICourseService
{
    /// <summary>Retrieves all published courses ordered by newest first.</summary>
    Task<Result<IReadOnlyList<GetCourseResponse>>> GetAllAsync(CancellationToken ct = default);

    /// <summary>Retrieves course details including ordered sections and lessons.</summary>
    Task<Result<GetCourseDetailsResponse>> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>Retrieves all courses owned by the current instructor across all statuses.</summary>
    Task<Result<IReadOnlyList<GetCourseResponse>>> GetMineAsync(CancellationToken ct = default);

    /// <summary>Creates a new course in <see cref="CourseStatus.Draft"/> status for the current instructor.</summary>
    Task<Result<GetCourseResponse>> CreateAsync(CreateCourseRequest request, CancellationToken ct = default);

    /// <summary>Updates an existing course after verifying ownership.</summary>
    Task<Result<GetCourseResponse>> UpdateAsync(int id, UpdateCourseRequest request, CancellationToken ct = default);

    /// <summary>Deletes a course without enrollments after verifying ownership.</summary>
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
