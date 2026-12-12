using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using EduHub.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace EduHub.Infrastructure.Services.P2;

/// <summary>
/// Stores lesson videos in a private Azure Blob Storage container.
/// </summary>
public sealed class AzureBlobStorage : IBlobStorage
{
    // Keep the emulator-compatible API version explicit. Newer Azure SDK versions
    // can otherwise send an API version that the installed Azurite does not know.
    private static readonly BlobClientOptions ClientOptions =
        new(BlobClientOptions.ServiceVersion.V2021_12_02);

    // Created on first use, NOT in the constructor: this service is injected into course endpoints too,
    // so connecting eagerly made GET /api/courses fail whenever Azurite / Azure was not running.
    private readonly Lazy<BlobContainerClient> _lazyContainer;
    private BlobContainerClient _container => _lazyContainer.Value;

    /// <summary>
    /// Prepares the configured private blob container (connects on first video operation).
    /// </summary>
    public AzureBlobStorage(IOptions<BlobOptions> options)
    {
        var connectionString = options.Value.ConnectionString;
        var containerName = options.Value.Container;
        _lazyContainer = new Lazy<BlobContainerClient>(() =>
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException(
                    "Azure Blob Storage connection string is not configured (Azure:Blob:ConnectionString).");
            var container = new BlobContainerClient(connectionString, containerName, ClientOptions);
            container.CreateIfNotExists(PublicAccessType.None);
            return container;
        }, LazyThreadSafetyMode.ExecutionAndPublication);
    }

    /// <summary>
    /// Uploads a blob and sets its content type.
    /// </summary>
    public async Task UploadAsync(string blobName, Stream content, string contentType, CancellationToken ct = default)
    {
        var blob = _container.GetBlobClient(blobName);
        await blob.UploadAsync(content, new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
        }, ct);
    }

    /// <summary>
    /// Deletes the named blob if it exists.
    /// </summary>
    public async Task DeleteIfExistsAsync(string blobName, CancellationToken ct = default) =>
        await _container.GetBlobClient(blobName).DeleteIfExistsAsync(cancellationToken: ct);

    /// <summary>
    /// Generates a temporary read-only SAS URL for an existing blob.
    /// </summary>
    public async Task<string?> GetReadUriAsync(string blobName, TimeSpan lifetime, CancellationToken ct = default)
    {
        var blob = _container.GetBlobClient(blobName);
        if (!(await blob.ExistsAsync(ct)).Value) return null;
        if (!blob.CanGenerateSasUri) throw new InvalidOperationException("Configure Azure Blob Storage with an account-key connection string to generate read-only SAS URLs.");
        return blob.GenerateSasUri(BlobSasPermissions.Read, DateTimeOffset.UtcNow.Add(lifetime)).ToString();
    }
}
