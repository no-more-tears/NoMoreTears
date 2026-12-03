using MassTransit;
using MediatR;
using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestCancelled;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Trust.HostSide.Consumers.Consumers.Requests;

/// <summary>
///     Records a cancellation by the client after the acceptance and applies the client abuse rule.
/// </summary>
public sealed class RequestCancelledEventConsumer(
    ISender sender) : IEventConsumer<RequestCancelledEvent>
{
    public async Task Consume(ConsumeContext<RequestCancelledEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        // A cancellation before the acceptance has no consequences (FR-REQ-05).
        if (!message.IsAfterAcceptance || message.MasterId is not { } masterId)
        {
            return;
        }

        var command = new RecordRequestCancelledCommand(message.RequestId, message.ClientId, masterId, message.CancelledAt);

        await sender.Send(command, context.CancellationToken);
    }
}