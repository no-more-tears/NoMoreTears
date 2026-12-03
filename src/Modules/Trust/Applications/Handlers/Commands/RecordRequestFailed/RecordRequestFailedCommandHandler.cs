namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestFailed;

public sealed class RecordRequestFailedCommandHandler(
    ISignalService signalService,
    IReputationService reputationService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<RecordRequestFailedCommand>
{
    public async Task Handle(
        RecordRequestFailedCommand request,
        CancellationToken cancellationToken)
    {
        var result = await signalService.RecordFailedAsync(request.RequestId, request.ClientId, request.MasterId, request.Outcome, request.FailedAt, cancellationToken);

        await eventPublisher.PublishSignalAsync(result, cancellationToken);
        await eventPublisher.PublishReputationOfAsync(reputationService, request.MasterId, cancellationToken);
    }
}