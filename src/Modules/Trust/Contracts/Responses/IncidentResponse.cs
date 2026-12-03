namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Incident with evidence, decision, appeal and audit trail.
/// </summary>
public sealed record IncidentResponse(
    Guid Id,
    string Kind,
    Guid? RequestId,
    PartyResponse Subject,
    PartyResponse? Complainant,
    string Priority,
    string Summary,
    string Status,
    DateTimeOffset OpenedAt,
    DateTimeOffset EvidenceDeadline,
    DateTimeOffset FirstReactionDue,
    DateTimeOffset DecisionDue,
    bool IsFirstReactionOverdue,
    bool IsDecisionOverdue,
    Guid? ArbiterId,
    DateTimeOffset? TakenIntoReviewAt,
    DecisionResponse? Decision,
    DateTimeOffset? AppealDeadline,
    AppealResponse? Appeal,
    AppealDecisionResponse? AppealDecision,
    string? FinalOutcome,
    DateTimeOffset? ClosedAt,
    IReadOnlyList<EvidenceResponse> Evidence,
    IReadOnlyList<AuditEntryResponse> AuditTrail);