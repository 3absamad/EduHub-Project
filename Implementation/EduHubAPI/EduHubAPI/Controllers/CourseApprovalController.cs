using EduHub.Application.Common;
using EduHub.Application.Dtos.CourseDtos;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>Admin endpoints for reviewing, approving, and rejecting submitted courses.</summary>
[ApiController]
[Route("api/admin/courses")]
[Authorize(Roles = Roles.Admin)]
public sealed class CourseApprovalController(ICourseApprovalService approvalService) : ControllerBase
{
    /// <summary>Gets a paginated list of courses awaiting admin approval.</summary>
    /// <param name="page">1-based page number (default 1).</param>
    /// <param name="pageSize">Page size between 1 and 50 (default 12).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A paginated list of pending courses.</returns>
    /// <response code="200">Returns pending courses.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Admin role is required.</response>
    [HttpGet("pending")]
    [ProducesResponseType(typeof(PagedList<GetCourseResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetPending([FromQuery] int page = 1, [FromQuery] int pageSize = 12, CancellationToken ct = default)
    {
        var result = await approvalService.GetPendingAsync(page, pageSize, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Approves a pending course, publishes it, and notifies the instructor.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The published course.</returns>
    /// <response code="200">Course approved and published.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Admin role is required.</response>
    /// <response code="404">Course was not found.</response>
    /// <response code="409">Course is not in PendingApproval status.</response>
    [HttpPost("{id:int}/approve")]
    [ProducesResponseType(typeof(GetCourseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Approve(int id, CancellationToken ct)
    {
        var result = await approvalService.ApproveAsync(id, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>Rejects a pending course with a mandatory reason and notifies the instructor.</summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="request">The rejection payload containing a mandatory reason.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The rejected course.</returns>
    /// <response code="200">Course rejected and instructor notified.</response>
    /// <response code="400">Rejection reason is missing or invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Admin role is required.</response>
    /// <response code="404">Course was not found.</response>
    /// <response code="409">Course is not in PendingApproval status.</response>
    [HttpPost("{id:int}/reject")]
    [ProducesResponseType(typeof(GetCourseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Reject(int id, [FromBody] RejectCourseRequest request, CancellationToken ct)
    {
        var result = await approvalService.RejectAsync(id, request, ct);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
