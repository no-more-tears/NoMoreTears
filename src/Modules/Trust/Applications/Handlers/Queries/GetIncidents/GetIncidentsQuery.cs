using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetIncidents;

/// <summary>
///     Queue of incidents for arbiters.
/// </summary>
public sealed record GetIncidentsQuery(
    string? Status,
    string? Kind,
    Guid? ParticipantId,
    Guid? RequestId,
    int PageNumber,
    int PageSize) : IQuery<PagedResponse<IncidentSummaryResponse>>, IPagedQuery;