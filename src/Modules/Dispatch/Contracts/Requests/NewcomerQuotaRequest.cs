namespace NoMoreTears.Modules.Dispatch.Contracts.Requests;

public sealed record NewcomerQuotaRequest(
    double Share,
    int CompletedRequestsThreshold);