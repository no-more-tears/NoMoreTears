using MassTransit;
using MediatR;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.FinishAssignment;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.WithdrawDistribution;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Requests;

/// <summary>
///     Withdraws the distribution of a cancelled request or frees the slot of the master who accepted it.
/// </summary>
public sealed class RequestCancelledEventConsumer(
    ISender sender) : IEventConsumer<RequestCancelledEvent>
{
    public async Task Consume(ConsumeContext<RequestCancelledEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        if (message is { IsAfterAcceptance: true, MasterId: { } masterId })
        {
            var command = new FinishAssignmentCommand(
                masterId,
                message.RequestId,
                RequestsEventFilters.CancelledByClient,
                message.CancelledAt);

            await sender.Send(command, context.CancellationToken);
            return;
        }

        await sender.Send(new WithdrawDistributionCommand(message.RequestId), context.CancellationToken);
    }
}