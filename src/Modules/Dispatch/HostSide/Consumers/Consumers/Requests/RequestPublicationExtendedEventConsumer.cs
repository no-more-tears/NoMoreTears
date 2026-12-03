using MassTransit;
using MediatR;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.PlanExtendedDistribution;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Requests;

/// <summary>
///     Plans a new distribution when the client extends the publication of a request.
/// </summary>
public sealed class RequestPublicationExtendedEventConsumer(
    ISender sender) : IEventConsumer<RequestPublicationExtendedEvent>
{
    public async Task Consume(ConsumeContext<RequestPublicationExtendedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        var command = new PlanExtendedDistributionCommand(
            message.RequestId,
            message.OccurredAt,
            message.AcceptanceDeadline);

        await sender.Send(command, context.CancellationToken);
    }
}