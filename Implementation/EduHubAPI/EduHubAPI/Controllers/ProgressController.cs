using EduHub.Application.Services;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>Provides learning progress endpoints for students.</summary>
/// <param name="learningService">The learning service.</param>
[ApiController]
[Route("api/progress")]
[Authorize(Roles = "Student")]
public class ProgressController(ILearningService learningService) : ControllerBase
{
    /// <summary>Gets progress for a course.</summary>
    [HttpGet("courses/{courseId}")]
    public async Task<IActionResult> GetCourseProgress(int courseId, CancellationToken ct) { var result = await learningService.GetCourseProgressAsync(courseId, ct); return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); }
    /// <summary>Marks a lesson as completed.</summary>
    [HttpPost("lessons/{lessonId}/complete")]
    public async Task<IActionResult> MarkComplete(int lessonId, CancellationToken ct) { var result = await learningService.MarkCompleteAsync(lessonId, ct); return result.IsSuccess ? NoContent() : result.ToProblem(); }
}
