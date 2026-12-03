using NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetFeedItem;

namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Feed.GetFeedItem;

public static class GetFeedItemHandler
{
    public static async Task<IResult> Handle(
        [FromRoute] Guid requestId,
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetFeedItemQuery(currentUserSession.GetRequiredUserId(), requestId);

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}