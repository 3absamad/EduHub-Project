using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

public class CoursesController(ApiClient api) : Controller
{
    public async Task<IActionResult> Index() => View(await api.CoursesAsync());     

    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> Mine() => View(await api.MyCoursesAsync());  
}