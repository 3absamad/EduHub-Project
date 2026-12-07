using EduHub.Application.Dtos.P2Dtos;
namespace EduHub.Application.Services;

/// <summary>
/// Defines review creation, editing, deletion, and course review queries.
/// </summary>
public interface IReviewService
{
    Task<Result<ReviewResponse>> CreateAsync(int courseId, ReviewRequest request, CancellationToken ct = default);
    Task<Result<ReviewResponse>> UpdateAsync(int id, ReviewRequest request, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
    Task<Result<ReviewSummaryResponse>> GetByCourseAsync(int courseId, int page, int pageSize, CancellationToken ct = default);
    Task<Result<ReviewResponse>> GetMineAsync(int courseId, CancellationToken ct = default);
}
/// <summary>
/// Defines course announcement publishing and retrieval operations.
/// </summary>
public interface IAnnouncementService
{
    Task<Result<AnnouncementResponse>> CreateAsync(int courseId, AnnouncementRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AnnouncementResponse>>> GetByCourseAsync(int courseId, CancellationToken ct = default);
}
/// <summary>
/// Defines instructor and administrator analytics queries.
/// </summary>
public interface IAnalyticsService
{
    Task<Result<InstructorAnalyticsResponse>> GetInstructorAsync(int? courseId, DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<Result<AdminAnalyticsResponse>> GetAdminAsync(DateTime? from, DateTime? to, CancellationToken ct = default);
}
/// <summary>
/// Defines current-user profile and password management operations.
/// </summary>
public interface IProfileService
{
    Task<Result<ProfileResponse>> GetAsync(CancellationToken ct = default);
    Task<Result<ProfileResponse>> UpdateAsync(UpdateProfileRequest request, CancellationToken ct = default);
    Task<Result> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default);
}
/// <summary>
/// Defines lesson video upload, deletion, and playback URL operations.
/// </summary>
public interface IVideoService
{
    Task<Result<VideoResponse>> UploadAsync(int lessonId, Stream content, string fileName, string contentType, long size, CancellationToken ct = default);
    Task<Result> DeleteAsync(int lessonId, CancellationToken ct = default);
    Task<Result<VideoStreamResponse>> GetStreamAsync(int lessonId, CancellationToken ct = default);
}
