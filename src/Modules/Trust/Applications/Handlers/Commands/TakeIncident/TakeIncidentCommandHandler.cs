namespace NoMoreTears.Modules.Trust.Applications.Handlers.Commands.TakeIncident;

public sealed class TakeIncidentCommandHandler(
    IIncidentService incidentService) : ICommandHandler<TakeIncidentCommand, IncidentResponse>
{
    public async Task<IncidentResponse> Handle(
        TakeIncidentCommand request,
        CancellationToken cancellationToken)
    {
        return await incidentService.TakeIntoReviewAsync(request.ArbiterId, request.IncidentId, cancellationToken);
    }
}