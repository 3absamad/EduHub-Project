using EduHub.Application.Services;
using EduHubAPI.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers;

/// <summary>Endpoints for retrieving, evaluating, downloading, and verifying certificates.</summary>
/// <param name="certificateService">The certificate service.</param>
[ApiController]
[Route("api/certificates")]
[Authorize]
public class CertificatesController(ICertificateService certificateService) : ControllerBase
{
    /// <summary>Gets certificates belonging to the current student.</summary>
    [HttpGet("mine")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetMine(CancellationToken ct) { var result = await certificateService.GetMineAsync(ct); return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); }

    /// <summary>Evaluates completion and creates or returns a certificate.</summary>
    [HttpPost("courses/{courseId}/evaluate")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Evaluate(int courseId, CancellationToken ct) { var result = await certificateService.EvaluateCompletionAsync(courseId, ct); return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); }

    /// <summary>Gets a certificate by identifier.</summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Get(int id, CancellationToken ct) { var result = await certificateService.GetByIdAsync(id, ct); return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); }

    /// <summary>Downloads a certificate PDF.</summary>
    [HttpGet("{id:int}/download")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> Download(int id, CancellationToken ct) { var result = await certificateService.DownloadAsync(id, ct); return result.IsSuccess ? PhysicalFile(result.Value!, "application/pdf", Path.GetFileName(result.Value)) : result.ToProblem(); }

    /// <summary>Verifies a certificate by its public code.</summary>
    [HttpGet("verify/{code}")]
    [AllowAnonymous]
    public async Task<IActionResult> Verify(string code, CancellationToken ct) { var result = await certificateService.VerifyAsync(code, ct); return result.IsSuccess ? Ok(result.Value) : result.ToProblem(); }
}
