using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EduHubAPI.Controllers;
[ApiController]
[Route("api/analytics")]
[Authorize]
/// <summary>
/// Exposes role-protected analytics endpoints.
/// </summary>
public sealed class AnalyticsController(IAnalyticsService service):ControllerBase
{
    [HttpGet("instructor"),Authorize(Roles=Roles.Instructor)]
    /// <summary>
    /// Returns analytics for the signed-in instructor.
    /// </summary>
    public async Task<IActionResult> Instructor([FromQuery]int? courseId,[FromQuery]DateTime? from,[FromQuery]DateTime? to,CancellationToken ct){var r=await service.GetInstructorAsync(courseId,from,to,ct);return r.IsSuccess?Ok(r.Value):r.ToProblem();}
    [HttpGet("admin"),Authorize(Roles=Roles.Admin)]
    /// <summary>
    /// Returns platform analytics to an administrator.
    /// </summary>
    public async Task<IActionResult> Admin([FromQuery]DateTime? from,[FromQuery]DateTime? to,CancellationToken ct){var r=await service.GetAdminAsync(from,to,ct);return r.IsSuccess?Ok(r.Value):r.ToProblem();}
}
