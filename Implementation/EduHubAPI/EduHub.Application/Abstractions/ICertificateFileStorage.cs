
namespace EduHub.Application.Abstractions
{
    /// <summary>
    /// Stores and retrieves certificate PDF files.
    /// </summary>
    public interface ICertificateFileStorage
    {
        /// <summary>Saves certificate content to storage.</summary>
        /// <param name="fileName">The storage file name.</param>
        /// <param name="fileContent">The PDF content to save.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The stored file location or identifier.</returns>
        Task<string> SaveAsync(
            string fileName,
            byte[] fileContent,
            CancellationToken ct = default);

        /// <summary>Loads certificate content from storage.</summary>
        /// <param name="fileName">The storage file name.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The stored certificate content.</returns>
        Task<byte[]> GetAsync(
            string fileName,
            CancellationToken ct = default);
    }
}
