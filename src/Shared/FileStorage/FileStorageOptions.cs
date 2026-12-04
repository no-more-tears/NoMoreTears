namespace NoMoreTears.Shared.FileStorage;

public sealed class FileStorageOptions
{
    public const string SectionName = "FileStorageSettings";

    public string Endpoint { get; set; } = "localhost:9000";

    public string AccessKey { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    public bool UseSsl { get; set; }

    /// <summary>
    ///     Largest object that <c>DownloadFileAsync</c> loads into memory; larger objects are rejected.
    /// </summary>
    public long MaxInMemoryDownloadSizeInBytes { get; set; } = 64L * 1024 * 1024;

    /// <summary>
    ///     Objects up to this size are kept in memory by <c>OpenReadAsync</c>; larger ones go to a temporary file.
    /// </summary>
    public long InMemoryReadThresholdInBytes { get; set; } = 1024 * 1024;
}
