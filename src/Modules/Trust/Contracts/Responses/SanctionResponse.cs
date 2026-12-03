namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Sanction of the ladder (section 4.3).
/// </summary>
public sealed record SanctionResponse(
    Guid Id,
    Guid IncidentId,
    PartyResponse Subject,
    int Step,
    int LadderStep,
    bool IsStepSkipped,
    string Kind,
    string Justification,
    Guid ArbiterId,
    DateTimeOffset ImposedAt,
    DateTimeOffset? ExpiresAt,
    DateTimeOffset? LiftedAt,
    bool IsActive,
    IReadOnlyList<AuditEntryResponse> AuditTrail);