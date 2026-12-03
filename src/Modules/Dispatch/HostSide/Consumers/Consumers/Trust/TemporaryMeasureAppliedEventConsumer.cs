using MassTransit;
using MediatR;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.ApplyMeasure;
using NoMoreTears.Modules.Trust.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Trust;

/// <summary>
///     Applies the effects of a temporary measure that affect distribution (cooldown, no first wave, throttle, step-up).
/// </summary>
public sealed class TemporaryMeasureAppliedEventConsumer(
    ISender sender) : IEventConsumer<TemporaryMeasureAppliedEvent>
{
    public async Task Consume(ConsumeContext<TemporaryMeasureAppliedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        if (!TrustEventFilters.IsAboutMaster(message.SubjectRole) || TrustEventFilters.DispatchEffectsOf(message.Effects) is not { Count: > 0 } kinds)
        {
            return;
        }

        var command = new ApplyMeasureCommand(
            message.SubjectId,
            message.MeasureId,
            kinds,
            message.AppliedAt,
            message.ExpiresAt);

        await sender.Send(command, context.CancellationToken);
    }
}