using MassTransit;
using MediatR;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.RecordAcceptance;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Requests;

/// <summary>
///     Closes the distribution of an accepted request and takes the request on for the master (FR-DSP-05).
/// </summary>
public sealed class RequestAcceptedEventConsumer(
    ISender sender) : IEventConsumer<RequestAcceptedEvent>
{
    public async Task Consume(ConsumeContext<RequestAcceptedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        var command = new RecordAcceptanceCommand(
            message.RequestId,
            message.MasterId,
            message.AcceptedAt,
            message.ExpectedArrivalAt);

        await sender.Send(command, context.CancellationToken);
    }
}