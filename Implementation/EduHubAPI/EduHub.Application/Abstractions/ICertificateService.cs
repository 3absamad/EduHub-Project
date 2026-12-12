
using EduHub.Application.Common.DTOs;

namespace EduHub.Application.Abstractions
{
    /// <summary>
    /// Manages student course completion certificates.
    /// </summary>
    public interface ICertificateService
    {
        /// <summary>Gets certificates belonging to the current user.</summary>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The current user's certificates.</returns>
        Task<IReadOnlyList<CertificateDto>> GetMyCertificatesAsync(
            CancellationToken ct = default);

        /// <summary>Downloads a certificate PDF.</summary>
        /// <param name="certificateId">The certificate identifier.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The certificate PDF bytes.</returns>
        Task<byte[]> DownloadCertificateAsync(
            int certificateId,
            CancellationToken ct = default);

        /// <summary>Verifies a certificate using its public certificate number.</summary>
        /// <param name="certificateNumber">The certificate verification number.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The verified certificate, or <see langword="null"/> when it is not found.</returns>
        Task<CertificateDto?> VerifyCertificateAsync(
            string certificateNumber,
            CancellationToken ct = default);

        /// <summary>Evaluates whether an enrollment has earned a certificate.</summary>
        /// <param name="enrollmentId">The enrollment identifier.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The resulting certificate information.</returns>
        Task<CertificateDto> EvaluateCompletionAsync(
            int enrollmentId,
            CancellationToken ct = default);
    }
}
