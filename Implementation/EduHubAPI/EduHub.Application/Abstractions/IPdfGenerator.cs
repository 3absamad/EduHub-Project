
namespace EduHub.Application.Abstractions
{
    /// <summary>
    /// Generates PDF certificate files.
    /// </summary>
    public interface IPdfGenerator
    {
        Task<byte[]> GenerateCertificateAsync(
            string studentName,
            string courseTitle,
            DateTime issueDate,
            string certificateNumber,
            CancellationToken ct = default);
    }
}
