using EduHub.Web.Models;
using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

public sealed class CertificatesController(ApiClient api) : Controller
{
    [Authorize(Roles = "Student")]
    [HttpGet]
    public async Task<IActionResult> Index() =>
        View(new CertificatesIndexViewModel
        {
            Certificates = await api.MyCertificatesAsync()
        });

    [Authorize(Roles = "Student")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Evaluate(int courseId)
    {
        var res = await api.EvaluateCertificateAsync(courseId);
        if (!res.Ok)
        {
            TempData["Error"] = res.Error ?? "You are not eligible for a certificate yet.";
            return RedirectToAction("Course", "Learning", new { courseId });
        }

        TempData["Success"] = $"Certificate {res.Data!.CertificateNumber} issued for \"{res.Data.CourseTitle}\"!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Student")]
    [HttpGet]
    public async Task<IActionResult> Download(int id)
    {
        var res = await api.DownloadCertificatePdfAsync(id);
        if (!res.Ok || res.Bytes is null)
        {
            TempData["Error"] = res.Error ?? "Could not download certificate PDF.";
            return RedirectToAction(nameof(Index));
        }

        return File(res.Bytes, "application/pdf", res.FileName);
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Verify(string? code = null)
    {
        ApiResult<EduHub.Application.Dtos.CertificateDtos.CertificateVerificationResponse>? result = null;
        if (!string.IsNullOrWhiteSpace(code))
            result = await api.VerifyCertificateAsync(code);

        return View(new CertificateVerifyViewModel
        {
            Code = code?.Trim(),
            Result = result
        });
    }
}
