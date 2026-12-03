namespace NoMoreTears.Modules.Dispatch.Contracts.Requests;

public sealed record MasterLimitsRequest(
    int ActiveRequestsLimit,
    int CooldownAfterRefusalInMinutes,
    int AcceptanceAttemptsPerMinute,
    int ThrottledAcceptanceIntervalInMinutes);