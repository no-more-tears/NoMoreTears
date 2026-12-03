using MassTransit;
using MediatR;
using NoMoreTears.Modules.Notification.Applications.Handlers.Commands.CreateNotification;
using NoMoreTears.Modules.Notification.Contracts.Constants;
using NoMoreTears.Modules.Trust.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Notification.HostSide.SignalR.Consumers.Trust;

/// <summary>
///     Notifies the subject of a temporary measure that it was applied and can be contested.
///     A redelivered event creates no duplicates: a notification is unique per event and recipient.
/// </summary>
public sealed class TemporaryMeasureAppliedEventConsumer(
    ISender sender) : IEventConsumer<TemporaryMeasureAppliedEvent>
{
    public async Task Consume(ConsumeContext<TemporaryMeasureAppliedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;
        var data = NotificationData.Of(
            ("measureId", message.MeasureId),
            ("rule", message.Rule),
            ("effects", string.Join(',', message.Effects)),
            ("expiresAt", message.ExpiresAt));

        var command = new CreateNotificationCommand(
            message.SubjectId,
            message.EventId,
            NotificationTypes.TrustMeasureApplied,
            data,
            message.OccurredAt);

        await sender.Send(command, context.CancellationToken);
    }
}