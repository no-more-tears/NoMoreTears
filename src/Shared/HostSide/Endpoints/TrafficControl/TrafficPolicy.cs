namespace NoMoreTears.Shared.HostSide.Endpoints.TrafficControl;

/// <summary>
///     Kind of a traffic policy of an endpoint.
/// </summary>
public enum TrafficPolicyKind
{
    /// <summary>
    ///     Sliding window rate limit.
    /// </summary>
    RateLimit,

    /// <summary>
    ///     Token bucket throttle.
    /// </summary>
    Throttle
}

/// <summary>
///     Endpoint metadata that describes one rate limit or throttle applied to the endpoint.
///     The policies of an endpoint are checked in the order they were added (route group first).
/// </summary>
/// <remarks>
///     A policy without parameters uses the global options and the client budget shared by all endpoints
///     (<c>RateLimit</c> / <c>Throttle</c> sections); a policy with parameters has a separate budget per endpoint.
/// </remarks>
public sealed record TrafficPolicy
{
    private TrafficPolicy(
        TrafficPolicyKind kind,
        int? maxRequests,
        int windowSeconds,
        int? requestsPerSecond,
        double burstSeconds)
    {
        Kind = kind;
        MaxRequests = maxRequests;
        WindowSeconds = windowSeconds;
        RequestsPerSecond = requestsPerSecond;
        BurstSeconds = burstSeconds;
    }

    public TrafficPolicyKind Kind { get; }

    /// <summary>
    ///     Requests per window of a per-endpoint rate limit; <c>null</c> for the global rate limit.
    /// </summary>
    public int? MaxRequests { get; }

    public int WindowSeconds { get; }

    /// <summary>
    ///     Rate of a per-endpoint throttle; <c>null</c> for the global throttle.
    /// </summary>
    public int? RequestsPerSecond { get; }

    public double BurstSeconds { get; }

    /// <summary>
    ///     Whether the policy uses the global options and the budget shared by all endpoints.
    /// </summary>
    public bool IsGlobal => Kind is TrafficPolicyKind.RateLimit ? MaxRequests is null : RequestsPerSecond is null;

    internal static TrafficPolicy GlobalRateLimit() =>
        new(TrafficPolicyKind.RateLimit, null, 0, null, 0);

    internal static TrafficPolicy EndpointRateLimit(int maxRequests, int windowSeconds) =>
        new(TrafficPolicyKind.RateLimit, maxRequests, windowSeconds, null, 0);

    internal static TrafficPolicy GlobalThrottle() =>
        new(TrafficPolicyKind.Throttle, null, 0, null, 0);

    internal static TrafficPolicy EndpointThrottle(int requestsPerSecond, double burstSeconds) =>
        new(TrafficPolicyKind.Throttle, null, 0, requestsPerSecond, burstSeconds);
}
