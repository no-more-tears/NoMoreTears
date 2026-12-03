namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.RecalculateReputations;

public sealed class RecalculateReputationsCommandHandler(
    IReputationService reputationService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<RecalculateReputationsCommand, int>
{
    public async Task<int> Handle(
        RecalculateReputationsCommand request,
        CancellationToken cancellationToken)
    {
        var reputations = await reputationService.RecalculateStaleAsync(request.BatchSize, cancellationToken);

        foreach (var reputation in reputations)
        {
            await eventPublisher.PublishReputationAsync(reputation, cancellationToken);
        }

        return reputations.Count;
    }
}