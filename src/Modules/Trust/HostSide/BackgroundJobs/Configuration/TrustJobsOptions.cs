namespace NoMoreTears.Modules.Trust.HostSide.BackgroundJobs.Configuration;

/// <summary>
///     Schedule of the background jobs of the Trust module.
/// </summary>
public sealed class TrustJobsOptions
{
    public const string SectionName = "Trust:Jobs";

    /// <summary>
    ///     How often decided incidents are checked for a passed appeal window.
    /// </summary>
    public TimeSpan IncidentInterval { get; set; } = TimeSpan.FromMinutes(1);

    /// <summary>
    ///     How often temporary measures are checked for a passed human review period or their end.
    /// </summary>
    public TimeSpan MeasureInterval { get; set; } = TimeSpan.FromMinutes(1);

    /// <summary>
    ///     How often reputations older than a day are recalculated.
    /// </summary>
    public TimeSpan ReputationInterval { get; set; } = TimeSpan.FromHours(1);

    /// <summary>
    ///     How often uploaded evidence files that were never attached are deleted.
    /// </summary>
    public TimeSpan UploadCleanupInterval { get; set; } = TimeSpan.FromHours(1);

    /// <summary>
    ///     Items processed in one transaction; a run repeats batches until fewer are due.
    /// </summary>
    public int BatchSize { get; set; } = 100;
}