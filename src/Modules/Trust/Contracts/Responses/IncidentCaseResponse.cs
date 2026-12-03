namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Incident for an arbiter with all active measures and sanctions of the subject.
/// </summary>
public sealed record IncidentCaseResponse(
    IncidentResponse Incident,
    IReadOnlyList<MeasureResponse> ActiveMeasures,
    IReadOnlyList<SanctionResponse> Sanctions);