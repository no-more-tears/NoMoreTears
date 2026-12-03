using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnSanctions;

/// <summary>
///     Sanctions of the user.
/// </summary>
public sealed record GetOwnSanctionsQuery(
    Guid UserId,
    int PageNumber,
    int PageSize) : IQuery<PagedResponse<SanctionResponse>>, IPagedQuery, ITrustParticipantRequest;