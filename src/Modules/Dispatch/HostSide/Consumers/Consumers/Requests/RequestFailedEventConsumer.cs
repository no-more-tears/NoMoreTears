using MassTransit;
using MediatR;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.FinishAssignment;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Requests;

/// <summary>
///     Frees the slot of the master after a no-show or a refusal; a refusal starts the cooldown (FR-DSP-06).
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

        var command = new FinishAssignmentCommand(
            message.MasterId,
            message.RequestId,
            outcome,
            message.OccurredAt);

        await sender.Send(command, context.CancellationToken);
    }
}