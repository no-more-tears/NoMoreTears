namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.GetMeasure;

public sealed class GetMeasureEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Measure, GetMeasureHandler.Handle)
            .WithName(EndpointName.GetMeasure)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}