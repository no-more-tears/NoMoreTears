using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace NoMoreTears.Shared.HostSide.WebApi.Modules.HealthCheck.Contributors.Redis;

/// <summary>
///     Executes a PING command against Redis and reports degraded status.
/// </summary>
/// <remarks>
///     Uses a long-lived connection (the application multiplexer), because opening a connection per probe is expensive
///     and the endpoint is public.
/// </remarks>
internal sealed class RedisHealthCheck(
    RedisHealthCheckOptions options,
    IConnectionMultiplexer connection) : IHealthCheck
{
    /// <inheritdoc />
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken)
    {
        try
        {
            var elapsed = await connection.GetDatabase().PingAsync();

            if (options.DegradedThresholdMs.HasValue
                && elapsed.TotalMilliseconds > options.DegradedThresholdMs.Value)
            {
                return HealthCheckResult.Degraded(
                    $"Redis responded in {elapsed.TotalMilliseconds:F2}ms, exceeding the threshold of {options.DegradedThresholdMs}ms.");
            }

            return HealthCheckResult.Healthy($"Redis is reachable. Round-trip time: {elapsed.TotalMilliseconds:F2}ms.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Redis is unreachable.", ex);
        }
    }
}
