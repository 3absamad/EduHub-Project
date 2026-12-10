using EduHub.Web.Models;
using EduHub.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Web.Controllers;

/// <summary>Handles student certificate listing, issuance evaluation, PDF download, and public verification.</summary>
/// <param name="api">The API client.</param>
public sealed class CertificatesController(ApiClient api) : Controller
{
    /// <summary>Displays all certificates earned by the current student.</summary>
    [Authorize(Roles = "Student")]
    [HttpGet]
    public async Task<IActionResult> Index() =>
        View(new CertificatesIndexViewModel
        {
            Certificates = await api.MyCertificatesAsync()
        });

    /// <summary>Evaluates course completion and issues a certificate if all requirements are met.</summary>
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

    /// <summary>Downloads a certificate PDF file for the current student.</summary>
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

    /// <summary>Displays the public certificate verification page and checks a verification code if provided.</summary>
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
