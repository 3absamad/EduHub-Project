using EduHub.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

/// <summary>Handles web authentication and account access pages.</summary>
/// <param name="api">The API client.</param>
public class AccountController(ApiClient api) : Controller
{
    private const string Scheme = CookieAuthenticationDefaults.AuthenticationScheme;

    /// <summary>Displays the login page.</summary>
    [HttpGet]
    public IActionResult Login(string? returnUrl) { ViewBag.ReturnUrl = returnUrl; return View(); }

    /// <summary>Authenticates the submitted credentials.</summary>
    [HttpPost]
    public async Task<IActionResult> Login(string email, string password, string? returnUrl)
    {
        var r = await api.LoginAsync(email, password);
        if (!r.Ok) { ViewBag.Error = r.Error; ViewBag.ReturnUrl = returnUrl; return View(); }

        await HttpContext.SignInAsync(Scheme, Session.Principal(r.Data!), Session.Props(r.Data!));
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Courses");
    }

    /// <summary>Completes Google sign-in: receives the Google credential from the browser and signs the user in.</summary>
    [HttpPost]
    public async Task<IActionResult> GoogleLogin(string credential, string? returnUrl)
    {
        var r = await api.GoogleLoginAsync(credential);
        if (!r.Ok) return Json(new { ok = false, error = r.Error ?? "Google sign-in failed." });

        await HttpContext.SignInAsync(Scheme, Session.Principal(r.Data!), Session.Props(r.Data!));
        var target = Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Action("Index", "Courses");
        return Json(new { ok = true, redirect = target });
    }

    /// <summary>Displays the registration page.</summary>
    [HttpGet]
    public IActionResult Register() => View();

    /// <summary>Registers a new account.</summary>
    [HttpPost]
    public async Task<IActionResult> Register(string firstName, string lastName, string email, string password, string role)
    {
        var r = await api.RegisterAsync(firstName, lastName, email, password, role);
        if (!r.Ok) { ViewBag.Error = r.Error; return View(); }

        await HttpContext.SignInAsync(Scheme, Session.Principal(r.Data!), Session.Props(r.Data!));
        return RedirectToAction("Index", "Courses");
    }

    /// <summary>Signs out the current user.</summary>
    [HttpPost, Authorize]
    public async Task<IActionResult> Logout()
    {
        if (await HttpContext.GetTokenAsync("refresh_token") is { } refresh)
            await api.LogoutAsync(refresh);
        await HttpContext.SignOutAsync(Scheme);
        return RedirectToAction("Index", "Home");
    }

    /// <summary>Displays the access-denied page.</summary>
    public IActionResult AccessDenied() => View();
}
