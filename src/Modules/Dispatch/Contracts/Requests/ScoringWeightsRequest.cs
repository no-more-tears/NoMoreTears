namespace NoMoreTears.Modules.Dispatch.Contracts.Requests;

public sealed record ScoringWeightsRequest(
    double Reputation,
    double Proximity,
    double Reliability,
    double Fairness);