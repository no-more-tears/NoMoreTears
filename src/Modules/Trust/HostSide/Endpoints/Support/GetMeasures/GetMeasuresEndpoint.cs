namespace NoMoreTears.Modules.Trust.HostSide.Endpoints.Support.GetMeasures;

public sealed class GetMeasuresEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(Routes.Measures, GetMeasuresHandler.Handle)
            .WithName(EndpointName.GetMeasures)
            .WithTags(EndpointTag.Support)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.PlatformSupport), nameof(UserRole.PlatformAdministrator)));
    }
}