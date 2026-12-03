using MassTransit;
using MediatR;
using NoMoreTears.Modules.Dispatch.Contracts.Events;
using NoMoreTears.Modules.Notification.Applications.Handlers.Commands.CreateNotification;
using NoMoreTears.Modules.Notification.Contracts.Constants;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Notification.HostSide.SignalR.Consumers.Dispatch;

/// <summary>
///     Notifies every master of a wave that a request appeared in the feed (FR-NTF-02).
///     A redelivered event creates no duplicates: a notification is unique per event and recipient.
/// </summary>
public sealed class RequestOfferedEventConsumer(
    ISender sender) : IEventConsumer<RequestOfferedEvent>
{
    public async Task Consume(ConsumeContext<RequestOfferedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;
        var data = NotificationData.Of(
            ("requestId", message.RequestId),
            ("distributionId", message.DistributionId),
            ("categoryId", message.CategoryId),
            ("wave", message.Wave),
            ("acceptanceDeadline", message.AcceptanceDeadline));

        foreach (var masterId in message.MasterIds)
        {
            var command = new CreateNotificationCommand(
                masterId,
                message.EventId,
                NotificationTypes.RequestOffered,
                data,
                message.OccurredAt);

            await sender.Send(command, context.CancellationToken);
        }
    }
}