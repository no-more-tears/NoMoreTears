namespace NoMoreTears.Modules.Dispatch.Domain;

/// <summary>
///     Fixed rules of the Dispatch bounded context.
///     Configurable parameters live in <see cref="Aggregates.DispatchPolicy"/>.
/// </summary>
public static class DispatchRules
{
    /// <summary>
    ///     Number of latest acceptances used to detect automation.
    /// </summary>
    public const int AutomationSampleSize = 5;

    /// <summary>
    ///     Default bonus added to the score of wave 1 candidates of a republished request.
    /// </summary>
    public const double DefaultRepublicationBonus = 0.10;

    /// <summary>
    ///     Default share by which the score of a restricted master is lowered.
    /// </summary>
    public const double DefaultRestrictionPenalty = 0.20;

    /// <summary>
    ///     Completion rate of a master without finished requests over the reliability period (Rel(m) of a newcomer).
    /// </summary>
    public const double NeutralCompletionRate = 0.80;

    /// <summary>
    ///     Tolerance used when comparing configured shares and weights.
    /// </summary>
    public const double Tolerance = 1e-9;

    /// <summary>
    ///     Minimum number of distinct vertices of a polygon service area.
    /// </summary>
    public const int MinPolygonVertices = 3;

    /// <summary>
    ///     Median reaction time below which acceptances are treated as automated.
    /// </summary>
    public static readonly TimeSpan AutomationReactionThreshold = TimeSpan.FromSeconds(2);

    /// <summary>
    ///     Period of the completion and no-show rates (Rel(m)).
    /// </summary>
    public static readonly TimeSpan ReliabilityPeriod = TimeSpan.FromDays(90);

    /// <summary>
    ///     Period of accepted requests used for fair load (Fair(m)).
    /// </summary>
    public static readonly TimeSpan FairnessPeriod = TimeSpan.FromDays(7);

    /// <summary>
    ///     How often a client should refresh the feed at most (FR-DSP-09).
    /// </summary>
    public static readonly TimeSpan FeedRefreshInterval = TimeSpan.FromSeconds(30);
}