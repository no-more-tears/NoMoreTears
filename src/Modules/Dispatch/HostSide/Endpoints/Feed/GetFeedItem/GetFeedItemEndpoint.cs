namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Feed.GetFeedItem;

public sealed class GetFeedItemEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Item, GetFeedItemHandler.Handle)
            .WithName(EndpointName.GetFeedItem)
            .WithTags(EndpointTag.Feed)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Master), nameof(UserRole.PlatformAdministrator)));
    }
}