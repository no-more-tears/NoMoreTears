using Microsoft.AspNetCore.Http;

namespace NoMoreTears.Shared.HostSide.Endpoints.TrafficControl;

/// <summary>
///     Applies the <see cref="TrafficPolicy"/> metadata of the matched endpoint before the endpoint runs,
///     so a rejected request is answered before its body is read and bound.
/// </summary>
/// <remarks>
///     Must run after routing (the endpoint is known) and after authentication (authenticated users are limited
///     by their id). Requests rejected by authorization never reach it, as before with endpoint filters.
/// </remarks>
internal sealed class TrafficLimitMiddleware(
    RequestDelegate next,
    IServiceProvider services)
{
    /// <summary>
    ///     Marks a request whose policies were already checked, so the fallback endpoint filters skip them.
    /// </summary>
    internal static readonly object EvaluatedKey = new();

    private readonly TrafficPolicyEvaluator _evaluator = new(services);

    public async Task InvokeAsync(HttpContext httpContext)
    {
        var policies = httpContext.GetEndpoint()?.Metadata.GetOrderedMetadata<TrafficPolicy>();

        if (policies is { Count: > 0 })
        {
            httpContext.Items[EvaluatedKey] = true;

            foreach (var policy in policies)
            {
                var rejection = await _evaluator.EvaluateAsync(httpContext, policy);

                if (rejection is not null)
                {
                    await rejection.ExecuteAsync(httpContext);
                    return;
                }
            }
        }

        await next(httpContext);
    }
}
