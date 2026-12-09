using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

/// <summary>Displays course pages in the web application.</summary>
/// <param name="api">The API client.</param>
public class CoursesController(ApiClient api) : Controller
{
    /// <summary>Displays the course catalog.</summary>
    public async Task<IActionResult> Index() => View(await api.CoursesAsync());     

    /// <summary>Displays courses owned by the current instructor.</summary>
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> Mine() => View(await api.MyCoursesAsync());  
}
