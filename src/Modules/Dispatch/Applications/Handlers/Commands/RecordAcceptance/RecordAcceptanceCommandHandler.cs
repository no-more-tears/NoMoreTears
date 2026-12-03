namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Commands.RecordAcceptance;

public sealed class RecordAcceptanceCommandHandler(
    IDistributionService distributionService,
    IEventPublisher<IDispatchOutbox> eventPublisher) : ICommandHandler<RecordAcceptanceCommand>
{
    public async Task Handle(
        RecordAcceptanceCommand request,
        CancellationToken cancellationToken)
    {
        var record = await distributionService.RecordAcceptanceAsync(
            request.RequestId,
            request.MasterId,
            request.AcceptedAt,
            request.ExpectedArrivalAt,
            cancellationToken);

        if (record.IsAutomationSuspected)
        {
            await eventPublisher.PublishAsync(
                new AutomationSuspectedEvent(
                    record.MasterId,
                    record.RequestId,
                    record.MedianReactionTimeInSeconds ?? 0,
                    record.SampleSize,
                    record.AcceptedAt,
                    record.AcceptedAt),
                cancellationToken);
        }
    }
}