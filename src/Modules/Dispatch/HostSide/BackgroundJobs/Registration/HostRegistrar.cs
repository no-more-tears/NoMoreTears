using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoMoreTears.Modules.Dispatch.Providers;
using NoMoreTears.Modules.Dispatch.HostSide.BackgroundJobs.Configuration;
using NoMoreTears.Modules.Dispatch.HostSide.BackgroundJobs.Jobs;
using NoMoreTears.Shared.Common.Authorization;
using NoMoreTears.Shared.Common.Authorization.Registration;
using NoMoreTears.Shared.RabbitMq.Registration;

namespace NoMoreTears.Modules.Dispatch.HostSide.BackgroundJobs.Registration;

/// <summary>
///     Registers the Dispatch background jobs host. Events of the jobs are published through the outbox
///     of the module, so the host has a bus but no consumers.
/// </summary>
public static class HostRegistrar
{
    private const string ConnectionStringName = "Postgres";

    public static IServiceCollection AddBackgroundJobsHost(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<DispatchJobsOptions>()
            .Bind(configuration.GetSection(DispatchJobsOptions.SectionName))
            .Validate(options => options.WaveInterval > TimeSpan.Zero
                && options.BatchSize > 0, "Intervals and the batch size of the jobs must be positive.")
            .ValidateOnStart();

        services
            // Jobs act on behalf of the system, not of a user.
            .AddUserSessions(_ => new CurrentUserSession())
            .AddDispatchDataAccess(blueprint => blueprint.UseConnectionString(ConnectionStringName))
            .AddDispatchApplications()
            .AddDispatchMessaging()
            .AddRabbitMq(configuration);

        services.AddHostedService<WaveAdvanceJob>();

        return services;
    }
}