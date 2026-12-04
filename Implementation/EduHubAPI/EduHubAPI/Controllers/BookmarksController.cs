using EduHub.Application.Services;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

[ApiController]
[Route("api/bookmarks")]
[Authorize(Roles = "Student")]
public class BookmarksController(ILearningService learningService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMine(CancellationToken ct) { var result = await learningService.GetBookmarksAsync(ct); return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); }
    [HttpPost("lessons/{lessonId}")]
    public async Task<IActionResult> Create(int lessonId, CancellationToken ct) { var result = await learningService.AddBookmarkAsync(lessonId, ct); return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) { var result = await learningService.DeleteBookmarkAsync(id, ct); return result.IsSuccess ? NoContent() : result.ToProblem(); }
}
