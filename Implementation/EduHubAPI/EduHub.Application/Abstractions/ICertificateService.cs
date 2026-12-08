
using EduHub.Application.Common.DTOs;

namespace EduHub.Application.Abstractions
{
    /// <summary>
    /// Manages student course completion certificates.
    /// </summary>
    public interface ICertificateService
    {
        Task<IReadOnlyList<CertificateDto>> GetMyCertificatesAsync(
            CancellationToken ct = default);

        Task<byte[]> DownloadCertificateAsync(
            int certificateId,
            CancellationToken ct = default);

        Task<CertificateDto?> VerifyCertificateAsync(
            string certificateNumber,
            CancellationToken ct = default);

        Task<CertificateDto> EvaluateCompletionAsync(
            int enrollmentId,
            CancellationToken ct = default);
    }
}
