using EduHub.Web.Models;
using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

[Authorize(Roles = "Student")]
public class EnrollmentsController(ApiClient api) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Mine()
    {
        var enrollmentsTask = api.MyEnrollmentsAsync();
        var paymentsTask = api.MyPaymentsAsync();
        await Task.WhenAll(enrollmentsTask, paymentsTask);

        return View(new MyEnrollmentsViewModel
        {
            Enrollments = enrollmentsTask.Result,
            Payments = paymentsTask.Result
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnrollFree(int courseId)
    {
        var res = await api.EnrollFreeAsync(courseId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? "You are now enrolled in this course!"
            : res.Error ?? "Could not enroll in this course.";
        return RedirectToAction("Details", "Courses", new { id = courseId });
    }
}
