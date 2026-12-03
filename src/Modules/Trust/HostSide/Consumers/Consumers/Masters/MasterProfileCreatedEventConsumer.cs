using MassTransit;
using MediatR;
using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RegisterMaster;
using NoMoreTears.Modules.Masters.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Trust.HostSide.Consumers.Consumers.Masters;

/// <summary>
///     Starts the reputation of a new master; the profile creation is the start of the experience on the platform.
/// </summary>
public sealed class MasterProfileCreatedEventConsumer(
    ISender sender) : IEventConsumer<MasterProfileCreatedEvent>
{
    public async Task Consume(ConsumeContext<MasterProfileCreatedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        await sender.Send(new RegisterMasterCommand(message.MasterId, message.OccurredAt), context.CancellationToken);
    }
}