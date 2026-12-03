namespace NoMoreTears.Modules.Dispatch.HostSide.BackgroundJobs.Configuration;

/// <summary>
///     Schedule of the background jobs of the Dispatch module.
/// </summary>
public sealed class DispatchJobsOptions
{
    public const string SectionName = "Dispatch:Jobs";

    /// <summary>
    ///     How often open distributions are checked for a passed wave window; it bounds the delay of the next wave.
    /// </summary>
    public TimeSpan WaveInterval { get; set; } = TimeSpan.FromSeconds(15);

    /// <summary>
    ///     Distributions processed in one transaction; a run repeats batches until fewer are due.
    /// </summary>
    public int BatchSize { get; set; } = 100;
}