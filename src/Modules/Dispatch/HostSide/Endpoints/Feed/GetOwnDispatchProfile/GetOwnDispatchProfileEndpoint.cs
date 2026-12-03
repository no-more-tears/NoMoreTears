namespace NoMoreTears.Modules.Dispatch.HostSide.Endpoints.Feed.GetOwnDispatchProfile;

public sealed class GetOwnDispatchProfileEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Profile, GetOwnDispatchProfileHandler.Handle)
            .WithName(EndpointName.GetOwnDispatchProfile)
            .WithTags(EndpointTag.Feed)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Master), nameof(UserRole.PlatformAdministrator)));
    }
}