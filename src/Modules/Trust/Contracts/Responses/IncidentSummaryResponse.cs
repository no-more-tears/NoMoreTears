namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Short incident for lists.
/// </summary>
public sealed record IncidentSummaryResponse(
    Guid Id,
    string Kind,
    Guid? RequestId,
    PartyResponse Subject,
    PartyResponse? Complainant,
    string Priority,
    string Status,
    DateTimeOffset OpenedAt,
    DateTimeOffset DecisionDue,
    bool IsFirstReactionOverdue,
    bool IsDecisionOverdue,
    string? FinalOutcome);