using MassTransit;
using MediatR;
using NoMoreTears.Modules.Masters.Applications.Handlers.Commands.AbandonFileUpload;
using NoMoreTears.Modules.Masters.Contracts.Events;
using NoMoreTears.Modules.Masters.Infrastructures.DataAccess.DbContexts;
using NoMoreTears.Modules.Masters.Providers;

namespace NoMoreTears.Modules.Masters.HostSide.Consumers.Consumers.Files;

/// <summary>
///     Fails an upload whose check faulted after all retries (for example the storage was unavailable or the profile
///     kept changing), so that it does not stay pending forever, and removes the files it left in the storage.
/// </summary>
public sealed class MasterFileStagedEventFaultConsumer(
    ISender sender) : IConsumer<Fault<MasterFileStagedEvent>>
{
    public async Task Consume(ConsumeContext<Fault<MasterFileStagedEvent>> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        await sender.Send(new AbandonFileUploadCommand(context.Message.Message.UploadId), context.CancellationToken);
    }
}

/// <summary>
///     Puts the fault consumer into a queue of the module with the transactional outbox and inbox of
///     <see cref="MastersDbContext"/>, like the consumers registered through the module builder.
/// </summary>
public sealed class MasterFileStagedEventFaultConsumerDefinition
    : ConsumerDefinition<MasterFileStagedEventFaultConsumer>
{
    public MasterFileStagedEventFaultConsumerDefinition()
    {
        EndpointName = $"{MastersRegistrar.EndpointPrefix}-{KebabCaseEndpointNameFormatter.Instance.Consumer<MasterFileStagedEventFaultConsumer>()}";
    }

    protected override void ConfigureConsumer(
        IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<MasterFileStagedEventFaultConsumer> consumerConfigurator,
        IRegistrationContext context)
    {
        ArgumentNullException.ThrowIfNull(endpointConfigurator);

        endpointConfigurator.UseEntityFrameworkOutbox<MastersDbContext>(context);
    }
}
