using NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetFeed;

namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Feed.GetFeed;

public static class GetFeedHandler
{
    public static async Task<IResult> Handle(
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetFeedQuery(currentUserSession.GetRequiredUserId());

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}