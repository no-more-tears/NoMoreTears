using MassTransit;
using MediatR;
using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestFailed;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Trust.HostSide.Consumers.Consumers.Requests;

/// <summary>
///     Records a no-show or a refusal of the master and applies the rules of repeated no-shows and of a cancellation series.
/// </summary>
public sealed class RequestFailedEventConsumer(
    ISender sender) : IEventConsumer<RequestFailedEvent>
{
    public async Task Consume(ConsumeContext<RequestFailedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        if (RequestsEventFilters.OutcomeOf(message.Kind) is not { } outcome)
        {
            return;
        }

        var command = new RecordRequestFailedCommand(message.RequestId, message.ClientId, message.MasterId, outcome, message.OccurredAt);

        await sender.Send(command, context.CancellationToken);
    }
}