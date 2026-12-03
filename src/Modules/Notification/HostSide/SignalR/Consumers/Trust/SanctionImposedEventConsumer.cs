using MassTransit;
using MediatR;
using NoMoreTears.Modules.Notification.Applications.Handlers.Commands.CreateNotification;
using NoMoreTears.Modules.Notification.Contracts.Constants;
using NoMoreTears.Modules.Trust.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Notification.HostSide.SignalR.Consumers.Trust;

/// <summary>
///     Notifies the subject of a sanction that it was imposed.
///     A redelivered event creates no duplicates: a notification is unique per event and recipient.
/// </summary>
public sealed class SanctionImposedEventConsumer(
    ISender sender) : IEventConsumer<SanctionImposedEvent>
{
    public async Task Consume(ConsumeContext<SanctionImposedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;
        var data = NotificationData.Of(
            ("sanctionId", message.SanctionId),
            ("kind", message.Kind),
            ("step", message.Step),
            ("incidentId", message.IncidentId),
            ("expiresAt", message.ExpiresAt));

        var command = new CreateNotificationCommand(
            message.SubjectId,
            message.EventId,
            NotificationTypes.TrustSanctionImposed,
            data,
            message.OccurredAt);

        await sender.Send(command, context.CancellationToken);
    }
}