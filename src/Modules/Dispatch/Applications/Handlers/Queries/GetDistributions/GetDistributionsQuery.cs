using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetDistributions;

/// <summary>
///     Returns a page of distributions, latest first, for arbiters.
/// </summary>
public sealed record GetDistributionsQuery(
    Guid? RequestId,
    Guid? MasterId,
    string? Status,
    int PageNumber,
    int PageSize) : IQuery<PagedResponse<DistributionSummaryResponse>>, IPagedQuery;