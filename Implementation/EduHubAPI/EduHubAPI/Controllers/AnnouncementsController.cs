using EduHub.Application.Dtos.P2Dtos;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EduHubAPI.Controllers;
[ApiController]
[Route("api/courses/{courseId:int}/announcements")]
[Authorize]
/// <summary>
/// Exposes course announcement publishing and retrieval endpoints.
/// </summary>
public sealed class AnnouncementsController(IAnnouncementService service):ControllerBase
{
    [HttpPost,Authorize(Roles=$"{Roles.Instructor},{Roles.Admin}")]
    /// <summary>
    /// Publishes a course announcement.
    /// </summary>
    public async Task<IActionResult> Create(int courseId,AnnouncementRequest request,CancellationToken ct){var r=await service.CreateAsync(courseId,request,ct);return r.IsSuccess?CreatedAtAction(nameof(Get),new{courseId},r.Value):r.ToProblem();}
    [HttpGet]
    /// <summary>
    /// Returns announcements for a course the current user can access.
    /// </summary>
    public async Task<IActionResult> Get(int courseId,CancellationToken ct){var r=await service.GetByCourseAsync(courseId,ct);return r.IsSuccess?Ok(r.Value):r.ToProblem();}
}
