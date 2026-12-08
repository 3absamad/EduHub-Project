using EduHub.Application.Dtos.SectionDtos;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>Endpoints for managing sections (modules) within courses.</summary>
[ApiController]
[Route("api")]
[Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
public sealed class SectionsController(ISectionService sectionService) : ControllerBase
{
    /// <summary>Gets all ordered sections (and their lessons) for a course.</summary>
    /// <param name="courseId">The parent course identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Ordered sections in the course.</returns>
    /// <response code="200">Returns the course sections.</response>
    /// <response code="404">Course was not found or is not accessible.</response>
    [HttpGet("courses/{courseId:int}/sections")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<GetSectionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllByCourse(int courseId, CancellationToken ct)
    {
        var result = await sectionService.GetAllByCourseAsync(courseId, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Gets a single section and its ordered lessons.</summary>
    /// <param name="id">The section identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The section details.</returns>
    /// <response code="200">Returns the section.</response>
    /// <response code="404">Section was not found or is not accessible.</response>
    [HttpGet("sections/{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(GetSectionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await sectionService.GetByIdAsync(id, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Adds a new section to a course.</summary>
    /// <param name="courseId">The parent course identifier.</param>
    /// <param name="request">The section creation payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The created section.</returns>
    /// <response code="201">Section created successfully.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">You do not own the parent course.</response>
    /// <response code="404">Course was not found.</response>
    [HttpPost("courses/{courseId:int}/sections")]
    [ProducesResponseType(typeof(GetSectionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(int courseId, [FromBody] CreateSectionRequest request, CancellationToken ct)
    {
        var result = await sectionService.CreateAsync(courseId, request, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : result.ToProblem();
    }

    /// <summary>Updates an existing section.</summary>
    /// <param name="id">The section identifier.</param>
    /// <param name="request">The updated section fields.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The updated section.</returns>
    /// <response code="200">Section updated successfully.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">You do not own the parent course.</response>
    /// <response code="404">Section was not found.</response>
    [HttpPut("sections/{id:int}")]
    [ProducesResponseType(typeof(GetSectionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSectionRequest request, CancellationToken ct)
    {
        var result = await sectionService.UpdateAsync(id, request, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Reorders all sections within a course.</summary>
    /// <param name="courseId">The parent course identifier.</param>
    /// <param name="request">The complete ordered list of section IDs.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">Sections reordered successfully.</response>
    /// <response code="400">Validation failed or section IDs do not match the course.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">You do not own the parent course.</response>
    /// <response code="404">Course was not found.</response>
    [HttpPut("courses/{courseId:int}/sections/reorder")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reorder(int courseId, [FromBody] ReorderSectionsRequest request, CancellationToken ct)
    {
        var result = await sectionService.ReorderAsync(courseId, request, ct);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    /// <summary>Deletes a section and its lessons.</summary>
    /// <param name="id">The section identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">Section deleted successfully.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">You do not own the parent course.</response>
    /// <response code="404">Section was not found.</response>
    [HttpDelete("sections/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await sectionService.DeleteAsync(id, ct);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
