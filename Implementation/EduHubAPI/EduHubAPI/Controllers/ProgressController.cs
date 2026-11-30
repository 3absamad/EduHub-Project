
using EduHub.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers
{
    /// <summary>
    /// Handles student course progress operations.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProgressController : ControllerBase
    {
        private readonly IProgressService _progressService;

        /// <summary>
        /// Initializes the progress controller.
        /// </summary>
        public ProgressController(IProgressService progressService)
        {
            _progressService = progressService;
        }

        /// <summary>
        /// Gets the current student's progress in a course.
        /// </summary>
        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetCourseProgress(
            int courseId,
            CancellationToken ct)
        {
            try
            {
                var progress = await _progressService
                    .GetCourseProgressAsync(courseId, ct);

                return Ok(new { ProgressPercentage = progress });
            }
            catch (InvalidOperationException)
            {
                return Forbid();
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }

        /// <summary>
        /// Marks a lesson as completed.
        /// </summary>
        [HttpPost("lessons/{lessonId}/complete")]
        public async Task<IActionResult> MarkComplete(
            int lessonId,
            CancellationToken ct)
        {
            try
            {
                await _progressService.MarkCompleteAsync(lessonId, ct);

                return Ok(new
                {
                    Message = "Lesson marked as completed."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { ex.Message });
            }
            catch (InvalidOperationException)
            {
                return Forbid();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { ex.Message });
            }
        }
    }
}
