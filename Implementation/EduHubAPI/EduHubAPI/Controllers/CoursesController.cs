using EduHub.Application.Common;
using EduHub.Application.Dtos.CourseDtos;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>Endpoints for creating, searching, retrieving, updating, submitting, and deleting courses.</summary>
/// <param name="courseService">The course service.</param>
[ApiController]
[Route("api/courses")]
[Authorize]
public sealed class CoursesController(ICourseService courseService) : ControllerBase
{
    /// <summary>Searches, filters, sorts, and paginates published courses.</summary>
    /// <param name="filter">Search, filter, sorting, and pagination parameters.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A paginated list of matching published courses.</returns>
    /// <response code="200">Returns matching published courses.</response>
    /// <response code="400">Invalid filter or pagination parameters.</response>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedList<GetCourseResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search([FromQuery] CourseFilterRequest filter, CancellationToken ct)
    {
        var result = await courseService.SearchAsync(filter, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Gets details of a course including its ordered sections and lessons.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The course details if published, or if owned by the requesting instructor/admin.</returns>
    /// <response code="200">Returns the course details.</response>
    /// <response code="404">Course was not found or is not accessible.</response>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(GetCourseDetailsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await courseService.GetByIdAsync(id, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Gets all courses created by the authenticated instructor across all statuses.</summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A list of the instructor's courses.</returns>
    /// <response code="200">Returns the instructor's courses.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Only instructors can access their own courses list.</response>
    [HttpGet("mine")]
    [Authorize(Roles = Roles.Instructor)]
    [ProducesResponseType(typeof(IReadOnlyList<GetCourseResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetMine(CancellationToken ct)
    {
        var result = await courseService.GetMineAsync(ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Creates a new course in Draft status for the authenticated instructor.</summary>
    /// <param name="request">The course creation payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The newly created course.</returns>
    /// <response code="201">Course created successfully in Draft status.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Only instructors with an instructor profile can create courses.</response>
    /// <response code="404">The specified subcategory was not found.</response>
    [HttpPost]
    [Authorize(Roles = Roles.Instructor)]
    [ProducesResponseType(typeof(GetCourseResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] CreateCourseRequest request, CancellationToken ct)
    {
        var result = await courseService.CreateAsync(request, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : result.ToProblem();
    }

    /// <summary>Updates an existing course owned by the authenticated instructor (or admin).</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="request">The updated course fields.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The updated course.</returns>
    /// <response code="200">Course updated successfully.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">You do not own this course.</response>
    /// <response code="404">Course or subcategory was not found.</response>
    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    [ProducesResponseType(typeof(GetCourseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCourseRequest request, CancellationToken ct)
    {
        var result = await courseService.UpdateAsync(id, request, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Submits a Draft or Rejected course for admin approval after verifying required content.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The updated course in PendingApproval status.</returns>
    /// <response code="200">Course submitted for approval.</response>
    /// <response code="400">Course is missing required fields, sections, or lessons.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">You do not own this course.</response>
    /// <response code="404">Course was not found.</response>
    /// <response code="409">Course cannot be submitted in its current status.</response>
    [HttpPost("{id:int}/submit")]
    [Authorize(Roles = Roles.Instructor)]
    [ProducesResponseType(typeof(GetCourseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Submit(int id, CancellationToken ct)
    {
        var result = await courseService.SubmitForApprovalAsync(id, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Deletes a course that has no student enrollments.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">Course deleted successfully.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">You do not own this course.</response>
    /// <response code="404">Course was not found.</response>
    /// <response code="409">Cannot delete a course that has active enrollments.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await courseService.DeleteAsync(id, ct);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
