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
    Task<EduHub.Application.Common.Result<InstructorAnalyticsDto>> GetInstructorAnalyticsAsync(
        int instructorId, int? courseId, DateTime? from, DateTime? to, CancellationToken ct = default);

    /// <summary>
    /// Returns platform-wide analytics for the admin dashboard, optionally filtered
    /// to a date range (based on enrollment date).
    /// </summary>
    Task<EduHub.Application.Common.Result<AdminAnalyticsDto>> GetAdminAnalyticsAsync(
        DateTime? from, DateTime? to, CancellationToken ct = default);
}