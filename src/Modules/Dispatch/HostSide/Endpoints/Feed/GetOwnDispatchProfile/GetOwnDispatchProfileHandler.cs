using NoMoreTears.Modules.Dispatch.Applications.Handlers.Queries.GetOwnDispatchProfile;

namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Feed.GetOwnDispatchProfile;

public static class GetOwnDispatchProfileHandler
{
    public static async Task<IResult> Handle(
        [FromServices] ICurrentUserSession currentUserSession,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var query = new GetOwnDispatchProfileQuery(currentUserSession.GetRequiredUserId());

        var response = await sender.Send(query, cancellationToken);

        return Results.Ok(response);
    }
}