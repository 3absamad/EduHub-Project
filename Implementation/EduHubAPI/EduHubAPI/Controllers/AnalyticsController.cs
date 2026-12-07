using EduHub.Application.Abstractions;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduHubAPI.Controllers;

/// <summary>
/// Aggregated analytics for instructors (their own courses) and admins (platform-wide).
/// </summary>
[ApiController]
[Route("api/analytics")]
[Authorize]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analytics;

    public AnalyticsController(IAnalyticsService analytics)
    {
        _analytics = analytics;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>
    /// Returns analytics for the current instructor's own courses, optionally filtered by
    /// a single course and/or a date range.
    /// </summary>
    [HttpGet("instructor")]
    public async Task<IActionResult> GetInstructorAnalytics(
        [FromQuery] int? courseId,
        [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
    {
        var result = await _analytics.GetInstructorAnalyticsAsync(CurrentUserId, courseId, from, to, ct);

        if (!result.IsSuccess)
            return result.ToProblem();

        return Ok(result.Value);
    }

    /// <summary>
    /// Returns platform-wide analytics for the admin dashboard, optionally filtered by a date range.
    /// </summary>
    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAdminAnalytics(
        [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
    {
        var result = await _analytics.GetAdminAnalyticsAsync(from, to, ct);

        if (!result.IsSuccess)
            return result.ToProblem();

        return Ok(result.Value);
    }
}