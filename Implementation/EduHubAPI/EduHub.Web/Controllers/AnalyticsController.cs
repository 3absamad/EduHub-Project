using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EduHub.Web.Controllers;
[Authorize]
public sealed class AnalyticsController(ApiClient api):Controller
{
    [Authorize(Roles="Instructor")] public async Task<IActionResult> Instructor(int? courseId){var r=await api.GetInstructorAnalyticsAsync(courseId);ViewBag.Error=r.Error;return View("Index",r.Data);}
    [Authorize(Roles="Admin")] public async Task<IActionResult> Admin(){var r=await api.GetAdminAnalyticsAsync();ViewBag.Error=r.Error;return View("Index",r.Data);}
}
