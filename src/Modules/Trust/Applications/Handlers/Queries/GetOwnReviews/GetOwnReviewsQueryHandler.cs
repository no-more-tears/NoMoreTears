using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnReviews;

public sealed class GetOwnReviewsQueryHandler(
    IReviewService reviewService) : IQueryHandler<GetOwnReviewsQuery, PagedResponse<ReviewResponse>>
{
    public async Task<PagedResponse<ReviewResponse>> Handle(
        GetOwnReviewsQuery request,
        CancellationToken cancellationToken)
    {
        return await reviewService.GetOwnPageAsync(request.ClientId, request.PageNumber, request.PageSize, cancellationToken);
    }
}