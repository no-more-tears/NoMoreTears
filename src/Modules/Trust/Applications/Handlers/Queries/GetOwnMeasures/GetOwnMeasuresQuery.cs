using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnMeasures;

/// <summary>
///     Temporary measures applied to the user.
/// </summary>
public sealed record GetOwnMeasuresQuery(
    Guid UserId,
    int PageNumber,
    int PageSize) : IQuery<PagedResponse<MeasureResponse>>, IPagedQuery, ITrustParticipantRequest;