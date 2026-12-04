using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using NoMoreTears.Shared.HostSide.Endpoints.TrafficControl;

namespace NoMoreTears.Shared.HostSide.Endpoints.Extensions;

/// <summary>
///     Extensions for endpoint configuration.
/// </summary>
/// <remarks>
///     The limits are endpoint metadata (<see cref="TrafficPolicy"/>) checked by the middleware added with
///     <see cref="UseTrafficLimits"/>, before the request body is read and bound. If a host does not add the middleware,
///     an endpoint filter checks the same policy, so a limit is never silently skipped; it then runs after binding.
/// </remarks>
public static class EndpointExtensions
{
    /// <summary>
    ///     Applies the global <see cref="RateLimit.Configuration.RateLimitOptions"/> rate limiter to an endpoint or a route group.
    ///     The client has a single budget shared by all endpoints it is applied to.
    /// </summary>
    public static TBuilder WithRateLimit<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder =>
        builder.WithTrafficPolicy(TrafficPolicy.GlobalRateLimit());

    /// <summary>
    ///     Applies a per-endpoint rate limiter on top of the global one.
    ///     The client has a separate budget for each endpoint.
    /// </summary>
    public static TBuilder WithRateLimit<TBuilder>(
        this TBuilder builder,
        int maxRequests,
        int windowSeconds = 60)
        where TBuilder : IEndpointConventionBuilder
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxRequests);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(windowSeconds);

        return builder.WithTrafficPolicy(TrafficPolicy.EndpointRateLimit(maxRequests, windowSeconds));
    }

    /// <summary>
    ///     Applies the global <see cref="RateLimit.Configuration.ThrottleOptions"/> throttler to an endpoint or a route group.
    ///     The client has a single bucket shared by all endpoints it is applied to.
    /// </summary>
    public static TBuilder WithThrottle<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder =>
        builder.WithTrafficPolicy(TrafficPolicy.GlobalThrottle());

    /// <summary>
    ///     Applies a per-endpoint throttler on top of the global one.
    ///     The client has a separate bucket for each endpoint.
    /// </summary>
    public static TBuilder WithThrottle<TBuilder>(
        this TBuilder builder,
        int requestsPerSecond,
        double burstSeconds = 1.0)
        where TBuilder : IEndpointConventionBuilder
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(requestsPerSecond);
        ArgumentOutOfRangeException.ThrowIfLessThan(requestsPerSecond * burstSeconds, 1.0, nameof(burstSeconds));

        return builder.WithTrafficPolicy(TrafficPolicy.EndpointThrottle(requestsPerSecond, burstSeconds));
    }

    /// <summary>
    ///     Checks the rate limits and throttles of the matched endpoint before the endpoint runs.
    ///     Call it after <c>UseAuthentication</c>/<c>UseAuthorization</c> and before the endpoints are executed.
    /// </summary>
    public static IApplicationBuilder UseTrafficLimits(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        return app.UseMiddleware<TrafficLimitMiddleware>();
    }

    private static TBuilder WithTrafficPolicy<TBuilder>(
        this TBuilder builder,
        TrafficPolicy policy)
        where TBuilder : IEndpointConventionBuilder
    {
        builder.WithMetadata(policy);

        // Fallback for hosts without the middleware: the same policy is checked by the endpoint filter.
        return builder.AddEndpointFilterFactory((factoryContext, next) =>
        {
            var evaluator = new TrafficPolicyEvaluator(factoryContext.ApplicationServices);

            return async context =>
            {
                if (context.HttpContext.Items.ContainsKey(TrafficLimitMiddleware.EvaluatedKey))
                {
                    return await next(context);
                }

                var rejection = await evaluator.EvaluateAsync(context.HttpContext, policy);
                return rejection ?? await next(context);
            };
        });
    }
}
