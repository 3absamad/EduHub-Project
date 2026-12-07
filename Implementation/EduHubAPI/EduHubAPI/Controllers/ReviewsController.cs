using EduHub.Application.Dtos.P2Dtos;
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EduHubAPI.Controllers;
[ApiController]
[Route("api")]
/// <summary>
/// Exposes course review endpoints.
/// </summary>
public sealed class ReviewsController(IReviewService service):ControllerBase
{
    [HttpPost("courses/{courseId:int}/reviews"),Authorize(Roles=Roles.Student)]
    /// <summary>
    /// Creates a review for the specified course.
    /// </summary>
    public async Task<IActionResult> Create(int courseId,ReviewRequest request,CancellationToken ct){var r=await service.CreateAsync(courseId,request,ct);return r.IsSuccess?CreatedAtAction(nameof(GetMine),new{courseId},r.Value):r.ToProblem();}
    [HttpPut("reviews/{id:int}"),Authorize(Roles=$"{Roles.Student},{Roles.Admin}")]
    /// <summary>
    /// Updates an existing review.
    /// </summary>
    public async Task<IActionResult> Update(int id,ReviewRequest request,CancellationToken ct){var r=await service.UpdateAsync(id,request,ct);return r.IsSuccess?Ok(r.Value):r.ToProblem();}
    [HttpDelete("reviews/{id:int}"),Authorize(Roles=$"{Roles.Student},{Roles.Admin}")]
    /// <summary>
    /// Deletes an existing review.
    /// </summary>
    public async Task<IActionResult> Delete(int id,CancellationToken ct){var r=await service.DeleteAsync(id,ct);return r.IsSuccess?NoContent():r.ToProblem();}
    [HttpGet("courses/{courseId:int}/reviews"),AllowAnonymous]
    /// <summary>
    /// Returns paginated reviews and rating aggregates for a course.
    /// </summary>
    public async Task<IActionResult> Get(int courseId,[FromQuery]int page=1,[FromQuery]int pageSize=10,CancellationToken ct=default){var r=await service.GetByCourseAsync(courseId,page,pageSize,ct);return r.IsSuccess?Ok(r.Value):r.ToProblem();}
    [HttpGet("courses/{courseId:int}/reviews/mine"),Authorize(Roles=Roles.Student)]
    /// <summary>
    /// Returns paginated reviews and rating aggregates for a course.
    /// </summary>
    public async Task<IActionResult> GetMine(int courseId,CancellationToken ct){var r=await service.GetMineAsync(courseId,ct);return r.IsSuccess?Ok(r.Value):r.ToProblem();}
}
