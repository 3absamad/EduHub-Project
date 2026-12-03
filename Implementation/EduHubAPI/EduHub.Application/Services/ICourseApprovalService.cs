using EduHub.Application.Dtos.CourseDtos;

namespace EduHub.Application.Services;

/// <summary>Manages admin review and approval/rejection of submitted courses.</summary>
public interface ICourseApprovalService
{
    /// <summary>Retrieves a paginated list of courses awaiting admin approval.</summary>
    Task<Result<PagedList<GetCourseResponse>>> GetPendingAsync(int page = 1, int pageSize = 12, CancellationToken ct = default);

    /// <summary>Approves a pending course, publishes it, and notifies the instructor.</summary>
    Task<Result<GetCourseResponse>> ApproveAsync(int courseId, CancellationToken ct = default);

    /// <summary>Rejects a pending course with a mandatory reason and notifies the instructor.</summary>
    Task<Result<GetCourseResponse>> RejectAsync(int courseId, RejectCourseRequest request, CancellationToken ct = default);
}
