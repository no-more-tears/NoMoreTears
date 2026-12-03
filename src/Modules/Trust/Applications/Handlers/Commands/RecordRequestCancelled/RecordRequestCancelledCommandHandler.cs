namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestCancelled;

public sealed class RecordRequestCancelledCommandHandler(
    ISignalService signalService,
    IReputationService reputationService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<RecordRequestCancelledCommand>
{
    public async Task Handle(
        RecordRequestCancelledCommand request,
        CancellationToken cancellationToken)
    {
        var result = await signalService.RecordCancelledAsync(request.RequestId, request.ClientId, request.MasterId, request.CancelledAt, cancellationToken);

        await eventPublisher.PublishSignalAsync(result, cancellationToken);
        await eventPublisher.PublishReputationOfAsync(reputationService, request.MasterId, cancellationToken);
    }
}