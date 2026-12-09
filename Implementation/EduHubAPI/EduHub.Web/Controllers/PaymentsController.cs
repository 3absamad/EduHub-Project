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
            return RedirectToAction("Details", "Courses", new { id = courseId });
        }

        if (result.Data!.EnrolledDirectly)
        {
            TempData["Success"] = "100% discount applied — you are now enrolled!";
            return RedirectToAction(nameof(Success));
        }

        if (!string.IsNullOrWhiteSpace(result.Data.CheckoutUrl))
            return Redirect(result.Data.CheckoutUrl);

        return RedirectToAction(nameof(Cancel));
    }

    [HttpPost]
    public async Task<IActionResult> ValidateCoupon(string code, int courseId)
    {
        if (string.IsNullOrWhiteSpace(code))
            return BadRequest(new { valid = false, reason = "Enter a coupon code." });

        var res = await api.ValidateCouponAsync(code, courseId);
        if (!res.Ok)
            return StatusCode(res.Status == 0 ? 503 : res.Status, new { valid = false, reason = res.Error });

        return Json(res.Data);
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
