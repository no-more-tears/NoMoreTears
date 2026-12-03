namespace NoMoreTears.Modules.Trust.HostSide.Endpoints;

/// <summary>
///     Size limits of uploads.
/// </summary>
public static class UploadLimits
{
    /// <summary>
    ///     Request with one evidence file of at most 25 MiB and the multipart overhead.
    /// </summary>
    public const long EvidenceRequestSizeInBytes = 26L * 1024 * 1024;
}