namespace NoMoreTears.Modules.Dispatch.Applications.Services.Results;

/// <summary>
///     Outcome of recording an acceptance made in Requests.
/// </summary>
/// <param name="IsAutomationSuspected">Whether automation was suspected by this acceptance for the first time.</param>
/// <param name="MedianReactionTimeInSeconds">Median of the latest reaction times, when enough are known.</param>
public sealed record AcceptanceRecord(
    Guid MasterId,
    Guid RequestId,
    bool IsAutomationSuspected,
    double? MedianReactionTimeInSeconds,
    int SampleSize,
    DateTimeOffset AcceptedAt);