
using EduHub.Application.Auth;
using EduHub.Web.Models;
using EduHub.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthApiClient _authApiClient;

        public AccountController(AuthApiClient authApiClient)
        {
            _authApiClient = authApiClient;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel model,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var request = new LoginRequest
            {
                Email = model.Email,
                Password = model.Password
            };

            try
            {
                var result = await _authApiClient.LoginAsync(request, ct);

                if (result == null)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Invalid email or password.");

                    return View(model);
                }

                HttpContext.Session.SetString("AccessToken", result.Token);
                HttpContext.Session.SetString(
                    "UserRoles",
                    string.Join(",", result.Roles));

                return RedirectToAction("Index", "Home");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Cannot connect to the API.");

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
