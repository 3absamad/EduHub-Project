using EduHub.Application.Abstractions;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>
/// Aggregated analytics for instructors (their own courses) and admins (platform-wide).
/// </summary>
[ApiController]
[Route("api/analytics")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analytics;

    public AnalyticsController(IAnalyticsService analytics)
    {
        _analytics = analytics;
    }

    /// <summary>
    /// Returns analytics for the given instructor's courses, optionally filtered by
    /// a single course and/or a date range.
    /// </summary>
    /// <remarks>
    /// TODO: replace the "instructorId" query parameter with the authenticated user's id
    /// once Identity/JWT (ICurrentUserService) is wired up by Person 1.
    /// </remarks>
    [HttpGet("instructor")]
    public async Task<IActionResult> GetInstructorAnalytics(
        [FromQuery] int instructorId, [FromQuery] int? courseId,
        [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
    {
        var result = await _analytics.GetInstructorAnalyticsAsync(instructorId, courseId, from, to, ct);

        if (!result.IsSuccess)
            return result.ToProblem();

        return Ok(result.Value);
    }

    /// <summary>
    /// Returns platform-wide analytics for the admin dashboard, optionally filtered by a date range.
    /// </summary>
    /// <remarks>
    /// TODO: restrict to Admin role once Identity/JWT (ICurrentUserService) is wired up by Person 1.
    /// </remarks>
    [HttpGet("admin")]
    public async Task<IActionResult> GetAdminAnalytics(
        [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
    {
        var result = await _analytics.GetAdminAnalyticsAsync(from, to, ct);

        if (!result.IsSuccess)
            return result.ToProblem();

        return Ok(result.Value);
    }
}