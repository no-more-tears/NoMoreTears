namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.DecideAppeal;

public sealed class DecideAppealCommandHandler(
    IIncidentService incidentService,
    IReputationService reputationService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<DecideAppealCommand, IncidentResponse>
{
    public async Task<IncidentResponse> Handle(
        DecideAppealCommand request,
        CancellationToken cancellationToken)
    {
        var result = await incidentService.DecideAppealAsync(request.AdministratorId, request.IncidentId, request.Outcome, request.Justification, cancellationToken);

        await eventPublisher.PublishAppealDecidedAsync(result.Incident, cancellationToken);
        await eventPublisher.PublishClosedAsync(result, cancellationToken);
        await eventPublisher.PublishReputationOfAsync(reputationService, result.ReputationMasterId, cancellationToken);

        return result.Incident;
    }
}