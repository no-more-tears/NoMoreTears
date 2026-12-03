using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnIncidents;

/// <summary>
///     Incidents where the user is a party.
/// </summary>
public sealed record GetOwnIncidentsQuery(
    Guid UserId,
    int PageNumber,
    int PageSize) : IQuery<PagedResponse<IncidentSummaryResponse>>, IPagedQuery, ITrustParticipantRequest;