namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

/// <summary>
///     Score of a candidate with its explanation (FR-DSP-08):
///     <see cref="Total"/> = <see cref="WeightedSum"/> · (1 − <see cref="Penalty"/>) + <see cref="Bonus"/>.
/// </summary>
public sealed record ScoreResponse(
    double Total,
    double WeightedSum,
    double Penalty,
    double Bonus,
    IReadOnlyList<ScoreFactorResponse> Factors);