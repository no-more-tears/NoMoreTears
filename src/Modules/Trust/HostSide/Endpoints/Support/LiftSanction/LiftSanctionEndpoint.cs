namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.LiftSanction;

public sealed class LiftSanctionEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.LiftSanction, LiftSanctionHandler.Handle)
            .WithName(EndpointName.LiftSanction)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}