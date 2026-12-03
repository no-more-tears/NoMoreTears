using NoMoreTears.Modules.Trust.Contracts.Responses;

namespace NoMoreTears.Modules.Trust.Applications.Services.Results;

/// <summary>
///     Consequences of a request event: incidents and temporary measures opened by the automatic rules.
/// </summary>
public sealed record SignalResult(
    IReadOnlyList<IncidentResponse> OpenedIncidents,
    IReadOnlyList<MeasureResponse> AppliedMeasures)
{
    public static SignalResult None { get; } = new([], []);
}