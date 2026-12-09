using EduHub.Application.Dtos.AiDtos;
using EduHub.Application.Services;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EduHubAPI.Controllers;

/// <summary>Provides AI-powered lesson, course, usage, and support endpoints.</summary>
/// <param name="ai">The AI service.</param>
[ApiController]
[Authorize]
public class AiController(IAiService ai) : ControllerBase
{
    /// <summary>Generates a summary for a lesson.</summary>
    /// <param name="lessonId">The lesson identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    [HttpPost("api/ai/lessons/{lessonId:int}/summary")]
    public async Task<IActionResult> Summarize(int lessonId, CancellationToken ct)
    { 
        var r = await ai.SummarizeLessonAsync(lessonId, ct); 
        return r.IsSuccess ? Ok(r.Value) : r.ToProblem(); 
    }

    /// <summary>Gets the generated summary for a lesson.</summary>
    /// <param name="lessonId">The lesson identifier.</param>
    /// <param name="ct">Cancellation token.</param>
    [HttpGet("api/ai/lessons/{lessonId:int}/summary")]
    public async Task<IActionResult> GetSummary(int lessonId, CancellationToken ct)
    { 
        var r = await ai.GetSummaryAsync(lessonId, ct); 
        return r.IsSuccess ? Ok(r.Value) : r.ToProblem(); 
    }

    /// <summary>Answers a question about a course.</summary>
    /// <param name="courseId">The course identifier.</param>
    /// <param name="request">The question request.</param>
    /// <param name="ct">Cancellation token.</param>
    [HttpPost("api/ai/courses/{courseId:int}/ask")]
    public async Task<IActionResult> Ask(int courseId, [FromBody] AskRequest request, CancellationToken ct)
    { 
        var r = await ai.AskCourseAsync(courseId, request, ct); 
        return r.IsSuccess ? Ok(r.Value) : r.ToProblem(); 
    }

    /// <summary>Gets AI usage information for the current user.</summary>
    /// <param name="ct">Cancellation token.</param>
    [HttpGet("api/ai/usage")]
    public async Task<IActionResult> Usage(CancellationToken ct)
    { 
        var r = await ai.GetUsageAsync(ct); 
        return r.IsSuccess ? Ok(r.Value) : r.ToProblem(); 
    }

    /// <summary>Submits an anonymous support question.</summary>
    /// <param name="request">The support question request.</param>
    /// <param name="ct">Cancellation token.</param>
    [HttpPost("api/support/ask")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingExtensions.AuthPolicy)]
    public async Task<IActionResult> SupportAsk([FromBody] AskRequest request, CancellationToken ct)
    { 
        var r = await ai.SupportAskAsync(request, ct); 
        return r.IsSuccess ? Ok(r.Value) : r.ToProblem(); 
    }
}
