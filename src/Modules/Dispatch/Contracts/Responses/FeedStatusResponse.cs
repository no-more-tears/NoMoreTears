namespace NoMoreTears.Modules.Dispatch.Contracts.Responses;

/// <summary>
///     Whether the master gets requests now and what stops it. <see cref="IsReceivingRequests"/> reflects Masters
///     (verified categories, availability, working hours, suspension); <see cref="CanTakeOn"/> reflects Dispatch
///     (active requests limit, cooldown, throttle, step-up verification).
/// </summary>
public sealed record FeedStatusResponse(
    bool IsReceivingRequests,
    bool CanTakeOn,
    int ActiveRequests,
    int ActiveRequestsLimit,
    DateTimeOffset? CooldownUntil,
    DateTimeOffset? NextAcceptanceAllowedAt,
    bool IsStepUpRequired,
    bool IsExcludedFromWaveOne,
    bool IsRestricted);