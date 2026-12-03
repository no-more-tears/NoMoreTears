using MassTransit;
using MediatR;
using NoMoreTears.Modules.Notification.Applications.Handlers.Commands.CreateNotification;
using NoMoreTears.Modules.Notification.Contracts.Constants;
using NoMoreTears.Modules.Trust.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Notification.HostSide.SignalR.Consumers.Trust;

/// <summary>
///     Notifies the subject of an incident that a case was opened against them.
///     A redelivered event creates no duplicates: a notification is unique per event and recipient.
/// </summary>
public sealed class IncidentOpenedEventConsumer(
    ISender sender) : IEventConsumer<IncidentOpenedEvent>
{
    public async Task Consume(ConsumeContext<IncidentOpenedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;
        var data = NotificationData.Of(
            ("incidentId", message.IncidentId),
            ("kind", message.Kind),
            ("requestId", message.RequestId),
            ("subjectRole", message.SubjectRole));

        var command = new CreateNotificationCommand(
            message.SubjectId,
            message.EventId,
            NotificationTypes.TrustIncidentOpened,
            data,
            message.OccurredAt);

        await sender.Send(command, context.CancellationToken);
    }
}