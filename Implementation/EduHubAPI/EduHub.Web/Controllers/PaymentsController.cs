using EduHub.Web.Models;
using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

/// <summary>Handles Stripe checkout initiation, coupon validation, and return callbacks.</summary>
/// <param name="api">The API client.</param>
[Authorize(Roles = "Student")]
public class PaymentsController(ApiClient api) : Controller
{
    /// <summary>Initiates checkout for a paid course and redirects to Stripe or direct enrollment confirmation.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(int courseId, string? couponCode)
    {
        var origin = $"{Request.Scheme}://{Request.Host}";
        var successUrl = $"{origin}/Payments/Success?session_id={{CHECKOUT_SESSION_ID}}";
        var cancelUrl = $"{origin}/Payments/Cancel?courseId={courseId}";

        var result = await api.CheckoutAsync(courseId, couponCode, successUrl, cancelUrl);
        if (!result.Ok)
        {
            TempData["Error"] = result.Error ?? "Could not start checkout.";
            return RedirectToAction("Details", "Courses", new { id = courseId });
        }

        if (result.Data!.EnrolledDirectly)
        {
            TempData["Success"] = "100% discount applied — you are now enrolled!";
            return RedirectToAction(nameof(Success), new { courseId, direct = true });
        }

        if (!string.IsNullOrWhiteSpace(result.Data.CheckoutUrl))
            return Redirect(result.Data.CheckoutUrl);

        return RedirectToAction(nameof(Cancel), new { courseId });
    }

    /// <summary>Validates a coupon code for a course and returns the price breakdown as JSON.</summary>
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

    /// <summary>Confirms a Stripe Checkout Session upon return and displays enrollment status.</summary>
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Success(string? session_id = null, int? courseId = null, bool direct = false)
    {
        ApiResult<PaymentConfirmationItem>? confirmation = null;
        if (!string.IsNullOrWhiteSpace(session_id) &&
            User.Identity?.IsAuthenticated == true &&
            User.IsInRole("Student"))
        {
            confirmation = await api.ConfirmCheckoutAsync(session_id);
            courseId ??= confirmation.Data?.CourseId;
        }

        return View(new PaymentSuccessViewModel
        {
            SessionId = session_id,
            EnrolledDirectly = direct,
            CourseId = courseId,
            Confirmation = confirmation
        });
    }

    /// <summary>Displays the checkout cancellation page.</summary>
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Cancel(int? courseId = null)
    {
        ViewData["CourseId"] = courseId;
        return View();
    }
}
