using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMasterReviews;

/// <summary>
///     Verified reviews of a master without their authors.
/// </summary>
public sealed record GetMasterReviewsQuery(
    Guid MasterId,
    int PageNumber,
    int PageSize) : IQuery<PagedResponse<PublicReviewResponse>>, IPagedQuery;