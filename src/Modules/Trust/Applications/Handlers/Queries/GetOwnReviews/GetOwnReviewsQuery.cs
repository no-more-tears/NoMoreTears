using NoMoreTears.Modules.Trust.Applications.Handlers.Authorization;
using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnReviews;

/// <summary>
///     Reviews left by the client.
/// </summary>
public sealed record GetOwnReviewsQuery(
    Guid ClientId,
    int PageNumber,
    int PageSize) : IQuery<PagedResponse<ReviewResponse>>, IPagedQuery, ITrustClientRequest;