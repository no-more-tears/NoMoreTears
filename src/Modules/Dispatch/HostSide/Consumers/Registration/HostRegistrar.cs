using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Masters;
using NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Requests;
using NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Trust;
using NoMoreTears.Modules.Dispatch.Providers;
using NoMoreTears.Modules.Masters.Contracts.Events;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Modules.Trust.Contracts.Events;
using NoMoreTears.Shared.Common.Authorization;
using NoMoreTears.Shared.Common.Authorization.Registration;
using NoMoreTears.Shared.RabbitMq.Registration;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Registration;

/// <summary>
///     Registers the Dispatch consumers host. Instances compete for the same queues,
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
            .AddDispatchDataAccess(blueprint => blueprint.UseConnectionString(ConnectionStringName))
            .AddDispatchApplications()
            .AddDispatchMessaging(consumers => consumers
                // Masters: snapshot of the categories, the service area and the schedule of masters.
                .AddConsumer<MasterAccessUpdatedEvent, MasterAccessUpdatedEventConsumer>()
                // Requests: distributions of publications and the load of masters.
                .AddConsumer<RequestPublishedEvent, RequestPublishedEventConsumer>()
                .AddConsumer<RequestPublicationExtendedEvent, RequestPublicationExtendedEventConsumer>()
                .AddConsumer<RequestExpiredEvent, RequestExpiredEventConsumer>()
                .AddConsumer<RequestCancelledEvent, RequestCancelledEventConsumer>()
                .AddConsumer<RequestAcceptedEvent, RequestAcceptedEventConsumer>()
                .AddConsumer<RequestCompletedEvent, RequestCompletedEventConsumer>()
                .AddConsumer<RequestFailedEvent, RequestFailedEventConsumer>()
                // Trust: reputation, restrictions and temporary measures of masters.
                .AddConsumer<ReputationRecalculatedEvent, ReputationRecalculatedEventConsumer>()
                .AddConsumer<SanctionImposedEvent, SanctionImposedEventConsumer>()
                .AddConsumer<SanctionLiftedEvent, SanctionLiftedEventConsumer>()
                .AddConsumer<TemporaryMeasureAppliedEvent, TemporaryMeasureAppliedEventConsumer>()
                .AddConsumer<TemporaryMeasureLiftedEvent, TemporaryMeasureLiftedEventConsumer>())
            .AddRabbitMq(configuration);

        return services;
    }
}