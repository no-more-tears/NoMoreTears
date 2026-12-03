namespace NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetDistribution;

public sealed class GetDistributionQueryHandler(
    IDistributionService distributionService) : IQueryHandler<GetDistributionQuery, DistributionResponse>
{
    public async Task<DistributionResponse> Handle(
        GetDistributionQuery request,
        CancellationToken cancellationToken)
    {
        return await distributionService.GetAsync(request.DistributionId, cancellationToken);
    }
}