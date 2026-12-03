namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

public sealed record NewcomerQuotaResponse(
    double Share,
    int CompletedRequestsThreshold);