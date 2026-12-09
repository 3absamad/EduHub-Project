using EduHub.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EduHub.Web.Controllers
{
    /// <summary>Handles public home pages.</summary>
    public class HomeController : Controller
    {
        /// <summary>Displays the home page.</summary>
        public IActionResult Index()
        {
            return View();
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
    }
}
