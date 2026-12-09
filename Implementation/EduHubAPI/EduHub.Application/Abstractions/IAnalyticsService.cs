using EduHub.Application.Dtos.AnalyticsDtos;

namespace EduHub.Application.Abstractions;

/// <summary>
/// Provides aggregated analytics for instructors (their own courses) and admins (platform-wide).
/// </summary>
public interface IAnalyticsService
{
    /// <summary>
    /// Returns analytics for all courses owned by the given instructor, optionally
    /// filtered to a single course and/or a date range (based on enrollment date).
    /// </summary>
    /// <param name="instructorId">The instructor identifier.</param>
    /// <param name="courseId">An optional course identifier used to limit the results.</param>
    /// <param name="from">An optional inclusive start date.</param>
    /// <param name="to">An optional inclusive end date.</param>
    /// <param name="ct">A token for cancelling the operation.</param>
    /// <returns>The instructor analytics result.</returns>
    Task<EduHub.Application.Common.Result<InstructorAnalyticsDto>> GetInstructorAnalyticsAsync(
        int instructorId, int? courseId, DateTime? from, DateTime? to, CancellationToken ct = default);

    /// <summary>
    /// Returns platform-wide analytics for the admin dashboard, optionally filtered
    /// to a date range (based on enrollment date).
    /// </summary>
    /// <param name="from">An optional inclusive start date.</param>
    /// <param name="to">An optional inclusive end date.</param>
    /// <param name="ct">A token for cancelling the operation.</param>
    /// <returns>The platform analytics result.</returns>
    Task<EduHub.Application.Common.Result<AdminAnalyticsDto>> GetAdminAnalyticsAsync(
        DateTime? from, DateTime? to, CancellationToken ct = default);
}
