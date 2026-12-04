using MassTransit;
using MediatR;
using NoMoreTears.Modules.Notification.Applications.Handlers.Commands.CreateNotification;
using NoMoreTears.Modules.Notification.Contracts.Constants;
using NoMoreTears.Modules.Trust.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Notification.HostSide.SignalR.Consumers.Trust;

/// <summary>
///     Notifies the appellant and the other parties of the incident (subject, complainant) about the appeal decision (FR-TRS-08).
///     A redelivered event creates no duplicates: a notification is unique per event and recipient.
/// </summary>
public sealed class IncidentAppealDecidedEventConsumer(
    ISender sender) : IEventConsumer<IncidentAppealDecidedEvent>
{
    public async Task Consume(ConsumeContext<IncidentAppealDecidedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;
        var data = NotificationData.Of(
            ("incidentId", message.IncidentId),
            ("kind", message.Kind),
            ("requestId", message.RequestId),
            ("outcome", message.Outcome),
            ("finalOutcome", message.FinalOutcome),
            ("decidedAt", message.DecidedAt));

        Guid?[] recipients = [message.AppellantId, message.SubjectId, message.ComplainantId];

        foreach (var recipientId in recipients.OfType<Guid>().Distinct())
        {
            var command = new CreateNotificationCommand(
                recipientId,
                message.EventId,
                NotificationTypes.TrustIncidentAppealDecided,
                data,
                message.OccurredAt);

            await sender.Send(command, context.CancellationToken);
        }
    }
}
