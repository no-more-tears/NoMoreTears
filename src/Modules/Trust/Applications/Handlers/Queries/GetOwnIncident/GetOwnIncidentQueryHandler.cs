namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnIncident;

public sealed class GetOwnIncidentQueryHandler(
    IIncidentService incidentService) : IQueryHandler<GetOwnIncidentQuery, IncidentResponse>
{
    public async Task<IncidentResponse> Handle(
        GetOwnIncidentQuery request,
        CancellationToken cancellationToken)
    {
        return await incidentService.GetOwnAsync(request.UserId, request.IncidentId, cancellationToken);
    }
}