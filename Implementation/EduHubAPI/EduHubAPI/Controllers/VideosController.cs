
using EduHub.Application.Services;
using EduHub.Domain.Constants;
using EduHub.Infrastructure.Services.P2;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace EduHubAPI.Controllers;

/// <summary>
/// Exposes endpoints for uploading, deleting, and streaming lesson videos.
/// </summary>
[ApiController]
[Route("api/lessons/{lessonId:int}/video")]
[Authorize]
public sealed class VideosController(
    IVideoService service,
    IOptions<BlobOptions> options) : ControllerBase
{
    /// <summary>
    /// Validates and stores a video file for the specified lesson.
    /// </summary>
    [HttpPost]
    [RequestSizeLimit(524288000)]
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    public async Task<IActionResult> Upload(
        int lessonId,
        IFormFile file,
        CancellationToken ct)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Validation",
                Detail = "A non-empty video file is required.",
                Status = 400
            });
        }

        var max = options.Value.MaxVideoSizeMb * 1024L * 1024L;

        if (file.Length > max)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Validation",
                Detail = $"Maximum video size is {options.Value.MaxVideoSizeMb} MB.",
                Status = 400
            });
        }

        await using var stream = file.OpenReadStream();

        var r = await service.UploadAsync(
            lessonId,
            stream,
            file.FileName,
            file.ContentType,
            file.Length,
            ct);

        return r.IsSuccess ? Ok(r.Value) : r.ToProblem();
    }

    /// <summary>
    /// Deletes the stored video for the specified lesson.
    /// </summary>
    [HttpDelete]
    [Authorize(Roles = $"{Roles.Instructor},{Roles.Admin}")]
    public async Task<IActionResult> Delete(int lessonId, CancellationToken ct)
    {
        var r = await service.DeleteAsync(lessonId, ct);

        return r.IsSuccess ? NoContent() : r.ToProblem();
    }

    /// <summary>
    /// Returns a temporary playback URL for a lesson video.
    /// </summary>
    [HttpGet("~/api/lessons/{lessonId:int}/stream")]
    [AllowAnonymous]
    public async Task<IActionResult> Stream(int lessonId, CancellationToken ct)
    {
        var r = await service.GetStreamAsync(lessonId, ct);

        return r.IsSuccess ? Ok(r.Value) : r.ToProblem();
    }
}
