using EduHub.Application.Dtos.AiDtos;
using EduHub.Application.Services;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EduHubAPI.Controllers;

[ApiController]
[Authorize]
public class AiController(IAiService ai) : ControllerBase
{
    [HttpPost("api/ai/lessons/{lessonId:int}/summary")]
    public async Task<IActionResult> Summarize(int lessonId, CancellationToken ct)
    { 
        var r = await ai.SummarizeLessonAsync(lessonId, ct); 
        return r.IsSuccess ? Ok(r.Value) : r.ToProblem(); 
    }

    [HttpGet("api/ai/lessons/{lessonId:int}/summary")]
    public async Task<IActionResult> GetSummary(int lessonId, CancellationToken ct)
    { 
        var r = await ai.GetSummaryAsync(lessonId, ct); 
        return r.IsSuccess ? Ok(r.Value) : r.ToProblem(); 
    }

    [HttpPost("api/ai/courses/{courseId:int}/ask")]
    public async Task<IActionResult> Ask(int courseId, [FromBody] AskRequest request, CancellationToken ct)
    { 
        var r = await ai.AskCourseAsync(courseId, request, ct); 
        return r.IsSuccess ? Ok(r.Value) : r.ToProblem(); 
    }

    [HttpGet("api/ai/usage")]
    public async Task<IActionResult> Usage(CancellationToken ct)
    { 
        var r = await ai.GetUsageAsync(ct); 
        return r.IsSuccess ? Ok(r.Value) : r.ToProblem(); 
    }

    [HttpPost("api/support/ask")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingExtensions.AuthPolicy)]
    public async Task<IActionResult> SupportAsk([FromBody] AskRequest request, CancellationToken ct)
    { 
        var r = await ai.SupportAskAsync(request, ct); 
        return r.IsSuccess ? Ok(r.Value) : r.ToProblem(); 
    }
}