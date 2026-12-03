using MassTransit;
using MediatR;
using NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordAutomationSuspected;
using NoMoreTears.Modules.Dispatch.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Trust.HostSide.Consumers.Consumers.Dispatch;

/// <summary>
///     Applies the suspected automation rule: step-up verification and an acceptance limit until a human review (FR-DSP-07).
/// </summary>
public sealed class AutomationSuspectedEventConsumer(
    ISender sender) : IEventConsumer<AutomationSuspectedEvent>
{
    public async Task Consume(ConsumeContext<AutomationSuspectedEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        await sender.Send(new RecordAutomationSuspectedCommand(message.MasterId, message.RequestId, message.SuspectedAt), context.CancellationToken);
    }
}