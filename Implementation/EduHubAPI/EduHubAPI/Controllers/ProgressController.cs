using EduHub.Application.Services;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

[ApiController]
[Route("api/progress")]
[Authorize(Roles = "Student")]
public class ProgressController(ILearningService learningService) : ControllerBase
{
    [HttpGet("courses/{courseId}")]
    public async Task<IActionResult> GetCourseProgress(int courseId, CancellationToken ct) { var result = await learningService.GetCourseProgressAsync(courseId, ct); return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); }
    [HttpPost("lessons/{lessonId}/complete")]
    public async Task<IActionResult> MarkComplete(int lessonId, CancellationToken ct) { var result = await learningService.MarkCompleteAsync(lessonId, ct); return result.IsSuccess ? NoContent() : result.ToProblem(); }
}
