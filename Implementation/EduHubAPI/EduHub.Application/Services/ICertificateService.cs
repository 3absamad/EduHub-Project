using EduHub.Application.Common;
using EduHub.Application.Dtos.CertificateDtos;

namespace EduHub.Application.Services;

public interface ICertificateService
{
    Task<Result<IReadOnlyList<CertificateResponse>>> GetMineAsync(CancellationToken ct = default);
    Task<Result<CertificateResponse>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<string>> DownloadAsync(int id, CancellationToken ct = default);
    Task<Result<CertificateVerificationResponse>> VerifyAsync(string code, CancellationToken ct = default);
    Task<Result<CertificateResponse>> EvaluateCompletionAsync(int courseId, CancellationToken ct = default);
}
