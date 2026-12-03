using NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetDistribution;

namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Support.GetDistribution;

public static class GetDistributionHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid distributionId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetDistributionQuery(distributionId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}