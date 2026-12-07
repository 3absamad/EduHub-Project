using EduHub.Application.Abstractions;
using EduHub.Application.Announcements;
using EduHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EduHubAPI.Controllers;

/// <summary>
/// Manages course announcements.
/// </summary>
[ApiController]
[Route("api/courses/{courseId:int}/announcements")]
public class AnnouncementsController : ControllerBase
{
    private readonly IAnnouncementService _announcements;
    private readonly AppDbContext _db;

    public AnnouncementsController(IAnnouncementService announcements, AppDbContext db)
    {
        _announcements = announcements;
        _db = db;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>
    /// Gets all announcements for a course. Open to anyone (including anonymous visitors
    /// browsing a public course page).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetForCourse(int courseId, CancellationToken ct)
    {
        var result = await _announcements.GetForCourseAsync(courseId, ct);
        return Ok(result);
    }

    /// <summary>
    /// Publishes a new announcement for the course and notifies every enrolled student.
    /// Only the course's own instructor or an admin may do this.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> Create(int courseId, [FromBody] CreateAnnouncementDto dto, CancellationToken ct)
    {
        if (!User.IsInRole("Admin"))
        {
            var isOwner = await _db.Courses.AnyAsync(c => c.Id == courseId && c.InstructorId == CurrentUserId, ct);
            if (!isOwner)
                return Forbid();
        }

        var result = await _announcements.CreateAsync(courseId, dto, ct);

        if (result is null)
            return NotFound($"Course {courseId} was not found.");

        return CreatedAtAction(nameof(GetForCourse), new { courseId }, result);
    }
}