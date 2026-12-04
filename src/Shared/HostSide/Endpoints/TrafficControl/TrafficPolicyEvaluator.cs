using System.Collections.Concurrent;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NoMoreTears.Shared.HostSide.RateLimit;
using NoMoreTears.Shared.HostSide.RateLimit.Abstractions;
using NoMoreTears.Shared.HostSide.RateLimit.Configuration;
using NoMoreTears.Shared.HostSide.RateLimit.Models;
using StackExchange.Redis;

namespace NoMoreTears.Shared.HostSide.Endpoints.TrafficControl;

/// <summary>
///     Checks a <see cref="TrafficPolicy"/> for the current request with the Redis backed limiters.
/// </summary>
/// <remarks>
///     Services are resolved on first use, so hosts that never apply a policy do not need the limiters registered.
///     Per-endpoint limiters are cached by their parameters; the Redis keys contain the parameters and the route,
///     so endpoints with the same parameters still have separate budgets.
/// </remarks>
internal sealed class TrafficPolicyEvaluator(IServiceProvider services)
{
    private const string TooManyRequestsType = "https://datatracker.ietf.org/doc/html/rfc6585#section-4";

    private readonly ConcurrentDictionary<(int MaxRequests, int WindowSeconds), (IRateLimiter Limiter, RateLimitOptions Options)> _endpointLimiters = new();
    private readonly ConcurrentDictionary<(int RequestsPerSecond, double BurstSeconds), (IThrottler Throttler, ThrottleOptions Options)> _endpointThrottlers = new();

    /// <summary>
    ///     Returns the rejection of the request, or <c>null</c> when the request may continue.
    /// </summary>
    public Task<IResult?> EvaluateAsync(
        HttpContext httpContext,
        TrafficPolicy policy) =>
        policy.Kind is TrafficPolicyKind.RateLimit
            ? CheckRateLimitAsync(httpContext, policy)
            : CheckThrottleAsync(httpContext, policy);

    private async Task<IResult?> CheckRateLimitAsync(
        HttpContext httpContext,
        TrafficPolicy policy)
    {
        var timeProvider = services.GetRequiredService<TimeProvider>();

        IRateLimiter limiter;
        RateLimitOptions options;
        string key;

        if (policy.MaxRequests is { } maxRequests)
        {
            (limiter, options) = GetEndpointLimiter(maxRequests, policy.WindowSeconds, timeProvider);
            key = RateLimitKeyProvider.ForEndpoint(httpContext);
        }
        else
        {
            limiter = services.GetRequiredService<IRateLimiter>();
            options = services.GetRequiredService<IOptions<RateLimitOptions>>().Value;
            key = RateLimitKeyProvider.ForClient(httpContext);
        }

        var decision = await limiter.CheckAsync(key, httpContext.RequestAborted);

        if (options.AddRateLimitHeaders)
        {
            ApplyRateLimitHeaders(httpContext, decision);
        }

        if (decision.IsAllowed)
        {
            return null;
        }

        var retryAfterSeconds = Math.Max(1, (int)Math.Ceiling((decision.ResetsAt - timeProvider.GetUtcNow()).TotalSeconds));

        if (options.AddRateLimitHeaders)
        {
            ApplyRetryAfterHeader(httpContext, retryAfterSeconds);
        }

        return BuildRejection(
            options.StatusCode,
            $"You have exceeded the allowed number of requests. Please try again in {retryAfterSeconds} seconds.");
    }

