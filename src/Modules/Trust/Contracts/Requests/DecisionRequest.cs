namespace NoMoreTears.Modules.Trust.Contracts.Requests;

/// <summary>
///     Decision of an arbiter or an administrator with the mandatory justification.
/// </summary>
public sealed record DecisionRequest(
    string Outcome,
    string Justification);