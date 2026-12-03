using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnIncidents;

public sealed class GetOwnIncidentsQueryHandler(
    IIncidentService incidentService) : IQueryHandler<GetOwnIncidentsQuery, PagedResponse<IncidentSummaryResponse>>
{
    public async Task<PagedResponse<IncidentSummaryResponse>> Handle(
        GetOwnIncidentsQuery request,
        CancellationToken cancellationToken)
    {
        return await incidentService.GetOwnPageAsync(request.UserId, request.PageNumber, request.PageSize, cancellationToken);
    }
}