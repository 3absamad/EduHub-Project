namespace EduHub.Application.Abstractions;

/// <summary>
/// Provides private blob storage operations for lesson video files.
/// </summary>
public interface IBlobStorage
{
    /// <summary>
    /// Uploads a video stream to the configured private container.
    /// </summary>
    Task UploadAsync(string blobName, Stream content, string contentType, CancellationToken ct = default);
    /// <summary>
    /// Deletes a blob when it exists.
    /// </summary>
    Task DeleteIfExistsAsync(string blobName, CancellationToken ct = default);
    /// <summary>
    /// Creates a short-lived, read-only URL for an existing blob.
    /// </summary>
    Task<string?> GetReadUriAsync(string blobName, TimeSpan lifetime, CancellationToken ct = default);
}
