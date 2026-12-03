using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetSanctions;

/// <summary>
///     Sanctions for PlatformSupport.
/// </summary>
public sealed record GetSanctionsQuery(
    Guid? SubjectId,
    bool? IsActive,
    int PageNumber,
    int PageSize) : IQuery<PagedResponse<SanctionResponse>>, IPagedQuery;