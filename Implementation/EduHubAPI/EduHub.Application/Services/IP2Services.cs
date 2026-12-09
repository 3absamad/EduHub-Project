using EduHub.Application.Dtos.P2Dtos;
namespace EduHub.Application.Services;

/// <summary>
/// Defines review creation, editing, deletion, and course review queries.
/// </summary>
public interface IReviewService
{
    /// <summary>Creates a review for a course.</summary>
    Task<Result<ReviewResponse>> CreateAsync(int courseId, ReviewRequest request, CancellationToken ct = default);
    /// <summary>Updates an existing review.</summary>
    Task<Result<ReviewResponse>> UpdateAsync(int id, ReviewRequest request, CancellationToken ct = default);
    /// <summary>Deletes a review.</summary>
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
    /// <summary>Gets paged reviews and rating information for a course.</summary>
    Task<Result<ReviewSummaryResponse>> GetByCourseAsync(int courseId, int page, int pageSize, CancellationToken ct = default);
    /// <summary>Gets the current user's review for a course.</summary>
    Task<Result<ReviewResponse>> GetMineAsync(int courseId, CancellationToken ct = default);
}
/// <summary>
/// Defines course announcement publishing and retrieval operations.
/// </summary>
public interface IAnnouncementService
{
    /// <summary>Publishes an announcement for a course.</summary>
    Task<Result<AnnouncementResponse>> CreateAsync(int courseId, AnnouncementRequest request, CancellationToken ct = default);
    /// <summary>Gets announcements published for a course.</summary>
    Task<Result<IReadOnlyList<AnnouncementResponse>>> GetByCourseAsync(int courseId, CancellationToken ct = default);
}
/// <summary>
/// Defines instructor and administrator analytics queries.
/// </summary>
public interface IAnalyticsService
{
    /// <summary>Gets analytics for the current instructor.</summary>
    Task<Result<InstructorAnalyticsResponse>> GetInstructorAsync(int? courseId, DateTime? from, DateTime? to, CancellationToken ct = default);
    /// <summary>Gets platform-wide analytics for administrators.</summary>
    Task<Result<AdminAnalyticsResponse>> GetAdminAsync(DateTime? from, DateTime? to, CancellationToken ct = default);
}
/// <summary>
/// Defines current-user profile and password management operations.
/// </summary>
public interface IProfileService
{
    /// <summary>Gets the current user's profile.</summary>
    Task<Result<ProfileResponse>> GetAsync(CancellationToken ct = default);
    /// <summary>Updates the current user's profile.</summary>
    Task<Result<ProfileResponse>> UpdateAsync(UpdateProfileRequest request, CancellationToken ct = default);
    /// <summary>Changes the current user's password.</summary>
    Task<Result> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default);
}
/// <summary>
/// Defines lesson video upload, deletion, and playback URL operations.
/// </summary>
public interface IVideoService
{
    /// <summary>Uploads a video for a lesson.</summary>
    Task<Result<VideoResponse>> UploadAsync(int lessonId, Stream content, string fileName, string contentType, long size, CancellationToken ct = default);
    /// <summary>Deletes the video associated with a lesson.</summary>
    Task<Result> DeleteAsync(int lessonId, CancellationToken ct = default);
    /// <summary>Gets a temporary playback URL for a lesson video.</summary>
    Task<Result<VideoStreamResponse>> GetStreamAsync(int lessonId, CancellationToken ct = default);
}
