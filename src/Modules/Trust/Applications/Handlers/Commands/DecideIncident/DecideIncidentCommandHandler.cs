namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.DecideIncident;

public sealed class DecideIncidentCommandHandler(
    IIncidentService incidentService,
    IEventPublisher<ITrustOutbox> eventPublisher) : ICommandHandler<DecideIncidentCommand, IncidentResponse>
{
    public async Task<IncidentResponse> Handle(
        DecideIncidentCommand request,
        CancellationToken cancellationToken)
    {
        var response = await incidentService.DecideAsync(request.ArbiterId, request.AsAdministrator, request.IncidentId, request.Outcome, request.Justification, cancellationToken);

        await eventPublisher.PublishDecidedAsync(response, cancellationToken);

        return response;
    }
}