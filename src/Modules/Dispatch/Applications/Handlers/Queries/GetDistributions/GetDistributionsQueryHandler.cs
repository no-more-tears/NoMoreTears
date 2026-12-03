using NoMoreTears.Shared.Common.Pagination;

namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetDistributions;

public sealed class GetDistributionsQueryHandler(
    IDistributionService distributionService) : IQueryHandler<GetDistributionsQuery, PagedResponse<DistributionSummaryResponse>>
{
    public async Task<PagedResponse<DistributionSummaryResponse>> Handle(
        GetDistributionsQuery request,
        CancellationToken cancellationToken)
    {
        return await distributionService.GetPageAsync(request.RequestId, request.MasterId, request.Status, request.PageNumber, request.PageSize, cancellationToken);
    }
}