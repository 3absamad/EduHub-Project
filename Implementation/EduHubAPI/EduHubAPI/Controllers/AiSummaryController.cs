using EduHub.Application.Abstractions;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>
/// Generates AI summaries of lesson transcripts.
/// </summary>
[ApiController]
[Route("api/ai/lessons")]
public class AiSummaryController : ControllerBase
{
    private readonly IAiSummaryService _summaries;

    public AiSummaryController(IAiSummaryService summaries)
    {
        _summaries = summaries;
    }

    /// <summary>
    /// Summarizes the lesson's video transcript into key bullet points.
    /// </summary>
    /// <remarks>
    /// TODO: replace the "userId" query parameter with the authenticated user's id
    /// once Identity/JWT (ICurrentUserService) is wired up by Person 1.
    /// </remarks>
    [HttpPost("{lessonId:int}/summary")]
    public async Task<IActionResult> Summarize(int lessonId, [FromQuery] int? userId, CancellationToken ct)
    {
        var result = await _summaries.SummarizeAsync(lessonId, userId, ct);

        if (!result.IsSuccess)
            return result.ToProblem();

        return Ok(result.Value);
    }
}