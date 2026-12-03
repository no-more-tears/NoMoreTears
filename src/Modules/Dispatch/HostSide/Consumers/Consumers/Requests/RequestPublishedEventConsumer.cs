using MassTransit;
using MediatR;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.PlanDistribution;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Requests;

/// <summary>
///     Plans the distribution of a published request: candidates, scores and the first wave (FR-DSP-01).
/// </summary>
public sealed class RequestPublishedEventConsumer(
    ISender sender) : IEventConsumer<RequestPublishedEvent>
{
    public async Task Consume(ConsumeContext<RequestPublishedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        var command = new PlanDistributionCommand(
            message.RequestId,
            message.PublicationNumber,
            message.CategoryId,
            message.Latitude,
            message.Longitude,
            message.PublishedAt,
            message.AcceptanceDeadline);

        await sender.Send(command, context.CancellationToken);
    }
}