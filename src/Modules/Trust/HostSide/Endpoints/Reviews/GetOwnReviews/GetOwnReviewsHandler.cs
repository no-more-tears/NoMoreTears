using NoMoreTears.Modules.Trust.Applications.Handlers.Queries.GetOwnReviews;

namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Reviews.GetOwnReviews;

public static class GetOwnReviewsHandler
{
    public static async Task<IResult> Handle(
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetOwnReviewsQuery(currentUserSession.GetRequiredUserId(), pageNumber ?? 1, pageSize ?? 20);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}