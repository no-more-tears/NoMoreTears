using MassTransit;
using MediatR;
using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestAccepted;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Trust.HostSide.Consumers.Consumers.Requests;

/// <summary>
///     Records the acceptance for the reliability indicators of the master.
/// </summary>
public sealed class RequestAcceptedEventConsumer(
    ISender sender) : IEventConsumer<RequestAcceptedEvent>
{
    public async Task Consume(ConsumeContext<RequestAcceptedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        await sender.Send(new RecordRequestAcceptedCommand(message.RequestId, message.ClientId, message.MasterId, message.AcceptedAt), context.CancellationToken);
    }
}