using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

/// <summary>Provides web endpoints for AI-generated lesson and course assistance.</summary>
/// <param name="api">The API client used to execute AI requests.</param>
public class AiController(ApiClient api) : Controller
{
    /// <summary>Requests an AI-generated summary for a lesson.</summary>
    /// <param name="lessonId">The lesson identifier.</param>
    /// <returns>A JSON response containing the summary result.</returns>
    [HttpPost, Authorize]
    public async Task<IActionResult> Summary(int lessonId) => Reply(await api.SummarizeLessonAsync(lessonId));

    /// <summary>Asks a question about a course.</summary>
    /// <param name="courseId">The course identifier.</param>
    /// <param name="question">The question to submit.</param>
    /// <returns>A JSON response containing the answer result.</returns>
    [HttpPost, Authorize]
    public async Task<IActionResult> Ask(int courseId, string question) => Reply(await api.AskCourseAsync(courseId, question));

    /// <summary>Submits a support question without requiring authentication.</summary>
    /// <param name="question">The support question to submit.</param>
    /// <returns>A JSON response containing the support result.</returns>
    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Support(string question) => Reply(await api.SupportAskAsync(question));

    /// <summary>Returns how many AI requests the current user has used today.</summary>
    /// <returns>A JSON response containing the usage.</returns>
    [HttpGet, Authorize]
    public async Task<IActionResult> Usage() => Reply(await api.AiUsageAsync());

    private IActionResult Reply<T>(ApiResult<T> r) => Json(new { ok = r.Ok, data = r.Data, error = r.Error });
}
