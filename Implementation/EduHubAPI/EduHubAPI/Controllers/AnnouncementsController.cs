
using EduHub.Application.Dtos.P2Dtos;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>
/// Exposes course announcement publishing and retrieval endpoints.
/// </summary>
[ApiController]
[Route("api/courses/{courseId:int}/announcements")]
[Authorize]
public sealed class AnnouncementsController(
    IAnnouncementService service) : ControllerBase
{
    /// <summary>
    /// Publishes a course announcement.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    public async Task<IActionResult> Create(
        int courseId,
        AnnouncementRequest request,
        CancellationToken ct)
    {
        var result = await service.CreateAsync(courseId, request, ct);

        return result.IsSuccess
            ? CreatedAtAction(nameof(Get), new { courseId }, result.Value)
            : result.ToProblem();
    }

    /// <summary>
    /// Returns announcements for a course the current user can access.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get(
        int courseId,
        CancellationToken ct)
    {
        var result = await service.GetByCourseAsync(courseId, ct);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }
}
