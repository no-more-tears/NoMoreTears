using MassTransit;
using MediatR;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.LiftMeasure;
using NoMoreTears.Modules.Trust.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Trust;

/// <summary>
///     Lifts the effects of a temporary measure that affected distribution.
/// </summary>
public sealed class TemporaryMeasureLiftedEventConsumer(
    ISender sender) : IEventConsumer<TemporaryMeasureLiftedEvent>
{
    public async Task Consume(ConsumeContext<TemporaryMeasureLiftedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        if (!TrustEventFilters.IsAboutMaster(message.SubjectRole) || TrustEventFilters.DispatchEffectsOf(message.Effects).Count == 0)
        {
            return;
        }

        await sender.Send(new LiftMeasureCommand(message.SubjectId, message.MeasureId, message.LiftedAt), context.CancellationToken);
    }
}