using EduHub.Application.Common;
using EduHub.Application.Dtos.CertificateDtos;

namespace EduHub.Application.Services;

/// <summary>Manages certificate retrieval, downloads, verification, and completion evaluation.</summary>
public interface ICertificateService
{
    /// <summary>Gets certificates belonging to the current user.</summary>
    Task<Result<IReadOnlyList<CertificateResponse>>> GetMineAsync(CancellationToken ct = default);
    /// <summary>Gets a certificate by identifier.</summary>
    Task<Result<CertificateResponse>> GetByIdAsync(int id, CancellationToken ct = default);
    /// <summary>Gets the download location for a certificate.</summary>
    /// <param name="id">The certificate identifier.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The result containing the download location or an error.</returns>
    Task<Result<string>> DownloadAsync(int id, CancellationToken ct = default);
    /// <summary>Verifies a certificate using its verification code.</summary>
    /// <param name="code">The verification code.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The result containing the verification status or an error.</returns>
    Task<Result<CertificateVerificationResponse>> VerifyAsync(string code, CancellationToken ct = default);
    /// <summary>Evaluates course completion and creates or returns a certificate.</summary>
    /// <param name="courseId">The course identifier.</param>
    /// <param name="ct">The cancellation token.</param>
    /// <returns>The result containing the certificate or an error.</returns>
    Task<Result<CertificateResponse>> EvaluateCompletionAsync(int courseId, CancellationToken ct = default);
}
