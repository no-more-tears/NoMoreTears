using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMasterReviews;

public sealed class GetMasterReviewsQueryHandler(
    IReviewService reviewService) : IQueryHandler<GetMasterReviewsQuery, PagedResponse<PublicReviewResponse>>
{
    public async Task<PagedResponse<PublicReviewResponse>> Handle(
        GetMasterReviewsQuery request,
        CancellationToken cancellationToken)
    {
        return await reviewService.GetMasterPageAsync(request.MasterId, request.PageNumber, request.PageSize, cancellationToken);
    }
}