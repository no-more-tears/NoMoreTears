namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

/// <summary>
///     Master as seen by Dispatch: feed status, scoring indicators, load and measures.
/// </summary>
public sealed record MasterDispatchResponse(
    Guid MasterId,
    FeedStatusResponse Status,
    PerformanceResponse Performance,
    IReadOnlyList<Guid> CategoryIds,
    bool IsAvailable,
    DateTimeOffset? SuspendedUntil,
    IReadOnlyList<ActiveAssignmentResponse> ActiveAssignments,
    IReadOnlyList<MeasureResponse> Measures,
    double? MedianReactionTimeInSeconds,
    DateTimeOffset? AutomationSuspectedAt,
    DateTimeOffset? AccessSnapshotAt,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? LastUpdatedAt);