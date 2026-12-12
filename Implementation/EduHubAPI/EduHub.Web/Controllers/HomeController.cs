using EduHub.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EduHub.Web.Controllers
{
    /// <summary>Handles public home pages.</summary>
    public class HomeController(EduHub.Web.Services.ApiClient api) : Controller
    {
        /// <summary>Displays the home page with a few featured courses.</summary>
        public async Task<IActionResult> Index()
        {
            // Home must still load when the API is down, so a failure just hides the section.
            var res = await api.CoursesAsync();
            var featured = res.Ok && res.Data is not null
                ? res.Data.Items.OrderByDescending(c => c.AverageRating).ThenByDescending(c => c.Id).Take(3).ToList()
                : new List<EduHub.Web.Services.Course>();
            return View(featured);
        }

        /// <summary>Displays the privacy page.</summary>
        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>Displays the application error page.</summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        /// <summary>Displays the server error page.</summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult ServerError()
        {
            Response.StatusCode = 500;
            return View("InternalServerError");
        }
        
        /// <summary>Displays a page for a specific HTTP status code.</summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult StatusCodePage(int code)
        {
            Response.StatusCode = code;

            return code switch
            {
                404 => View("NotFound"),
                500 => View("InternalServerError"),
                _ => View("Error", new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
                })
            };
        }
    }
}
