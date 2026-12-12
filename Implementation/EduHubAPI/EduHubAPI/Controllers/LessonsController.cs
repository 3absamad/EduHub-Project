using EduHub.Application.Dtos.LessonDtos;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>Endpoints for managing lessons within course sections.</summary>
/// <param name="lessonService">The lesson service.</param>
[ApiController]
[Route("api")]
[Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
public sealed class LessonsController(ILessonService lessonService) : ControllerBase
{
    /// <summary>Gets all ordered lessons inside a section.</summary>
    /// <param name="sectionId">The parent section (module) identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Ordered lessons in the section.</returns>
    /// <response code="200">Returns the section lessons.</response>
    /// <response code="404">Section was not found or is not accessible.</response>
    [HttpGet("sections/{sectionId:int}/lessons")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<GetLessonResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllBySection(int sectionId, CancellationToken ct)
    {
        var result = await lessonService.GetAllBySectionAsync(sectionId, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Gets a single lesson by identifier.</summary>
    /// <param name="id">The lesson identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The lesson details.</returns>
    /// <response code="200">Returns the lesson.</response>
    /// <response code="404">Lesson was not found or is not accessible.</response>
    [HttpGet("lessons/{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(GetLessonResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await lessonService.GetByIdAsync(id, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Adds a new lesson to a section.</summary>
    /// <param name="sectionId">The parent section (module) identifier.</param>
    /// <param name="request">The lesson creation payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The created lesson.</returns>
    /// <response code="201">Lesson created successfully.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">You do not own the parent course.</response>
    /// <response code="404">Section was not found.</response>
    [HttpPost("sections/{sectionId:int}/lessons")]
    [ProducesResponseType(typeof(GetLessonResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(int sectionId, [FromBody] CreateLessonRequest request, CancellationToken ct)
    {
        var result = await lessonService.CreateAsync(sectionId, request, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : result.ToProblem();
    }

    /// <summary>Updates an existing lesson.</summary>
    /// <param name="id">The lesson identifier.</param>
    /// <param name="request">The updated lesson fields.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The updated lesson.</returns>
    /// <response code="200">Lesson updated successfully.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">You do not own the parent course.</response>
    /// <response code="404">Lesson was not found.</response>
    [HttpPut("lessons/{id:int}")]
    [ProducesResponseType(typeof(GetLessonResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateLessonRequest request, CancellationToken ct)
    {
        var result = await lessonService.UpdateAsync(id, request, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Reorders all lessons within a section.</summary>
    /// <param name="sectionId">The parent section (module) identifier.</param>
    /// <param name="request">The complete ordered list of lesson IDs.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">Lessons reordered successfully.</response>
    /// <response code="400">Validation failed or lesson IDs do not match the section.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">You do not own the parent course.</response>
    /// <response code="404">Section was not found.</response>
    [HttpPut("sections/{sectionId:int}/lessons/reorder")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reorder(int sectionId, [FromBody] ReorderLessonsRequest request, CancellationToken ct)
    {
        var result = await lessonService.ReorderAsync(sectionId, request, ct);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    /// <summary>Deletes a lesson.</summary>
    /// <param name="id">The lesson identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">Lesson deleted successfully.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">You do not own the parent course.</response>
    /// <response code="404">Lesson was not found.</response>
    [HttpDelete("lessons/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await lessonService.DeleteAsync(id, ct);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
