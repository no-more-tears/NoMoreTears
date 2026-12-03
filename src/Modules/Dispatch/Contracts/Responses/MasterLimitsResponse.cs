namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

public sealed record MasterLimitsResponse(
    int ActiveRequestsLimit,
    int CooldownAfterRefusalInMinutes,
    int AcceptanceAttemptsPerMinute,
    int ThrottledAcceptanceIntervalInMinutes);