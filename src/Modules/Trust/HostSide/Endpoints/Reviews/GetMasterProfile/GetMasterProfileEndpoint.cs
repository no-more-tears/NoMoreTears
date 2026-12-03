namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Reviews.GetMasterProfile;

public sealed class GetMasterProfileEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Profile, GetMasterProfileHandler.Handle)
            .WithName(EndpointName.GetMasterProfile)
            .WithTags(EndpointTag.Reviews)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Client), nameof(UserRole.Master), nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}