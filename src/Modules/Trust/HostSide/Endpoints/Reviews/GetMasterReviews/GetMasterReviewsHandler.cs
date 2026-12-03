using NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetMasterReviews;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Reviews.GetMasterReviews;

public static class GetMasterReviewsHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid masterId,
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetMasterReviewsQuery(masterId, pageNumber ?? 1, pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}