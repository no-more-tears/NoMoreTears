namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

public sealed record ScoringWeightsResponse(
    double Reputation,
    double Proximity,
    double Reliability,
    double Fairness);