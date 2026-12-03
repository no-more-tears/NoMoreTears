namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

/// <summary>
///     One scoring factor: <see cref="Name"/> is <c>Reputation</c>, <c>Proximity</c>, <c>Reliability</c> or
///     <c>Fairness</c>; <see cref="Contribution"/> = <see cref="Weight"/> · <see cref="Value"/>.
/// </summary>
public sealed record ScoreFactorResponse(
    string Name,
    double Value,
    double Weight,
    double Contribution);