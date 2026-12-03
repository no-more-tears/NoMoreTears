using MassTransit;
using MediatR;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.SaveFeedAccess;
using NoMoreTears.Modules.Masters.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Masters;

/// <summary>
///     Replaces the Dispatch snapshot of the categories, the service area, the schedule and the availability of a master.
/// </summary>
public sealed class MasterAccessUpdatedEventConsumer(
    ISender sender) : IEventConsumer<MasterAccessUpdatedEvent>
{
    public async Task Consume(ConsumeContext<MasterAccessUpdatedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        var command = new SaveFeedAccessCommand(
            message.MasterId,
            MastersEventFilters.FeedCategoryIds(message),
            MastersEventFilters.ToServiceArea(message.ServiceArea),
            MastersEventFilters.ToWorkSchedule(message.WorkSchedule),
            message.IsAvailable,
            message.SuspendedUntil,
            message.OccurredAt);

        await sender.Send(command, context.CancellationToken);
    }
}