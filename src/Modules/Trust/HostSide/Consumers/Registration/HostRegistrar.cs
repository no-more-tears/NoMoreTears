using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoMoreTears.Modules.Dispatch.Contracts.Events;
using NoMoreTears.Modules.Masters.Contracts.Events;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Modules.Trust.HostSide.Consumers.Consumers.Dispatch;
using NoMoreTears.Modules.Trust.HostSide.Consumers.Consumers.Masters;
using NoMoreTears.Modules.Trust.HostSide.Consumers.Consumers.Requests;
using NoMoreTears.Modules.Trust.Providers;
using NoMoreTears.Shared.Common.Authorization;
using NoMoreTears.Shared.Common.Authorization.Registration;
using NoMoreTears.Shared.RabbitMq.Registration;

namespace NoMoreTears.Modules.Trust.HostSide.Consumers.Registration;

/// <summary>
///     Registers the Trust consumers host. Instances compete for the same queues,
///     so the host scales out by running more instances.
/// </summary>
public static class HostRegistrar
{
    private const string ConnectionStringName = "Postgres";

    public static IServiceCollection AddConsumerHost(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            // Consumers act on behalf of the system, not of a user.
            .AddUserSessions(_ => new CurrentUserSession())
            .AddTrustDataAccess(blueprint => blueprint.UseConnectionString(ConnectionStringName))
            .AddTrustApplications(configuration)
            .AddTrustMessaging(consumers => consumers
                // Masters: start of the reputation and of the experience of a master.
                .AddConsumer<MasterProfileCreatedEvent, MasterProfileCreatedEventConsumer>()
                // Requests: requests as Trust sees them, reliability indicators and the automatic rules.
                .AddConsumer<RequestAcceptedEvent, RequestAcceptedEventConsumer>()
                .AddConsumer<RequestCompletedEvent, RequestCompletedEventConsumer>()
                .AddConsumer<RequestFailedEvent, RequestFailedEventConsumer>()
                .AddConsumer<RequestCancelledEvent, RequestCancelledEventConsumer>()
                // Dispatch: anomalies of the reaction time.
                .AddConsumer<AutomationSuspectedEvent, AutomationSuspectedEventConsumer>())
            .AddRabbitMq(configuration);

        return services;
    }
}