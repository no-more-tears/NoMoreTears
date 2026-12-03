namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Temporary measure of an automatic rule (section 4.2).
/// </summary>
public sealed record MeasureResponse(
    Guid Id,
    string Rule,
    string ReasonCode,
    PartyResponse Subject,
    Guid? RequestId,
    Guid? IncidentId,
    string Explanation,
    IReadOnlyList<MeasureEffectResponse> Effects,
    DateTimeOffset StartsAt,
    DateTimeOffset? ExpiresAt,
    DateTimeOffset ReviewDue,
    bool IsReviewOverdue,
    string Status,
    bool IsActive,
    ContestResponse? Contest,
    ActorResponse? Reviewer,
    string? ReviewJustification,
    DateTimeOffset? EndedAt,
    IReadOnlyList<AuditEntryResponse> AuditTrail);