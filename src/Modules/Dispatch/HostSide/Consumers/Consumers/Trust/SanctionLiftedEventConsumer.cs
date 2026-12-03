using MassTransit;
using MediatR;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.LiftMeasure;
using NoMoreTears.Modules.Trust.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Trust;

/// <summary>
///     Lifts a restriction of a master.
/// </summary>
public sealed class SanctionLiftedEventConsumer(
    ISender sender) : IEventConsumer<SanctionLiftedEvent>
{
    public async Task Consume(ConsumeContext<SanctionLiftedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        if (!TrustEventFilters.IsAboutMaster(message.SubjectRole) || !TrustEventFilters.IsRestriction(message.Kind))
        {
            return;
        }

        await sender.Send(new LiftMeasureCommand(message.SubjectId, message.SanctionId, message.LiftedAt), context.CancellationToken);
    }
}