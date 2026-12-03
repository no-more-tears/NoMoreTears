namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestCompleted;

public sealed class RecordRequestCompletedCommandHandler(
    ISignalService signalService,
    IReputationService reputationService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<RecordRequestCompletedCommand>
{
    public async Task Handle(
        RecordRequestCompletedCommand request,
        CancellationToken cancellationToken)
    {
        await signalService.RecordCompletedAsync(request.RequestId, request.ClientId, request.MasterId, request.CompletedAt, cancellationToken);

        await eventPublisher.PublishReputationOfAsync(reputationService, request.MasterId, cancellationToken);
    }
}