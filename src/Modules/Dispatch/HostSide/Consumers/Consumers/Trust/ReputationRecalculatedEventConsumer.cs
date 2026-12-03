using MassTransit;
using MediatR;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.UpdateReputation;
using NoMoreTears.Modules.Trust.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Trust;

/// <summary>
///     Updates the reputation used by the score (factor R).
/// </summary>
public sealed class ReputationRecalculatedEventConsumer(
    ISender sender) : IEventConsumer<ReputationRecalculatedEvent>
{
    public async Task Consume(ConsumeContext<ReputationRecalculatedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        var command = new UpdateReputationCommand(
            message.MasterId,
            message.Reputation,
            message.CalculatedAt);

        await sender.Send(command, context.CancellationToken);
    }
}