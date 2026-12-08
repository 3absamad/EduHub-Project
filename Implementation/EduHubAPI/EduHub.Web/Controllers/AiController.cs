using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

public class AiController(ApiClient api) : Controller
{
    [HttpPost, Authorize]
    public async Task<IActionResult> Summary(int lessonId) => Reply(await api.SummarizeLessonAsync(lessonId));

    [HttpPost, Authorize]
    public async Task<IActionResult> Ask(int courseId, string question) => Reply(await api.AskCourseAsync(courseId, question));

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Support(string question) => Reply(await api.SupportAskAsync(question));

    private IActionResult Reply<T>(ApiResult<T> r) => Json(new { ok = r.Ok, data = r.Data, error = r.Error });
}