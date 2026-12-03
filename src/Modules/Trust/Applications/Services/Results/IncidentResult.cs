using NoMoreTears.Modules.Trust.Contracts.Responses;

namespace NoMoreTears.Modules.Trust.Applications.Services.Results;

/// <summary>
///     Changed incident with its consequences: sanctions lifted by an overturned decision
///     and the master whose reputation changed because reviews were frozen or settled.
/// </summary>
public sealed record IncidentResult(
    IncidentResponse Incident,
    IReadOnlyList<SanctionResponse> LiftedSanctions,
    Guid? ReputationMasterId);