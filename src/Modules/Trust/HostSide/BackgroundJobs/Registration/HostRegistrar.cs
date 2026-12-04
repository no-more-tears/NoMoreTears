using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoMoreTears.Modules.Trust.Providers;
using NoMoreTears.Modules.Trust.HostSide.BackgroundJobs.Configuration;
using NoMoreTears.Modules.Trust.HostSide.BackgroundJobs.Jobs;
using NoMoreTears.Shared.Common.Authorization;
using NoMoreTears.Shared.Common.Authorization.Registration;
using NoMoreTears.Shared.RabbitMq.Registration;

namespace NoMoreTears.Modules.Trust.HostSide.BackgroundJobs.Registration;

/// <summary>
///     Registers the Trust background jobs host. Events of the jobs are published through the outbox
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
            .AddOptions<TrustJobsOptions>()
            .Bind(configuration.GetSection(TrustJobsOptions.SectionName))
            .Validate(options => options.IncidentInterval > TimeSpan.Zero
                && options.MeasureInterval > TimeSpan.Zero
                && options.ReputationInterval > TimeSpan.Zero
                && options.UploadCleanupInterval > TimeSpan.Zero
                && options.BatchSize > 0, "Intervals and the batch size of the jobs must be positive.")
            .ValidateOnStart();

        services
            // Jobs act on behalf of the system, not of a user.
            .AddUserSessions(_ => new CurrentUserSession())
            .AddTrustDataAccess(blueprint => blueprint.UseConnectionString(ConnectionStringName))
            .AddTrustApplications(configuration)
            .AddTrustMessaging()
            .AddRabbitMq(configuration);

        services
            .AddHostedService<IncidentClosingJob>()
            .AddHostedService<MeasureReviewJob>()
            .AddHostedService<ReputationRecalculationJob>()
            .AddHostedService<EvidenceCleanupJob>();

        return services;
    }
}