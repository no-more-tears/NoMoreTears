using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace NoMoreTears.Shared.HostSide.WebApi.Modules.HealthCheck.Contributors.Redis;

/// <summary>
///     Registers a Redis connectivity health check probe
///     with latency threshold awareness.
/// </summary>
/// <remarks>
///     The probe reuses the <see cref="IConnectionMultiplexer"/> of the application (registered by the caching module).
///     Hosts without one get a single connection created on the first probe and kept for the lifetime of the host.
/// </remarks>
public sealed class RedisHealthCheckContributor(
    RedisHealthCheckOptions options) : IHealthCheckContributor
{
    private readonly Lazy<IConnectionMultiplexer> _ownConnection = new(() => Connect(options));

    public void Register(IHealthChecksBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Add(new HealthCheckRegistration(
            name: options.Name,
            factory: provider => new RedisHealthCheck(
                options,
                provider.GetService<IConnectionMultiplexer>() ?? _ownConnection.Value),
            failureStatus: options.FailureStatus,
            tags: options.Tags));
    }

    private static ConnectionMultiplexer Connect(RedisHealthCheckOptions options)
    {
        var configurationOptions = ConfigurationOptions.Parse(options.ConnectionString);
        configurationOptions.AbortOnConnectFail = false;

        if (!string.IsNullOrEmpty(options.Password))
        {
            configurationOptions.Password = options.Password;
        }

        return ConnectionMultiplexer.Connect(configurationOptions);
    }
}
