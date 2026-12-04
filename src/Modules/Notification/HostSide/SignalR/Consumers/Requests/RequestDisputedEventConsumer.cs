using MassTransit;
using MediatR;
using NoMoreTears.Modules.Notification.Applications.Handlers.Commands.CreateNotification;
using NoMoreTears.Modules.Notification.Contracts.Constants;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Notification.HostSide.SignalR.Consumers.Requests;

/// <summary>
///     Tells the client and the assigned master that the request is disputed until the incident is closed (FR-TRS-04).
///     A redelivered event creates no duplicates: a notification is unique per event and recipient.
/// </summary>
public sealed class RequestDisputedEventConsumer(
    ISender sender) : IEventConsumer<RequestDisputedEvent>
{
    public async Task Consume(ConsumeContext<RequestDisputedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;
        var data = NotificationData.Of(
            ("requestId", message.RequestId),
            ("incidentId", message.IncidentId),
            ("statusBeforeDispute", message.StatusBeforeDispute));

        Guid?[] recipients = [message.ClientId, message.MasterId];

        foreach (var recipientId in recipients.OfType<Guid>().Distinct())
        {
            var command = new CreateNotificationCommand(
                recipientId,
                message.EventId,
                NotificationTypes.RequestDisputed,
                data,
                message.OccurredAt);

            await sender.Send(command, context.CancellationToken);
        }
    }
}
