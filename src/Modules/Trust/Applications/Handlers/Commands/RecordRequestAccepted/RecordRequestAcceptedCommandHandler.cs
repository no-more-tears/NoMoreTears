namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecordRequestAccepted;

public sealed class RecordRequestAcceptedCommandHandler(
    ISignalService signalService,
    IReputationService reputationService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<RecordRequestAcceptedCommand>
{
    public async Task Handle(
        RecordRequestAcceptedCommand request,
        CancellationToken cancellationToken)
    {
        await signalService.RecordAcceptedAsync(request.RequestId, request.ClientId, request.MasterId, request.AcceptedAt, cancellationToken);

        await eventPublisher.PublishReputationOfAsync(reputationService, request.MasterId, cancellationToken);
    }
}