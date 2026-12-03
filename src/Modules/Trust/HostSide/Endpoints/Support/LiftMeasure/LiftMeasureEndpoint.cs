namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.LiftMeasure;

public sealed class LiftMeasureEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(Routes.LiftMeasure, LiftMeasureHandler.Handle)
            .WithName(EndpointName.LiftMeasure)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}