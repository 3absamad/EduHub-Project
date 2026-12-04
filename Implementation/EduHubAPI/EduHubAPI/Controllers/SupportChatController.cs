using EduHub.Application.Abstractions;
using EduHub.Application.Ai;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>
/// General platform support chatbot, grounded in admin-approved support documents.
/// </summary>
[ApiController]
[Route("api/ai/support")]
public class SupportChatController : ControllerBase
{
    private readonly ISupportChatService _support;

    public SupportChatController(ISupportChatService support)
    {
        _support = support;
    }

    /// <summary>
    /// Asks the platform support chatbot a general question (not tied to a specific course).
    /// </summary>
    /// <remarks>
    /// TODO: replace the "userId" query parameter with the authenticated user's id
    /// once Identity/JWT (ICurrentUserService) is wired up by Person 1.
    /// </remarks>
    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromQuery] int? userId, [FromBody] AskAssistantRequest request, CancellationToken ct)
    {
        var result = await _support.AskAsync(userId, request.Question, ct);

        if (!result.IsSuccess)
            return result.ToProblem();

        return Ok(result.Value);
    }
}