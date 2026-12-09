
using EduHub.Application.Dtos.P2Dtos;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>
/// Exposes course review endpoints.
/// </summary>
[ApiController]
[Route("api")]
public sealed class ReviewsController(IReviewService service) : ControllerBase
{
    /// <summary>
    /// Creates a review for the specified course.
    /// </summary>
    [HttpPost("courses/{courseId:int}/reviews")]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> Create(
        int courseId,
        ReviewRequest request,
        CancellationToken ct)
    {
        var r = await service.CreateAsync(courseId, request, ct);

        return r.IsSuccess
            ? CreatedAtAction(nameof(GetMine), new { courseId }, r.Value)
            : r.ToProblem();
    }

    /// <summary>
    /// Updates an existing review.
    /// </summary>
    [HttpPut("reviews/{id:int}")]
    [Authorize(Roles = $"{Roles.Student},{Roles.Admin}")]
    public async Task<IActionResult> Update(
        int id,
        ReviewRequest request,
        CancellationToken ct)
    {
        var r = await service.UpdateAsync(id, request, ct);

        return r.IsSuccess ? Ok(r.Value) : r.ToProblem();
    }

    /// <summary>
    /// Deletes an existing review.
    /// </summary>
    [HttpDelete("reviews/{id:int}")]
    [Authorize(Roles = $"{Roles.Student},{Roles.Admin}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var r = await service.DeleteAsync(id, ct);

        return r.IsSuccess ? NoContent() : r.ToProblem();
    }

    /// <summary>
    /// Returns paginated reviews and rating aggregates for a course.
    /// </summary>
    [HttpGet("courses/{courseId:int}/reviews")]
    [AllowAnonymous]
    public async Task<IActionResult> Get(
        int courseId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var r = await service.GetByCourseAsync(courseId, page, pageSize, ct);

        return r.IsSuccess ? Ok(r.Value) : r.ToProblem();
    }

    /// <summary>
    /// Returns the signed-in student's review for a course.
    /// </summary>
    [HttpGet("courses/{courseId:int}/reviews/mine")]
    [Authorize(Roles = Roles.Student)]
    public async Task<IActionResult> GetMine(int courseId, CancellationToken ct)
    {
        var r = await service.GetMineAsync(courseId, ct);

        return r.IsSuccess ? Ok(r.Value) : r.ToProblem();
    }
}
