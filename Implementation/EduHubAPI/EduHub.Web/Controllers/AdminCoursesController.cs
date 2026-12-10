using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

/// <summary>Handles administrator course approval and rejection actions.</summary>
/// <param name="api">The API client.</param>
[Authorize(Roles = "Admin")]
public class AdminCoursesController(ApiClient api) : Controller
{
    /// <summary>Displays courses awaiting administrator approval.</summary>
    [HttpGet]
    public async Task<IActionResult> Pending(int page = 1)
    {
        ViewData["Page"] = Math.Max(1, page);
        return View(await api.PendingCoursesAsync(Math.Max(1, page), 12));
    }

    /// <summary>Approves and publishes a pending course.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var res = await api.ApproveCourseAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? "Course approved and published!"
            : res.Error ?? "Could not approve course.";
        return RedirectToAction(nameof(Pending));
    }

    /// <summary>Rejects a pending course with feedback for the instructor.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string reason)
    {
        var res = await api.RejectCourseAsync(id, reason);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? "Course rejected and instructor notified."
            : res.Error ?? "Could not reject course.";
        return RedirectToAction(nameof(Pending));
    }
}
