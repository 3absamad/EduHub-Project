
using EduHub.Application.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EduHubAPI.Controllers
{
    /// <summary>
    /// Provides endpoints for managing and verifying certificates.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CertificatesController : ControllerBase
    {
        private readonly ICertificateService _certificateService;

        /// <summary>
        /// Initializes a new instance of the CertificatesController.
        /// </summary>
        public CertificatesController(ICertificateService certificateService)
        {
            _certificateService = certificateService;
        }

        /// <summary>
        /// Requests a certificate for a completed course.
        /// </summary>
        [Authorize]
        [HttpPost("{enrollmentId:int}/issue")]
        public async Task<IActionResult> IssueCertificate(
            int enrollmentId,
            CancellationToken ct)
        {
            try
            {
                var certificate = await _certificateService
                    .EvaluateCompletionAsync(enrollmentId, ct);

                return Ok(certificate);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(403, new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Gets all certificates belonging to the current student.
        /// </summary>
        [Authorize]
        [HttpGet("mine")]
        public async Task<IActionResult> GetMyCertificates(
            CancellationToken ct)
        {
            try
            {
                var certificates =
                    await _certificateService.GetMyCertificatesAsync(ct);

                return Ok(certificates);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Downloads a certificate PDF.
        /// </summary>
        [Authorize]
        [HttpGet("{id:int}/download")]
        public async Task<IActionResult> DownloadCertificate(
            int id,
            CancellationToken ct)
        {
            try
            {
                var pdf = await _certificateService
                    .DownloadCertificateAsync(id, ct);

                return File(
                    pdf,
                    "application/pdf",
                    $"Certificate_{id}.pdf");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
        }

        /// <summary>
        /// Verifies a certificate using its unique code.
        /// </summary>
        [AllowAnonymous]
        [HttpGet("verify/{code}")]
        public async Task<IActionResult> VerifyCertificate(
            string code,
            CancellationToken ct)
        {
            var certificate = await _certificateService
                .VerifyCertificateAsync(code, ct);

            if (certificate == null)
            {
                return NotFound(new
                {
                    Message = "Certificate not found."
                });
            }

            return Ok(certificate);
        }
    }
}
