using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetIncidents;

public sealed class GetIncidentsQueryHandler(
    IIncidentService incidentService) : IQueryHandler<GetIncidentsQuery, PagedResponse<IncidentSummaryResponse>>
{
    public async Task<PagedResponse<IncidentSummaryResponse>> Handle(
        GetIncidentsQuery request,
        CancellationToken cancellationToken)
    {
        return await incidentService.GetPageAsync(request.Status, request.Kind, request.ParticipantId, request.RequestId, request.PageNumber, request.PageSize, cancellationToken);
    }
}