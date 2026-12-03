using MassTransit;
using MediatR;
using NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.WithdrawDistribution;
using NoMoreTears.Modules.Requests.Contracts.Events;
using NoMoreTears.Shared.RabbitMq.Abstractions;

namespace NoMoreTears.Modules.Dispatch.HostSide.Consumers.Consumers.Requests;

/// <summary>
///     Withdraws the distribution of a request nobody accepted in time.
/// </summary>
public sealed class RequestExpiredEventConsumer(
    ISender sender) : IEventConsumer<RequestExpiredEvent>
{
    public async Task Consume(ConsumeContext<RequestExpiredEvent> context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var message = context.Message;

        await sender.Send(new WithdrawDistributionCommand(message.RequestId), context.CancellationToken);
    }
}