    private async Task<IResult?> CheckThrottleAsync(
        HttpContext httpContext,
        TrafficPolicy policy)
    {
        IThrottler throttler;
        ThrottleOptions options;
        string key;

        if (policy.RequestsPerSecond is { } requestsPerSecond)
        {
            (throttler, options) = GetEndpointThrottler(requestsPerSecond, policy.BurstSeconds);
            key = RateLimitKeyProvider.ForEndpoint(httpContext);
        }
        else
        {
            throttler = services.GetRequiredService<IThrottler>();
            options = services.GetRequiredService<IOptions<ThrottleOptions>>().Value;
            key = RateLimitKeyProvider.ForClient(httpContext);
        }

        var waitSeconds = await throttler.TryConsumeAsync(key, httpContext.RequestAborted);

        if (!waitSeconds.HasValue)
        {
            return null;
        }

        if (options.AddRetryAfterHeader)
        {
            ApplyRetryAfterHeader(httpContext, waitSeconds.Value);
        }

        return BuildRejection(
            options.StatusCode,
            $"You are sending requests too fast. Please try again in {waitSeconds.Value} seconds.");
    }

    private (IRateLimiter Limiter, RateLimitOptions Options) GetEndpointLimiter(
        int maxRequests,
        int windowSeconds,
        TimeProvider timeProvider) =>
        _endpointLimiters.GetOrAdd((maxRequests, windowSeconds), parameters =>
        {
            var globalOptions = services.GetRequiredService<IOptions<RateLimitOptions>>().Value;

            var options = new RateLimitOptions
            {
                MaxRequests = parameters.MaxRequests,
                WindowSizeInSeconds = parameters.WindowSeconds,
                StatusCode = globalOptions.StatusCode,
                AddRateLimitHeaders = globalOptions.AddRateLimitHeaders,
                FailOpen = globalOptions.FailOpen
            };

            var limiter = new SlidingWindowRateLimiter(
                services.GetRequiredService<IConnectionMultiplexer>(),
                timeProvider,
                Options.Create(options),
                services.GetRequiredService<ILogger<SlidingWindowRateLimiter>>());

            return (limiter, options);
        });

    private (IThrottler Throttler, ThrottleOptions Options) GetEndpointThrottler(
        int requestsPerSecond,
        double burstSeconds) =>
        _endpointThrottlers.GetOrAdd((requestsPerSecond, burstSeconds), parameters =>
        {
            var globalOptions = services.GetRequiredService<IOptions<ThrottleOptions>>().Value;

            var options = new ThrottleOptions
            {
                RequestsPerSecond = parameters.RequestsPerSecond,
                BurstSeconds = parameters.BurstSeconds,
                StatusCode = globalOptions.StatusCode,
                AddRetryAfterHeader = globalOptions.AddRetryAfterHeader,
                FailOpen = globalOptions.FailOpen
            };

            var throttler = new TokenBucketThrottler(
                services.GetRequiredService<IConnectionMultiplexer>(),
                services.GetRequiredService<TimeProvider>(),
                Options.Create(options),
                services.GetRequiredService<ILogger<TokenBucketThrottler>>());

            return (throttler, options);
        });

    private static void ApplyRateLimitHeaders(
        HttpContext httpContext,
        RateLimitDecision decision)
    {
        httpContext.Response.Headers["X-RateLimit-Limit"] = decision.MaxRequests.ToString(CultureInfo.InvariantCulture);
        httpContext.Response.Headers["X-RateLimit-Remaining"] = decision.Remaining.ToString(CultureInfo.InvariantCulture);
        httpContext.Response.Headers["X-RateLimit-Reset"] = decision.ResetsAt.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
    }

    private static void ApplyRetryAfterHeader(
        HttpContext httpContext,
        double waitSeconds) =>
        httpContext.Response.Headers["Retry-After"] = Math.Ceiling(waitSeconds).ToString(CultureInfo.InvariantCulture);

    /// <summary>
    ///     The rejection is returned as a result instead of an exception,
    ///     because the exception handler clears the response headers.
    /// </summary>
    private static IResult BuildRejection(int statusCode, string detail) =>
        Results.Problem(
            detail: detail,
            statusCode: statusCode,
            title: ReasonPhrases.GetReasonPhrase(statusCode),
            type: statusCode == StatusCodes.Status429TooManyRequests ? TooManyRequestsType : null);
}
