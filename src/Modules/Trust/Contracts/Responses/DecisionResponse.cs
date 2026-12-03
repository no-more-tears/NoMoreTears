namespace NoMoreTears.Modules.Trust.Contracts.Responses;

/// <summary>
///     Arbitration decision.
/// </summary>
public sealed record DecisionResponse(
    Guid ArbiterId,
    string Outcome,
    string Justification,
    DateTimeOffset DecidedAt);