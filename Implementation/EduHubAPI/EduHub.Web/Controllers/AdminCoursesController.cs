using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminCoursesController(ApiClient api) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Pending(int page = 1)
    {
        ViewData["Page"] = Math.Max(1, page);
        return View(await api.PendingCoursesAsync(Math.Max(1, page), 12));
    }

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
