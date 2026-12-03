namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordAutomationSuspected;

public sealed class RecordAutomationSuspectedCommandHandler(
    ISignalService signalService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<RecordAutomationSuspectedCommand>
{
    public async Task Handle(
        RecordAutomationSuspectedCommand request,
        CancellationToken cancellationToken)
    {
        var result = await signalService.RecordAutomationSuspectedAsync(request.MasterId, request.RequestId, request.SuspectedAt, cancellationToken);

        await eventPublisher.PublishSignalAsync(result, cancellationToken);
    }
}