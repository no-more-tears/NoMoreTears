namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Decision on the appeal.
/// </summary>
public sealed record AppealDecisionResponse(
    Guid AdministratorId,
    string Outcome,
    string Justification,
    DateTimeOffset DecidedAt);