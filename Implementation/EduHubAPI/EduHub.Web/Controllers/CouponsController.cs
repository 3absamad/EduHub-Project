using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

/// <summary>Handles administrator coupon management actions.</summary>
/// <param name="api">The API client.</param>
[Authorize(Roles = "Admin")]
public class CouponsController(ApiClient api) : Controller
{
    /// <summary>Displays the paginated list of promotional coupons.</summary>
    [HttpGet]
    public async Task<IActionResult> Index(int page = 1)
    {
        ViewData["Page"] = Math.Max(1, page);
        return View(await api.CouponsAsync(Math.Max(1, page), 20));
    }

    /// <summary>Creates a new promotional coupon.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string code, int discountType, decimal value, DateTime? expiresAt, int? maxUses, int? courseId)
    {
        var res = await api.CreateCouponAsync(code, discountType, value, expiresAt, maxUses, courseId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? $"Coupon {res.Data!.Code} created."
            : res.Error ?? "Could not create coupon.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Toggles a coupon's active state.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id, int discountType, decimal value, DateTime? expiresAt, int? maxUses, bool isActive, int? courseId)
    {
        var res = await api.UpdateCouponAsync(id, discountType, value, expiresAt, maxUses, !isActive, courseId);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? "Coupon status updated."
            : res.Error ?? "Could not update coupon.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Deactivates a coupon.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await api.DeleteCouponAsync(id);
        TempData[res.Ok ? "Success" : "Error"] = res.Ok
            ? "Coupon deactivated."
            : res.Error ?? "Could not deactivate coupon.";
        return RedirectToAction(nameof(Index));
    }
}
