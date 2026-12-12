using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EduHub.Web.Controllers;

/// <summary>Displays analytics pages for instructors and administrators.</summary>
/// <param name="api">The API client.</param>
[Authorize]
public sealed class AnalyticsController(ApiClient api):Controller
{
    /// <summary>Displays analytics for an instructor.</summary>
    /// <param name="courseId">An optional course identifier.</param>
    /// <returns>The instructor analytics view.</returns>
    [Authorize(Roles="Instructor")] public async Task<IActionResult> Instructor(int? courseId){var r=await api.GetInstructorAnalyticsAsync(courseId);ViewBag.Error=r.Error;return View("Index",r.Data);}

    /// <summary>Displays platform analytics for an administrator.</summary>
    /// <returns>The administrator analytics view.</returns>
    [Authorize(Roles="Admin")] public async Task<IActionResult> Admin(){var r=await api.GetAdminAnalyticsAsync();ViewBag.Error=r.Error;return View("Index",r.Data);}
}
