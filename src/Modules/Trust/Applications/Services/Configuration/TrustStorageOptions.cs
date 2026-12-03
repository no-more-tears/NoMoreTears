namespace NoMoreTears.Modules.Trust.Applications.Services.Configuration;

/// <summary>
///     Bucket of the object storage used by the Trust module.
/// </summary>
public sealed class TrustStorageOptions
{
    public const string SectionName = "Storage";

    /// <summary>
    ///     Private bucket of evidence files.
    /// </summary>
    public string EvidenceBucket { get; set; } = "trust-evidence";
}