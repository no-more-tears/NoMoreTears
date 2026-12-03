using MassTransit;
using MediatR;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.ApplyMeasure;
using NoMoreTears.Modules.Trust.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Trust;

/// <summary>
///     Applies a restriction of a master (step 2 of the ladder): a penalty to the score and no first wave.
/// </summary>
public sealed class SanctionImposedEventConsumer(
    ISender sender) : IEventConsumer<SanctionImposedEvent>
{
    public async Task Consume(ConsumeContext<SanctionImposedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        if (!TrustEventFilters.IsAboutMaster(message.SubjectRole) || !TrustEventFilters.IsRestriction(message.Kind))
        {
            return;
        }

        var command = new ApplyMeasureCommand(
            message.SubjectId,
            message.SanctionId,
            [TrustEventFilters.Restriction],
            message.ImposedAt,
            message.ExpiresAt);

        await sender.Send(command, context.CancellationToken);
    }
}