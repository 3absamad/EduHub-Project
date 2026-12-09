
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>
/// Exposes role-protected analytics endpoints.
/// </summary>
[ApiController]
[Route("api/analytics")]
[Authorize]
public sealed class AnalyticsController(IAnalyticsService service) : ControllerBase
{
    /// <summary>
    /// Returns analytics for the signed-in instructor.
    /// </summary>
    /// <param name="courseId">Optional course identifier.</param>
    /// <param name="from">Optional start date.</param>
    /// <param name="to">Optional end date.</param>
    /// <param name="ct">Cancellation token.</param>
    [HttpGet("instructor")]
    [Authorize(Roles = Roles.Instructor)]
    public async Task<IActionResult> Instructor(
        [FromQuery] int? courseId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken ct)
    {
        var result = await service.GetInstructorAsync(courseId, from, to, ct);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }

    /// <summary>
    /// Returns platform analytics to an administrator.
    /// </summary>
    /// <param name="from">Optional start date.</param>
    /// <param name="to">Optional end date.</param>
    /// <param name="ct">Cancellation token.</param>
    [HttpGet("admin")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Admin(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken ct)
    {
        var result = await service.GetAdminAsync(from, to, ct);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }
}
