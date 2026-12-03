namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

public sealed record PerformanceResponse(
    double Reputation,
    double CompletionRate,
    double NoShowRate,
    double Reliability,
    int CompletedRequests,
    int AcceptedLastWeek);