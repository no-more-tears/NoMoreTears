using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetPolicies;

/// <summary>
///     Returns a page of versions of the dispatch parameters, latest effective first (the audit trail).
/// </summary>
public sealed record GetPoliciesQuery(
    int PageNumber,
    int PageSize) : IQuery<PagedResponse<DispatchPolicyResponse>>, IPagedQuery;