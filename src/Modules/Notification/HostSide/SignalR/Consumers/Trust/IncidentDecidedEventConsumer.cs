using MassTransit;
using MediatR;
using NoMoreTears.Modules.Notification.Applications.Handlers.Commands.CreateNotification;
using NoMoreTears.Modules.Notification.Contracts.Constants;
using NoMoreTears.Modules.Trust.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Notification.HostSide.SignalR.Consumers.Trust;

/// <summary>
///     Notifies the subject and the complainant of an incident about the decision and the appeal deadline.
///     A redelivered event creates no duplicates: a notification is unique per event and recipient.
/// </summary>
public sealed class IncidentDecidedEventConsumer(
    ISender sender) : IEventConsumer<IncidentDecidedEvent>
{
    public async Task Consume(ConsumeContext<IncidentDecidedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;
        var data = NotificationData.Of(
            ("incidentId", message.IncidentId),
            ("kind", message.Kind),
            ("requestId", message.RequestId),
            ("outcome", message.Outcome),
            ("appealDeadline", message.AppealDeadline));

        Guid?[] recipients = [message.SubjectId, message.ComplainantId];

        foreach (var recipientId in recipients.OfType<Guid>().Distinct())
        {
            var command = new CreateNotificationCommand(
                recipientId,
                message.EventId,
                NotificationTypes.TrustIncidentDecided,
                data,
                message.OccurredAt);

            await sender.Send(command, context.CancellationToken);
        }
    }
}