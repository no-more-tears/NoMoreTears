namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.CloseIncidents;

public sealed class CloseIncidentsCommandHandler(
    IIncidentService incidentService,
    IReputationService reputationService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<CloseIncidentsCommand, int>
{
    public async Task<int> Handle(
        CloseIncidentsCommand request,
        CancellationToken cancellationToken)
    {
        var results = await incidentService.CloseDueAsync(request.BatchSize, cancellationToken);

        foreach (var result in results)
        {
            await eventPublisher.PublishClosedAsync(result, cancellationToken);
        }

        foreach (var masterId in results.Select(result => result.ReputationMasterId).Where(masterId => masterId is not null).Distinct())
        {
            await eventPublisher.PublishReputationOfAsync(reputationService, masterId, cancellationToken);
        }

        return results.Count;
    }
}