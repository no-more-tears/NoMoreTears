namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Feed.GetFeed;

public sealed class GetFeedEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Base, GetFeedHandler.Handle)
            .WithName(EndpointName.GetFeed)
            .WithTags(EndpointTag.Feed)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Master), nameof(UserRole.PlatformAdministrator)));
    }
}