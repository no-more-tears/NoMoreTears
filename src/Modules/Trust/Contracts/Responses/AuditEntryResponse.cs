namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Entry of the immutable audit trail (FR-TRS-09).
/// </summary>
public sealed record AuditEntryResponse(
    Guid Id,
    string Action,
    ActorResponse Actor,
    string? Details,
    DateTimeOffset OccurredAt);