using EduHub.Application.Abstractions;
using EduHub.Application.Announcements;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>
/// Manages course announcements.
/// </summary>
[ApiController]
[Route("api/courses/{courseId:int}/announcements")]
public class AnnouncementsController : ControllerBase
{
    private readonly IAnnouncementService _announcements;

    public AnnouncementsController(IAnnouncementService announcements)
    {
        _announcements = announcements;
    }

    /// <summary>
    /// Gets all announcements for a course.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetForCourse(int courseId, CancellationToken ct)
    {
        var result = await _announcements.GetForCourseAsync(courseId, ct);
        return Ok(result);
    }

    /// <summary>
    /// Publishes a new announcement for the course and notifies every enrolled student.
    /// </summary>
    /// <remarks>
    /// TODO: restrict to the course's instructor/owner once Identity/JWT (ICurrentUserService)
    /// and [Authorize] are wired up by Person 1.
    /// </remarks>
    [HttpPost]
    public async Task<IActionResult> Create(int courseId, [FromBody] CreateAnnouncementDto dto, CancellationToken ct)
    {
        var result = await _announcements.CreateAsync(courseId, dto, ct);

        if (result is null)
            return NotFound($"Course {courseId} was not found.");

        return CreatedAtAction(nameof(GetForCourse), new { courseId }, result);
    }
}