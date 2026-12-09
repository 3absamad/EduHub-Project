
namespace EduHub.Application.Abstractions
{
    /// <summary>
    /// Stores and retrieves certificate PDF files.
    /// </summary>
    public interface ICertificateFileStorage
    {
        Task<string> SaveAsync(
            string fileName,
            byte[] fileContent,
            CancellationToken ct = default);

        Task<byte[]> GetAsync(
            string fileName,
            CancellationToken ct = default);
    }
}
