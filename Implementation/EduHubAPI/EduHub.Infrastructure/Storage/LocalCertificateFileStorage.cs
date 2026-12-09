
using EduHub.Application.Abstractions;
using Microsoft.AspNetCore.Hosting;

namespace EduHub.Infrastructure.Storage
{
    /// <summary>
    /// Stores certificate PDF files locally.
    /// </summary>
    public class LocalCertificateFileStorage : ICertificateFileStorage
    {
        private readonly string _storagePath;

        /// <summary>Initializes local certificate storage under the application content root.</summary>
        /// <param name="environment">The hosting environment.</param>
        public LocalCertificateFileStorage(IWebHostEnvironment environment)
        {
            _storagePath = Path.Combine(
                environment.ContentRootPath,
                "Certificates");

            Directory.CreateDirectory(_storagePath);
        }

        /// <summary>Saves certificate bytes to local storage.</summary>
        /// <param name="fileName">The requested file name.</param>
        /// <param name="fileContent">The certificate file content.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The safe stored file name.</returns>
        public async Task<string> SaveAsync(
            string fileName,
            byte[] fileContent,
            CancellationToken ct = default)
        {
            var safeFileName = Path.GetFileName(fileName);
            var filePath = Path.Combine(_storagePath, safeFileName);

            await File.WriteAllBytesAsync(filePath, fileContent, ct);

            return safeFileName;
        }

        /// <summary>Loads certificate bytes from local storage.</summary>
        /// <param name="fileName">The stored file name.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The certificate file content.</returns>
        public async Task<byte[]> GetAsync(
            string fileName,
            CancellationToken ct = default)
        {
            var safeFileName = Path.GetFileName(fileName);
            var filePath = Path.Combine(_storagePath, safeFileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException("Certificate file not found.");

            return await File.ReadAllBytesAsync(filePath, ct);
        }
    }
}
