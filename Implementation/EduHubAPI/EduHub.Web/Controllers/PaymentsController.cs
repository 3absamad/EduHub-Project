using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

[Authorize(Roles = "Student")]
public class PaymentsController(ApiClient api) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(int courseId, string? couponCode)
    {
        var result = await api.CheckoutAsync(courseId, couponCode);
        if (!result.Ok)
        {
            TempData["Error"] = result.Error ?? "Could not start checkout.";
            return RedirectToAction("Index", "Courses");
        }

        if (result.Data!.EnrolledDirectly)
            return RedirectToAction(nameof(Success));

        if (!string.IsNullOrWhiteSpace(result.Data.CheckoutUrl))
            return Redirect(result.Data.CheckoutUrl);

        return RedirectToAction(nameof(Cancel));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Success(string? session_id = null)
    {
        ViewData["SessionId"] = session_id;
        return View();
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Cancel() => View();
}
