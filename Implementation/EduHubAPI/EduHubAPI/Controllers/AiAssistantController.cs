using EduHub.Application.Abstractions;
using EduHub.Application.Ai;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>
/// AI learning assistant that answers student questions using the course's own materials.
/// </summary>
[ApiController]
[Route("api/ai/assistant")]
public class AiAssistantController : ControllerBase
{
    private readonly IAiAssistantService _assistant;

    public AiAssistantController(IAiAssistantService assistant)
    {
        _assistant = assistant;
    }

    /// <summary>
    /// Asks the assistant a question about a specific course, grounded in that course's materials.
    /// </summary>
    /// <remarks>
    /// TODO: replace the "userId" query parameter with the authenticated user's id
    /// once Identity/JWT (ICurrentUserService) is wired up by Person 1.
    /// </remarks>
    [HttpPost("courses/{courseId:int}/ask")]
    public async Task<IActionResult> Ask(int courseId, [FromQuery] int? userId, [FromBody] AskAssistantRequest request, CancellationToken ct)
    {
        var result = await _assistant.AskAsync(courseId, userId, request.Question, ct);

        if (!result.IsSuccess)
            return result.ToProblem();

        return Ok(result.Value);
    }
}