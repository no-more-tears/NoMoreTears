using MassTransit;
using MediatR;
using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestCompleted;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Trust.HostSide.Consumers.Consumers.Requests;

/// <summary>
///     Records the completion: the client can review the request and complain within 14 days.
/// </summary>
public sealed class RequestCompletedEventConsumer(
    ISender sender) : IEventConsumer<RequestCompletedEvent>
{
    public async Task Consume(ConsumeContext<RequestCompletedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        await sender.Send(new RecordRequestCompletedCommand(message.RequestId, message.ClientId, message.MasterId, message.CompletedAt), context.CancellationToken);
    }
}