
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

        public LocalCertificateFileStorage(IWebHostEnvironment environment)
        {
            _storagePath = Path.Combine(
                environment.ContentRootPath,
                "Certificates");

            Directory.CreateDirectory(_storagePath);
        }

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
