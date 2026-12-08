using EduHub.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

public class AccountController(ApiClient api) : Controller
{
    private const string Scheme = CookieAuthenticationDefaults.AuthenticationScheme;

    [HttpGet]
    public IActionResult Login(string? returnUrl) { ViewBag.ReturnUrl = returnUrl; return View(); }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password, string? returnUrl)
    {
        var r = await api.LoginAsync(email, password);
        if (!r.Ok) { ViewBag.Error = r.Error; ViewBag.ReturnUrl = returnUrl; return View(); }

        await HttpContext.SignInAsync(Scheme, Session.Principal(r.Data!), Session.Props(r.Data!));
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Courses");
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(string firstName, string lastName, string email, string password, string role)
    {
        var r = await api.RegisterAsync(firstName, lastName, email, password, role);
        if (!r.Ok) { ViewBag.Error = r.Error; return View(); }

        await HttpContext.SignInAsync(Scheme, Session.Principal(r.Data!), Session.Props(r.Data!));
        return RedirectToAction("Index", "Courses");
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Logout()
    {
        if (await HttpContext.GetTokenAsync("refresh_token") is { } refresh)
            await api.LogoutAsync(refresh);               
        await HttpContext.SignOutAsync(Scheme);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => View();
}