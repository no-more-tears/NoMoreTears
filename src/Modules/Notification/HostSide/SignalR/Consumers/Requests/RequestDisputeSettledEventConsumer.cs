using MassTransit;
using MediatR;
using NoMoreTears.Modules.Notification.Applications.Handlers.Commands.CreateNotification;
using NoMoreTears.Modules.Notification.Contracts.Constants;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Notification.HostSide.SignalR.Consumers.Requests;

/// <summary>
///     Tells the client and the assigned master that the incident is closed and the request returned to its status.
///     A redelivered event creates no duplicates: a notification is unique per event and recipient.
/// </summary>
public sealed class RequestDisputeSettledEventConsumer(
    ISender sender) : IEventConsumer<RequestDisputeSettledEvent>
{
    public async Task Consume(ConsumeContext<RequestDisputeSettledEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;
        var data = NotificationData.Of(
            ("requestId", message.RequestId),
            ("incidentId", message.IncidentId),
            ("status", message.Status));

        Guid?[] recipients = [message.ClientId, message.MasterId];

        foreach (var recipientId in recipients.OfType<Guid>().Distinct())
        {
            var command = new CreateNotificationCommand(
                recipientId,
                message.EventId,
                NotificationTypes.RequestDisputeSettled,
                data,
                message.OccurredAt);

            await sender.Send(command, context.CancellationToken);
        }
    }
}
