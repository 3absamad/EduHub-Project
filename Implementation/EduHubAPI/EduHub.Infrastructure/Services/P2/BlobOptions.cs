namespace EduHub.Infrastructure.Services.P2;
/// <summary>
/// Contains Azure Blob Storage settings used by the video service.
/// </summary>
public sealed class BlobOptions
{
    /// <summary>
    /// Gets the configuration section name for blob storage settings.
    /// </summary>
    public const string SectionName = "Azure:Blob";
    /// <summary>Gets or sets the Azure Storage connection string.</summary>
    public string ConnectionString { get; set; } = string.Empty;
    /// <summary>Gets or sets the private blob container name.</summary>
    public string Container { get; set; } = "course-videos";
    /// <summary>Gets or sets the lifetime, in minutes, of generated read-only SAS URLs.</summary>
    public int SasMinutes { get; set; } = 15;
    /// <summary>Gets or sets the maximum accepted video size in megabytes.</summary>
    public long MaxVideoSizeMb { get; set; } = 500;
}
