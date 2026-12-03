namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetIncident;

public sealed class GetIncidentQueryHandler(
    IIncidentService incidentService) : IQueryHandler<GetIncidentQuery, IncidentCaseResponse>
{
    public async Task<IncidentCaseResponse> Handle(
        GetIncidentQuery request,
        CancellationToken cancellationToken)
    {
        return await incidentService.GetCaseAsync(request.IncidentId, cancellationToken);
    }
}