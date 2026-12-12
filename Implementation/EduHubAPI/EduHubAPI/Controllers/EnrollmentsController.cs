using EduHub.Application.Dtos.EnrollmentDtos;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>Endpoints for student course enrollments.</summary>
/// <param name="enrollmentService">The enrollment service.</param>
[ApiController]
[Route("api/enrollments")]
[Authorize(Roles = Roles.Student)]
public sealed class EnrollmentsController(IEnrollmentService enrollmentService) : ControllerBase
{
    /// <summary>Enrolls the authenticated student in a published free course.</summary>
    /// <param name="courseId">The course identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The created enrollment.</returns>
    /// <response code="201">Enrolled successfully.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Student profile is required.</response>
    /// <response code="404">Course not found.</response>
    /// <response code="409">Already enrolled in this course.</response>
    /// <response code="422">Course is not published or is paid (requires checkout).</response>
    [HttpPost("courses/{courseId:int}")]
    [ProducesResponseType(typeof(EnrollmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> EnrollFree(int courseId, CancellationToken ct)
    {
        var result = await enrollmentService.EnrollFreeAsync(courseId, ct);
        return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
    }

    /// <summary>Gets all enrollments for the authenticated student.</summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The student's enrollments with progress and status.</returns>
    /// <response code="200">Returns the student's enrollments.</response>
    /// <response code="401">Authentication is required.</response>
    [HttpGet("mine")]
    [ProducesResponseType(typeof(IReadOnlyList<EnrollmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMine(CancellationToken ct)
    {
        var result = await enrollmentService.GetMineAsync(ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Checks the authenticated student's enrollment status for a course.</summary>
    /// <param name="courseId">The course identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The enrollment status and progress.</returns>
    /// <response code="200">Returns enrollment status.</response>
    /// <response code="401">Authentication is required.</response>
    [HttpGet("courses/{courseId:int}/status")]
    [ProducesResponseType(typeof(EnrollmentStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetStatus(int courseId, CancellationToken ct)
    {
        var result = await enrollmentService.GetStatusAsync(courseId, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
