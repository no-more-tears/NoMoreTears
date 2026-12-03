using MassTransit;
using MediatR;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.FinishAssignment;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Requests;

/// <summary>
///     Frees the slot of the master and counts a completed request.
/// </summary>
public sealed class RequestCompletedEventConsumer(
    ISender sender) : IEventConsumer<RequestCompletedEvent>
{
    public async Task Consume(ConsumeContext<RequestCompletedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        var command = new FinishAssignmentCommand(
            message.MasterId,
            message.RequestId,
            RequestsEventFilters.Completed,
            message.CompletedAt);

        await sender.Send(command, context.CancellationToken);
    }
}